using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using GameScripts.Core.Services;
using GameScripts.Players;
using GameScripts.Services.CurrencyService;
using GameScripts.TicketPiles;
using GameScripts.TicketScanners.Common;
using GameScripts.Tickets;
using GameScripts.TicketTiers;
using GameScripts.Currency.Common;
using GameScripts.Services.SaveGameService;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using GameScripts.UI.Windows.Upgrades;
using GameScripts.Upgrades;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Plays the core loop through the real input path, for RecoveryPlaySmoke: virtual mouse + keyboard events
// (Input System), aiming with PlayerLook.TurnToward. Loop: walk to the pile, click to take a ticket, hold the
// button and sweep the mouse to scratch it, click to stash it, and once the pocket has a prize ticket walk to
// a bought scanner and click to send it. Logs every step ("[bot] ...") to play-log.txt and asks for shots.
public static class RecoveryPlayBot
{
    enum Phase { ToPile, AwaitHeld, Scratch, Stash, ToScanner, AwaitPayout, OpenBoard, Buy, CloseBoard, ToCodeStand, ToKeypad, TypeCode, Done }

    const int MaxTickets = 4;
    const float PileStop = 1.6f, ScannerStop = 2.2f, TurnShare = 0.2f;

    public static readonly Queue<string> ShotRequests = new();
    public static bool IsRunning { get; private set; }

    static Action<string> log;
    static Mouse mouse;
    static Keyboard keyboard;
    static Phase phase;
    static float phaseStart, lastReport, scratchStart, scrubT, noteSince = -1f;
    static int notes;
    // RECOVERY_BOT_FORCE_TIERS=Epic,Legendary: the next pickups take these tiers (PlayerHands.ForceNextTicketTier)
    static readonly Queue<TicketTierId> forcedTiers = new();
    static bool codeTried;
    // RECOVERY_BOT_KEYPAD=1: once a fragment is found, walk to the vault keypad, type a wrong code (expect a
    // rejection), then the vault's real code (expect the vault to open); null in the plan = pause 2.5 s + shot
    static bool keypadWanted, keypadTried;
    static readonly List<GameScripts.Vaults.VaultKeypadKeyId?> keyPlan = new();
    static int keyStep;
    static float keyPauseUntil;
    const float KeypadStop = 0.9f;
    const float StandStop = 1.2f;
    // walking straight at a target can run into furniture: when the player stalls, sidestep (A/D) for a while
    static Vector3 stallRef;
    static float stallSince, strafeUntil, lastWhere;
    static int strafeDir = 1, blocks, blocksAtEnter, teleports;
    static int phaseFrame; // updates since Enter: key taps go on the first one, whatever the frame rate
    static int tickets, sent, paidOut, paidAtSend, clickFrames;
    static bool buttonHeld, keyHeld, upgradeTried, upgradeBought, fallbackDown;
    static Vector2? pointer;
    static Key tapKey = Key.None;
    static UpgradeNodePurchaseHold buyNode;
    static IUpgradesService upgrades;
    static Player player;
    static PlayerHands hands;
    static Component target;
    static readonly List<TicketScanner> hookedScanners = new();

