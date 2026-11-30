using System.Collections.Generic;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Owners;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Vaults;
using TMPro;
using UnityEngine;

namespace GameScripts.Tickets
{
	public class TicketCodePrint : MonoBehaviour, IInjectable
	{
		private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");

		[SerializeField]
		private MeshRenderer mask;

		[SerializeField]
		private TMP_Text digits;

		[SerializeField]
		private float revealPunch = 0.15f;

		[SerializeField]
		private float revealPunchDuration = 0.45f;

		private readonly HashSet<object> printHiders = new HashSet<object>();

		private IPlayerProgressService playerProgressService;

		private OwnersConfig ownersConfig;

		private MaterialPropertyBlock maskProperties;

		private Ticket ticket;

		private int fragmentIndex;

		private Sequence punch;

		private Renderer[] printRenderers;

		public bool IsVisible { get; private set; }

		// [recovered]
		public bool IsPrintHidden => printHiders.Count > 0;

		// [recovered]
		private Renderer[] PrintRenderers => printRenderers ?? (printRenderers = GetComponentsInChildren<Renderer>(includeInactive: true));

		// [recovered]
		private Ticket Ticket
		{
			get
			{
				if ((bool)ticket)
				{
					return ticket;
				}
				return ticket = GetComponentInParent<Ticket>();
			}
		}

		// [recovered]
		private CodeFragmentData Fragment => playerProgressService.PlayerProgress.Vault.Fragments[fragmentIndex];

		// [recovered]
		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
		{
			this.playerProgressService = playerProgressService;
			ownersConfig = configsProvider.GetConfig<OwnersConfig>();
		}

		// [recovered]
		private void Awake()
		{
			if (!IsVisible)
			{
				base.gameObject.SetActive(false);
			}
		}

		// [recovered]
		private void OnEnable()
		{
			Ticket.ScratchSurface.OnRevealed += FindFragment;
		}

		// [recovered]
		private void OnDisable()
		{
			Ticket.ScratchSurface.OnRevealed -= FindFragment;
		}

		// [recovered]
		private void OnDestroy()
		{
			if (punch != null)
			{
				punch.Kill();
			}
		}

		// [recovered]
		public void Show(int fragmentIndex)
		{
			this.fragmentIndex = fragmentIndex;
			IsVisible = true;
			base.gameObject.SetActive(true);
			OwnersConfig.OwnerConfig config = ownersConfig.GetConfig(Fragment.Owner);
			PrintMask(config.Mask);
			digits.text = Fragment.Digits;
		}

		// [recovered]
		public void HidePrint(object source)
		{
			printHiders.Add(source);
			for (int i = 0; i < PrintRenderers.Length; i++)
			{
				PrintRenderers[i].forceRenderingOff = true;
			}
		}

		// [recovered]
		public void ShowPrint(object source)
		{
			if (!printHiders.Remove(source) || printHiders.Count > 0)
			{
				return;
			}
			for (int i = 0; i < PrintRenderers.Length; i++)
			{
				PrintRenderers[i].forceRenderingOff = false;
			}
		}

		// [recovered]
		private void PrintMask(Texture2D texture)
		{
			if (maskProperties == null)
			{
				maskProperties = new MaterialPropertyBlock();
			}
			mask.GetPropertyBlock(maskProperties);
			maskProperties.SetTexture(BaseMapId, texture);
			mask.SetPropertyBlock(maskProperties);
		}

		// [recovered]
		private void FindFragment()
		{
			Fragment.Find();
			playerProgressService.Save();
			PunchPrint();
		}

		// [recovered] punch vector = localScale * revealPunch [recovered:inferred]
		private void PunchPrint()
		{
			if (punch != null)
			{
				punch.Kill(complete: true);
			}
			punch = DOTween.Sequence().Join(mask.transform.DOPunchScale(mask.transform.localScale * revealPunch, revealPunchDuration, 1)).Join(digits.transform.DOPunchScale(digits.transform.localScale * revealPunch, revealPunchDuration, 1))
				.SetLink(base.gameObject);
		}
	}
}
