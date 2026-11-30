# Coffee.UIEffect (UIShiny subset)

Replaces the AssetRipper stub `Assets/Plugins/Coffee.UIEffect.dll` (moved to
`Recovery/backups/Plugins/Coffee.UIEffect.stub.dll`). The game uses one component of the library:
`UIShiny` (16 instances on MainMenu, PausePopup, DemoQuitPopup, DemoEndPopup), driven by
`GameScripts.UI.Common.UIShineSweep`.

Hand-written from the Cpp2IL ISIL of the original build
(`Recovery/isil/IsilDump/Coffee.UIEffect`), which is Coffee.UIEffect v3.0.x by mob-sakai
(MIT License, https://github.com/mob-sakai/UIEffect). Nothing was downloaded. Only the types
UIShiny needs are here; the other effects of the library (UIEffect, UIDissolve, UIHsvModifier,
UITransitionEffect, UIShadow, UIGradient, UIFlip, UIEffectCapturedImage) are not used by the game.

The shader is `Assets/Shader/UI_Hidden_UI-Effect-Shiny.shader` (rewritten from the original bytecode).