    public static void Start(Action<string> logger)
    {
        if (IsRunning) return;
        log = logger;
        tickets = sent = paidOut = paidAtSend = clickFrames = notes = 0;
        noteSince = -1f;
        codeTried = false;
        keypadWanted = Environment.GetEnvironmentVariable("RECOVERY_BOT_KEYPAD") == "1"; keypadTried = false; keyPlan.Clear(); keyStep = 0;
        strafeUntil = 0f; blocks = 0; strafeDir = 1;
        forcedTiers.Clear();
        foreach (var s in (Environment.GetEnvironmentVariable("RECOVERY_BOT_FORCE_TIERS") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries))
            if (Enum.TryParse(s.Trim(), out TicketTierId tier)) forcedTiers.Enqueue(tier);
        upgradeTried = upgradeBought = fallbackDown = buttonHeld = keyHeld = false;
        // Editor play mode: let the queued events reach the game even when the Game view lacks focus.
        var settings = UnityEngine.Object.Instantiate(InputSystem.settings);
        settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        InputSystem.settings = settings;
        mouse = InputSystem.AddDevice<Mouse>("RecoveryBotMouse");
        keyboard = InputSystem.AddDevice<Keyboard>("RecoveryBotKeyboard");
        player = UnityEngine.Object.FindFirstObjectByType<Player>();
        hands = player ? player.GetComponent<PlayerHands>() : null;
        if (hands == null) { log("[bot] no Player/PlayerHands found"); return; }
        foreach (var s in UnityEngine.Object.FindObjectsByType<TicketScanner>(FindObjectsSortMode.None))
        {
            var scanner = s;
            scanner.OnTicketPaidOut += (tier, mult, price) => { paidOut++; log($"[bot] scanner {scanner.MachineNumber} paid out {tier} x{mult} {Fmt(price)} -> balance {Balance()}"); };
            hookedScanners.Add(scanner);
        }
        upgrades = ServicesProvider.Instance.GetService<IUpgradesService>();
        upgrades.OnPurchased += rank => { upgradeBought = true; log($"[bot] upgrade purchased: {rank.Id} rank {rank.Level} -> balance {Balance()}, level now {upgrades.GetLevel(rank.Id)}"); };
        ServicesProvider.Instance.GetService<SaveGameService>().OnSave += () => log($"[bot] game saved at {Time.time:0.0}: balance {Balance()}");
        log($"[bot] restored state: balance {Balance()}, {DescribeUpgrades()}");
        log($"[bot] vault: {DescribeVault()}; forced tiers [{string.Join(",", forcedTiers)}]");
        hands.OnTicketRevealed += t => log($"[bot] ticket revealed: tier={t.Tier} code={t.IsCodeTicket}");
        hands.OnSentTickets += n => log($"[bot] sent {n} ticket(s)");
        var all = UnityEngine.Object.FindObjectsByType<PileTicket>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        log($"[bot] pile tickets: {all.Length} total, {all.Count(p => p.gameObject.activeInHierarchy)} active, {all.Count(p => p.enabled)} enabled; piles {UnityEngine.Object.FindObjectsByType<TicketPile>(FindObjectsSortMode.None).Length}");
        IsRunning = true;
        Enter(Phase.ToPile);
        log($"[bot] start: player at {player.transform.position}, {hookedScanners.Count} scanners, balance {Balance()}");
        InputSystem.onBeforeUpdate += Tick;
    }

    public static void Stop()
    {
        if (!IsRunning) return;
        InputSystem.onBeforeUpdate -= Tick;
        IsRunning = false;
        log?.Invoke($"[bot] stop in {phase}: taken {tickets}, sent {sent}, paid out {paidOut}, notes {notes}, balance {Balance()}");
        log?.Invoke($"[bot] vault at stop: {DescribeVault()}");
    }

    static void Enter(Phase next)
    {
        log($"[bot] {Time.time:0.0}: {phase} -> {next} (next click {hands.NextClick})");
        phase = next;
        phaseStart = Time.time;
        phaseFrame = 0;
        target = null;
        blocksAtEnter = blocks;
    }

    static void Tick()
    {
        if (InputState.currentUpdateType != InputUpdateType.Dynamic || !Application.isPlaying) return;
        if (player == null) { Stop(); return; }
        try { Step(); }
        catch (Exception e) { log($"[bot] exception: {e}"); Stop(); }
    }

