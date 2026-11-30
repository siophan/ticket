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
		private static readonly int BaseMapId;

		[SerializeField]
		private MeshRenderer mask;

		[SerializeField]
		private TMP_Text digits;

		[SerializeField]
		private float revealPunch;

		[SerializeField]
		private float revealPunchDuration;

		private readonly HashSet<object> printHiders;

		private IPlayerProgressService playerProgressService;

		private OwnersConfig ownersConfig;

		private MaterialPropertyBlock maskProperties;

		private Ticket ticket;

		private int fragmentIndex;

		private Sequence punch;

		private Renderer[] printRenderers;

		public bool IsVisible { get; private set; }

		public bool IsPrintHidden => false;

		private Renderer[] PrintRenderers => null;

		private Ticket Ticket => null;

		private CodeFragmentData Fragment => null;

		[Inject]
		private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
		{
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		public void Show(int fragmentIndex)
		{
		}

		public void HidePrint(object source)
		{
		}

		public void ShowPrint(object source)
		{
		}

		private void PrintMask(Texture2D texture)
		{
		}

		private void FindFragment()
		{
		}

		private void PunchPrint()
		{
		}
	}
}