    static void Step()
    {
        float inPhase = Time.time - phaseStart;
        phaseFrame++;
        bool forward = false, press = false;
        Vector2 delta = Vector2.zero;
        var click = hands.NextClick;
        var held = HeldTicket;

        if (Time.time - lastReport > 2f)
        {
            lastReport = Time.time;
            var aimed = hands.AimedTarget;
            var eye = new Ray(player.Look.EyePosition, player.Look.EyeRotation * Vector3.forward);
            var hit = Physics.Raycast(eye, out var h, 20f) ? $"{h.collider.name}@{h.distance:0.00}m layer={LayerMask.LayerToName(h.collider.gameObject.layer)}" : "nothing";
            if (phase == Phase.Scratch && held != null) log("[bot]   scratch: " + ScratchDiag(held));
            log($"[bot] {Time.time:0.0} {phase}: click={click} aimed={(aimed ? aimed.name : "-")} ray={hit} pos={player.transform.position} target={(target ? target.name + " " + Flat(target.transform.position).ToString("0.0") + "m" : "-")} held={(held ? held.name : "-")} pocketPrize={HasPrizeInPocket} balance={Balance()}");
        }

        // Story notes come up by themselves (PlayerStoryNotes) and lock movement and look until a click puts the
        // note away; a Continue can also start with one up. Read it briefly, click, and hold the phase clock so the
        // current phase's timeouts don't run out meanwhile.
        bool noteUp = click == HandsClick.PutAway;
        if (noteUp)
        {
            if (noteSince < 0f) { noteSince = Time.time; notes++; log($"[bot] story note {notes} up in {phase}"); ShotRequests.Enqueue($"play-bot-note-{notes}.png"); }
            if (Time.time - noteSince > 1.5f) press = Click();
            phaseStart += Time.deltaTime;
        }
        else if (noteSince >= 0f) { log($"[bot] story note {notes} put away after {Time.time - noteSince:0.0}s"); noteSince = -1f; }

        if (!noteUp) switch (phase)
        {
            case Phase.ToPile:
                if (held != null) { log("[bot] already holding a ticket, carrying on with it"); Enter(Phase.AwaitHeld); break; }
                if (hands.HasStackedCodeTicket && !codeTried) { Enter(Phase.ToCodeStand); break; }
                if (keypadWanted && !keypadTried && Vault() is GameScripts.Vaults.VaultData vd && vd.IsAnyFragmentFound && !vd.IsOpen) { Enter(Phase.ToKeypad); break; }
                if (!upgradeTried && held == null && Bills() >= 100) { Enter(Phase.OpenBoard); break; }
                if (tickets >= MaxTickets) { Enter(HasPrizeInPocket ? Phase.ToScanner : Phase.Done); break; }
                // the pocket may come full from a Continue, so go by its free room as well as this run's count
                if (HasPrizeInPocket && (tickets >= 2 || hands.FreeCarryRoom <= 0)) { Enter(Phase.ToScanner); break; }
                if (target == null || inPhase % 3f < Time.deltaTime) target = NearestPileTicket();
                if (target == null) { log("[bot] no pile ticket"); Enter(Phase.Done); break; }
                Aim(((PileTicket)target).Centre);
                if (click == HandsClick.PickUp && inPhase > 0.5f)
                {
                    press = Click();
                    if (press && forcedTiers.Count > 0) { var forced = forcedTiers.Dequeue(); hands.ForceNextTicketTier(forced); log($"[bot] forcing next ticket tier {forced}"); }
                    if (press) Enter(Phase.AwaitHeld);
                }
                else forward = Flat(((PileTicket)target).Centre) > PileStop;
                if (inPhase > 25f) { log($"[bot] could not reach a pile ticket (click={click})"); Enter(Phase.Done); }
                break;

            case Phase.AwaitHeld:
                if (held != null && !held.IsMovingIntoPlace) { tickets++; scratchStart = Time.time; scrubT = 0f; ShotRequests.Enqueue($"play-bot-{tickets}-held.png"); Enter(Phase.Scratch); }
                else if (held == null && inPhase > 1.5f) { log($"[bot] click did not take a ticket (click={click}), retrying"); Enter(Phase.ToPile); }
                break;

            case Phase.Scratch:
                if (held == null) { log("[bot] ticket left the hand while scratching"); Enter(Phase.ToPile); break; }
                if (held.ScratchSurface.IsRevealed)
                {
                    log($"[bot] revealed after {Time.time - scratchStart:0.0}s");
                    ShotRequests.Enqueue($"play-bot-{tickets}-revealed.png");
                    Enter(Phase.Stash);
                    break;
                }
                // hold the button and scrub the foil row by row, like a player: the target point runs a
                // boustrophedon raster in foil space and the mouse delta steers the game's cursor onto it
                press = true;
                // the raster runs on its own clock, capped per frame, so a slow editor (2 fps) still lays
                // dense strokes instead of jumping across rows and leaving unscratched gaps
                scrubT += Mathf.Min(Time.deltaTime, 0.1f);
                float t = scrubT;
                delta = SteerCursorTo(held, RasterPoint(t));
                if (t > 4f && t - Mathf.Min(Time.deltaTime, 0.1f) <= 4f) ShotRequests.Enqueue($"play-bot-{tickets}-scratching.png");
                if (t > 60f) { log("[bot] not revealed after 60 s"); Enter(Phase.Stash); }
                break;

            case Phase.Stash:
                if (held == null) { Enter(Phase.ToPile); break; }
                if (inPhase > 0.6f && click == HandsClick.Stash) press = Click();
                if (inPhase > 8f) { log($"[bot] could not stash (click={click})"); Enter(Phase.Done); }
                break;

            case Phase.ToScanner:
                if (target == null) target = NearestScanner();
                if (target == null) { log("[bot] no bought scanner"); Enter(Phase.Done); break; }
                Aim(target.transform.position + Vector3.up * 0.9f);
                if (click == HandsClick.Send || click == HandsClick.SendStack)
                {
                    press = Click();
                    if (press) { sent++; paidAtSend = paidOut; ShotRequests.Enqueue("play-bot-sending.png"); Enter(Phase.AwaitPayout); }
                }
                else forward = Flat(target.transform.position) > ScannerStop;
                if (forward && blocks - blocksAtEnter >= 6)
                {
                    var scanner = target;
                    TeleportNear(scanner.transform.position + Vector3.up * 0.9f, ScannerStop * 0.8f, c => c.GetComponentInParent<TicketScanner>() == scanner, "the scanner");
                    blocksAtEnter = blocks;
                }
                if (inPhase > 45f) { log($"[bot] could not reach a scanner (click={click})"); Enter(Phase.Done); }
                break;

            case Phase.AwaitPayout:
                if (paidOut > paidAtSend && inPhase > 2f) { ShotRequests.Enqueue("play-bot-paid.png"); Enter(HasPrizeInPocket ? Phase.ToScanner : !upgradeTried && Bills() >= 100 ? Phase.OpenBoard : Phase.ToPile); tickets = Math.Min(tickets, MaxTickets - 2); }
                else if (inPhase > 60f) { log("[bot] no payout within 60 s"); ShotRequests.Enqueue("play-bot-nopay.png"); Enter(Phase.Done); }
                break;

            case Phase.OpenBoard:
                upgradeTried = true;
                if (phaseFrame <= 1) { if (!keyHeld) tapKey = Key.Tab; break; }
                if (Board() is UpgradeBoard openBoard && openBoard.IsOpen && inPhase > 1.2f)
                {
                    log($"[bot] upgrade board open, guide shown={openBoard.Guide.IsShown}, purchasable={upgrades.CountPurchasable()}");
                    ShotRequests.Enqueue("play-bot-board.png");
                    Enter(Phase.Buy);
                }
                else if (inPhase > 5f) { log("[bot] upgrade board did not open"); Enter(Phase.ToPile); }
                break;

            case Phase.Buy:
                if (buyNode == null)
                {
                    var nodes = UnityEngine.Object.FindObjectsByType<UpgradeNodePurchaseHold>(FindObjectsSortMode.None);
                    var canBuy = nodes.Where(n => n.isActiveAndEnabled && Rank(n) is UpgradeRank r && upgrades.CanPurchase(r)).ToList();
                    log($"[bot] {nodes.Length} upgrade nodes, purchasable: {string.Join(", ", canBuy.Select(n => $"{n.name} {Rank(n)} at {ScreenPos(n)}"))}");
                    buyNode = canBuy.FirstOrDefault();
                    if (buyNode == null) { Enter(Phase.CloseBoard); break; }
                }
                pointer = ScreenPos(buyNode);
                // real mouse path first: move there, hold the button past PurchaseHoldDuration (0.5 s), release
                press = inPhase > 0.3f && inPhase < 1.5f;
                if (upgradeBought && inPhase > 1.6f) { ShotRequests.Enqueue("play-bot-bought.png"); Enter(Phase.CloseBoard); break; }
                if (!upgradeBought && inPhase > 2.5f && !fallbackDown)
                {
                    log("[bot] mouse hold did not buy; trying a UI pointer-down/up on the node");
                    fallbackDown = true;
                    var e = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left, position = pointer.Value };
                    ExecuteEvents.Execute(buyNode.gameObject, e, ExecuteEvents.pointerDownHandler);
                }
                if (fallbackDown && inPhase > 4f && inPhase - Time.deltaTime <= 4f)
                    ExecuteEvents.Execute(buyNode.gameObject, new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left }, ExecuteEvents.pointerUpHandler);
                if (inPhase > 5f) { log($"[bot] purchase {(upgradeBought ? "done" : "failed")}"); Enter(Phase.CloseBoard); }
                break;

            case Phase.CloseBoard:
                pointer = null;
                if (phaseFrame <= 1) { if (!keyHeld) tapKey = Key.Tab; break; }
                if (!(Board() is UpgradeBoard b && b.IsOpen)) { log("[bot] upgrade board closed"); Enter(Phase.ToPile); }
                else if (inPhase > 2f && inPhase - Time.deltaTime <= 2f) { log($"[bot] board still open (guide shown={b.Guide.IsShown}), pressing Escape"); tapKey = Key.Escape; }
                else if (inPhase > 5f) { log("[bot] could not close the board"); Enter(Phase.Done); }
                break;

            case Phase.ToCodeStand:
                // carry a code ticket to the stand by the vault and click a free slot (HandsClick.Place)
                codeTried = true;
                if (target == null) target = NearestFreeStandSlot();
                if (target == null) { log("[bot] no free code stand slot"); Enter(Phase.ToPile); break; }
                var slotPoint = target.TryGetComponent(out Collider slotCollider) ? slotCollider.bounds.center : target.transform.position;
                Aim(slotPoint);
                if (click == HandsClick.Place && inPhase > 0.5f)
                {
                    press = Click();
                    if (press) { log($"[bot] code ticket placed in {target.name}"); ShotRequests.Enqueue("play-bot-code-placed.png"); Enter(Phase.ToPile); }
                }
                else forward = Flat(slotPoint) > StandStop;
                if (inPhase > 40f) { log($"[bot] could not reach the code stand (click={click}, {Flat(slotPoint):0.0}m)"); Enter(Phase.ToPile); }
                break;

            case Phase.ToKeypad:
            {
                keypadTried = true;
                var pad = UnityEngine.Object.FindFirstObjectByType<GameScripts.Vaults.VaultKeypad>();
                if (pad == null) { log("[bot] no vault keypad"); Enter(Phase.ToPile); break; }
                target = pad;
                var padPoint = KeyCentre(pad, GameScripts.Vaults.VaultKeypadKeyId.Digit5);
                Aim(padPoint);
                if (Flat(padPoint) > KeypadStop && blocks - blocksAtEnter >= 4)
                {
                    // the corridor to the vault is filled by a ticket pile in the demo; skip the walk (test harness only)
                    if (!TeleportNear(padPoint, KeypadStop * 0.8f, c => c.GetComponentInParent<GameScripts.Vaults.VaultKeypad>() == pad, "the keypad"))
                    { log("[bot] no clear spot by the keypad"); Enter(Phase.ToPile); }
                    break;
                }
                if (Flat(padPoint) > KeypadStop && inPhase < 60f) { forward = true; break; }
                if (inPhase > 30f) log($"[bot] keypad still {Flat(padPoint):0.0}m away, trying from here");
                string code = Vault().Code;
                string wrong = (char)('0' + ((code[0] - '0' + 1) % 10)) + code.Substring(1);
                keyPlan.Clear();
                keyPlan.Add(GameScripts.Vaults.VaultKeypadKeyId.Clear);
                foreach (char ch in wrong) keyPlan.Add((GameScripts.Vaults.VaultKeypadKeyId)(ch - '0'));
                keyPlan.Add(GameScripts.Vaults.VaultKeypadKeyId.Enter);
                keyPlan.Add(null);
                foreach (char ch in code) keyPlan.Add((GameScripts.Vaults.VaultKeypadKeyId)(ch - '0'));
                keyPlan.Add(GameScripts.Vaults.VaultKeypadKeyId.Enter);
                keyPlan.Add(null);
                keyStep = 0; keyPauseUntil = 0f;
                log($"[bot] at the keypad ({Flat(padPoint):0.00}m, active={pad.IsActive}); code {code}, typing wrong {wrong} first");
                ShotRequests.Enqueue("play-bot-keypad.png");
                Enter(Phase.TypeCode);
                break;
            }

            case Phase.TypeCode:
            {
                var pad = UnityEngine.Object.FindFirstObjectByType<GameScripts.Vaults.VaultKeypad>();
                if (Time.time < keyPauseUntil) break;
                if (keyStep >= keyPlan.Count)
                {
                    if (inPhase < 12f) break; // let the locks release and the door swing
                    var door = UnityEngine.Object.FindFirstObjectByType<GameScripts.Vaults.VaultDoor>();
                    log($"[bot] after the code: vault open={Vault().IsOpen} ending={Vault().Ending} door open={(door ? door.IsOpen : false)} swinging={(door ? door.IsSwingingOpen : false)}");
                    ShotRequests.Enqueue("play-bot-vault-after.png");
                    Enter(Phase.ToPile);
                    break;
                }
                var want = keyPlan[keyStep];
                if (want == null)
                {
                    log($"[bot] keypad verdict: shown={Field(pad, "shownState")} typed='{Field(pad, "typedCode")}' holding={Field(pad, "verdictHold") != null} vault open={Vault().IsOpen}");
                    ShotRequests.Enqueue($"play-bot-keypad-verdict-{keyStep}.png");
                    keyStep++;
                    keyPauseUntil = Time.time + 2.5f;
                    phaseStart = Time.time; // the final wait counts from the last verdict
                    break;
                }
                Aim(KeyCentre(pad, want.Value));
                var aimedKey = Field(hands, "aimedKeypadKey") as GameScripts.Vaults.VaultKeypadKey;
                if (click == HandsClick.PressKey && aimedKey && aimedKey.Id == want.Value && !buttonHeld)
                {
                    press = Click();
                    if (press) { keyStep++; keyPauseUntil = Time.time + 0.15f; phaseStart = Time.time; } // the timeout is per key
                }
                if (inPhase > 25f) { log($"[bot] could not press {want} (click={click}, aimed={(aimedKey ? aimedKey.Id.ToString() : "-")}, typed='{Field(pad, "typedCode")}')"); ShotRequests.Enqueue("play-bot-keypad-stuck.png"); Enter(Phase.ToPile); }
                break;
            }

            case Phase.Done:
                Stop();
                break;
        }

        var mouseState = new MouseState { delta = delta, position = pointer ?? new Vector2(Screen.width / 2f, Screen.height / 2f) }
            .WithButton(MouseButton.Left, press);
        InputSystem.QueueStateEvent(mouse, mouseState);
        var keys = new List<Key>();
        if (forward)
        {
            keys.Add(Key.W);
            var at = player.transform.position;
            if (Time.time < strafeUntil) keys.Add(strafeDir > 0 ? Key.D : Key.A);
            else if ((at - stallRef).sqrMagnitude > 0.04f) { stallRef = at; stallSince = Time.time; }
            else if (Time.time - stallSince > 1.5f)
            {
                blocks++;
                if (blocks % 3 == 0) strafeDir = -strafeDir;
                strafeUntil = Time.time + 1.5f;
                stallSince = strafeUntil;
                log($"[bot] blocked at {at:F2} in {phase} (target {(target ? target.transform.position.ToString("F2") : "none")}), sidestepping {(strafeDir > 0 ? "right" : "left")}");
            }
            if (Time.time - lastWhere > 5f) { lastWhere = Time.time; log($"[bot]   walking in {phase}: at {at:F2}, target {(target ? target.name + " " + target.transform.position.ToString("F2") : "none")}"); }
        }
        else stallSince = Time.time;
        if (tapKey != Key.None) keys.Add(tapKey);
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys.ToArray()));
        keyHeld = tapKey != Key.None;
        tapKey = Key.None;
        buttonHeld = press;
    }

    // One-frame press: down this frame, up the next (the button state is re-sent every frame).
    static bool Click()
    {
        if (buttonHeld) return false;
        clickFrames++;
        return true;
    }

    // Foil-space raster, alternating passes of horizontal rows and vertical columns 0.045 apart (lines
    // include the very edges, so strokes run along them; stroke ends alone barely scratch the border).
    static Vector2 RasterPoint(float t)
    {
        const float step = 0.045f, speed = 4f;
        int lines = Mathf.CeilToInt(1f / step) + 1;
        float lineTime = 1f / speed;
        int k = (int)(t / lineTime);
        float u = t / lineTime - k;
        int pass = k / lines, line = k % lines;
        float across = Mathf.Clamp01(line * step);
        float along = line % 2 == 0 ? u : 1f - u;
        return pass % 2 == 0 ? new Vector2(along, across) : new Vector2(across, along);
    }

    // Inverse of ScratchTool.MoveCursorByLookInput: screen move = LookDelta * CursorSensitivity * ToolSpeed * pixelHeight.
    static Vector2 SteerCursorTo(Ticket held, Vector2 target)
    {
        var tool = UnityEngine.Object.FindObjectsByType<GameScripts.Tools.ScratchTool>(FindObjectsSortMode.None).FirstOrDefault(x => x.IsScratching);
        var cam = Camera.main;
        if (tool == null || cam == null || !(Field(tool, "cursor") is Vector2 cursor)) return Vector2.zero;
        var surf = held.ScratchSurface;
        Vector2 now = cam.WorldToScreenPoint(surf.GetWorldPoint(cursor));
        Vector2 want = cam.WorldToScreenPoint(surf.GetWorldPoint(target));
        const float cursorSensitivity = 0.0006f; // ScratchConfig.CursorSensitivity
        var d = (want - now) / (cursorSensitivity * Mathf.Max(0.01f, surf.ToolSpeed) * cam.pixelHeight);
        return Vector2.ClampMagnitude(d, 600f);
    }

    static void Aim(Vector3 point) => player.Look.TurnToward(point - player.Look.EyePosition, TurnShare);

    static float Flat(Vector3 point)
    {
        var d = point - player.transform.position;
        d.y = 0f;
        return d.magnitude;
    }

    static PileTicket NearestPileTicket() =>
        UnityEngine.Object.FindObjectsByType<PileTicket>(FindObjectsSortMode.None)
            .Where(p => p.gameObject.activeInHierarchy && !p.IsCarried) // frozen cards are disabled components
            .OrderBy(p => (p.Centre - player.Look.EyePosition).sqrMagnitude - (p.IsOpen() ? 4f : 0f))
            .FirstOrDefault();

    static TicketScanner NearestScanner() =>
        hookedScanners.Where(s => s && s.IsBought && s.HasRoom)
            .OrderBy(s => (s.transform.position - player.transform.position).sqrMagnitude).FirstOrDefault();

    static GameScripts.Vaults.CodeStandSlot NearestFreeStandSlot() =>
        UnityEngine.Object.FindObjectsByType<GameScripts.Vaults.CodeStandSlot>(FindObjectsSortMode.None)
            .Where(s => s.isActiveAndEnabled && !s.IsTaken)
            .OrderBy(s => (s.transform.position - player.transform.position).sqrMagnitude).FirstOrDefault();

    static GameScripts.Vaults.VaultData Vault()
    {
        try { return ServicesProvider.Instance.GetService<GameScripts.Services.PlayerProgressService.IPlayerProgressService>().PlayerProgress.Vault; }
        catch { return null; }
    }

    // test harness: move the player to a clear spot near `point` that can see it, when walking there keeps failing
    static bool TeleportNear(Vector3 point, float dist, Func<Collider, bool> isGoal, string what)
    {
        var cc = player.GetComponent<CharacterController>();
        var from = player.transform.position;
        float eyeUp = player.Look.EyePosition.y - from.y;
        var floorY = point.y - eyeUp; // stand so the eye is level with the goal
        var spots = new List<Vector3>();
        for (int i = 0; i < 16; i++)
        {
            float a = i * Mathf.PI / 8f;
            for (float d = dist; d <= dist * 2.5f; d += dist * 0.5f)
                spots.Add(new Vector3(point.x + Mathf.Cos(a) * d, floorY, point.z + Mathf.Sin(a) * d));
        }
        foreach (var spot in spots.OrderBy(p => Vector3.Distance(new Vector3(p.x, 0, p.z), new Vector3(point.x, 0, point.z))).ThenBy(p => (p - from).sqrMagnitude))
        {
            // drop onto the floor below the spot
            if (!Physics.Raycast(spot + Vector3.up * 1f, Vector3.down, out var ground, 3f, ~0, QueryTriggerInteraction.Ignore)) continue;
            var feet = ground.point;
            float r = cc.radius, h = cc.height;
            if (Physics.CheckCapsule(feet + Vector3.up * (r + 0.05f), feet + Vector3.up * (h - r), r * 0.9f, ~0 & ~(1 << player.gameObject.layer), QueryTriggerInteraction.Ignore)) continue;
            var eye = feet + Vector3.up * eyeUp;
            var hits = Physics.RaycastAll(eye, point - eye, Vector3.Distance(eye, point) + 0.3f, ~0, QueryTriggerInteraction.Collide)
                .Where(x => !x.collider.transform.IsChildOf(player.transform)).OrderBy(x => x.distance).ToList();
            if (hits.Count == 0 || !isGoal(hits[0].collider)) continue;
            cc.enabled = false;
            player.transform.position = feet;
            cc.enabled = true;
            teleports++;
            stallRef = feet; stallSince = Time.time; strafeUntil = 0f;
            log($"[bot] could not walk to {what} from {from:F2}; teleported to {feet:F2} ({Vector3.Distance(feet, point):0.00}m from it, test harness)");
            return true;
        }
        return false;
    }

    static Vector3 KeyCentre(GameScripts.Vaults.VaultKeypad pad, GameScripts.Vaults.VaultKeypadKeyId id)
    {
        var key = pad.GetComponentsInChildren<GameScripts.Vaults.VaultKeypadKey>(true).FirstOrDefault(k => k.Id == id);
        if (key == null) return pad.transform.position;
        return key.TryGetComponent(out Collider c) ? c.bounds.center : key.transform.position;
    }

    static string DescribeVault()
    {
        try
        {
            var v = ServicesProvider.Instance.GetService<GameScripts.Services.PlayerProgressService.IPlayerProgressService>().PlayerProgress.Vault;
            return $"open={v.IsOpen} fragments [{string.Join(", ", v.Fragments.Select(f => $"{f.Owner}:{f.Digits}@{f.HandOutScan} handedOut={f.IsHandedOut} found={f.IsFound}"))}]";
        }
        catch (Exception e) { return "vault: " + e.GetType().Name + " " + e.Message; }
    }

    static Ticket HeldTicket => Field(hands, "heldTicket") as Ticket;

    static bool HasPrizeInPocket
    {
        get
        {
            var stack = Field(hands, "stack");
            var p = stack?.GetType().GetProperty("HasPrizeTicket", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            return p != null && (bool)p.GetValue(stack);
        }
    }

    static string ScratchDiag(Ticket held)
    {
        var input = ServicesProvider.Instance.GetService<GameScripts.Services.InputService.IInputService>();
        var tool = UnityEngine.Object.FindObjectsByType<GameScripts.Tools.ScratchTool>(FindObjectsSortMode.None).FirstOrDefault(x => x.IsScratching);
        var surf = held.ScratchSurface;
        var progress = surf.GetType().GetProperty("Progress", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(surf);
        var settings = ServicesProvider.Instance.GetService<GameScripts.Services.SettingsService.ISettingsService>();
        string mode;
        try { mode = settings.GetChoice(GameScripts.Services.SettingsService.SettingId.ScratchMode).ToString(); } catch (Exception e) { mode = e.GetType().Name; }
        return $"look={input.LookDelta} primary={input.IsPrimaryActionPressed} scheme={input.CurrentControlScheme} playerInput={input.IsPlayerInputEnabled} mode={mode} " +
               $"tool={(tool ? tool.name : "none")} contact={(tool ? tool.IsInContact : false)} rate={(tool ? tool.RemovalRate : 0):0.####} cursor={(tool ? Field(tool, "cursor") : null)} " +
               $"swiping={(tool ? Field(tool, "swipePlanSurface") != null : false)} progress={progress} removed={Field(surf, "removedTotal")} mask={Field(surf, "maskWidth")}x{Field(surf, "maskHeight")} foilScale={((Transform)Field(surf, "foilArea"))?.lossyScale.ToString("0.0000")} texPerM={surf.GetType().GetProperty("TexelsPerMeter", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(surf)} brushR={(tool ? tool.GetType().GetProperty("BrushRadius", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(tool) : null)} strength={(tool ? tool.GetType().GetProperty("BrushStrength", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(tool) : null)} mouse={mouse.delta.ReadValue()}/{mouse.leftButton.isPressed}";
    }

    static UpgradeBoard Board()
    {
        try { return ServicesProvider.Instance.GetService<IUIService>().GetUIElementSync<UpgradeBoard>(UIElementId.UpgradeBoard); }
        catch { return null; }
    }

    static UpgradeRank? Rank(UpgradeNodePurchaseHold n)
    {
        var node = n.GetType().GetProperty("Node", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(n) as UpgradeNodeView;
        return node ? node.Rank : (UpgradeRank?)null;
    }

    static Vector2 ScreenPos(Component c)
    {
        var rt = (RectTransform)c.transform;
        var canvas = c.GetComponentInParent<Canvas>()?.rootCanvas;
        var cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
        return RectTransformUtility.WorldToScreenPoint(cam, rt.TransformPoint(rt.rect.center));
    }

    static ulong Bills()
    {
        try { return ServicesProvider.Instance.GetService<ICurrencyService>().GetBalance().TryGet(CurrencyId.Bills, out var c) ? c.Amount : 0; }
        catch { return 0; }
    }

    static string DescribeUpgrades()
    {
        try
        {
            var p = ServicesProvider.Instance.GetService<GameScripts.Services.PlayerProgressService.IPlayerProgressService>().PlayerProgress;
            var levels = p.Upgrades.GetType().GetProperty("Levels")?.GetValue(p.Upgrades) as System.Collections.IEnumerable;
            var parts = new List<string>();
            if (levels != null) foreach (var l in levels) parts.Add(UnityEngine.JsonUtility.ToJson(l));
            return $"upgrade levels [{string.Join(", ", parts)}], paid tickets {p.TicketRooms.PaidTicketCount}, tutorials [{string.Join(",", (p.Tutorials.GetType().GetProperty("CompletedTutorials")?.GetValue(p.Tutorials) as System.Collections.IEnumerable)?.Cast<object>() ?? new object[0])}]";
        }
        catch (Exception e) { return "progress: " + e.GetType().Name + " " + e.Message; }
    }

    static object Field(object o, string name) =>
        o?.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)?.GetValue(o);

    static string Balance()
    {
        try { return Fmt(ServicesProvider.Instance.GetService<ICurrencyService>().GetBalance()); }
        catch (Exception e) { return "? " + e.GetType().Name; }
    }

    static string Fmt(GameScripts.Currency.Common.Price p) =>
        p == null ? "null" : "[" + string.Join(", ", p.Currencies.Select(c => $"{c.Id}:{c.Amount}")) + "]";
}
