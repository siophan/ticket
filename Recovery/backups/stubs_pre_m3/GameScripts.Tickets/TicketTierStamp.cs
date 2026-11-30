using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.AssetsProvider;
using GameScripts.TicketTiers;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace GameScripts.Tickets
{
	public class TicketTierStamp : MonoBehaviour, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CShowLettering_003Ed__26 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public TicketTiersConfig.TicketTierConfig tier;

			public TicketTierStamp _003C_003E4__this;

			public CancellationToken cancellationToken;

			private AssetReferenceGameObject _003Creference_003E5__2;

			private UniTask<GameObject>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[SerializeField]
		private TMP_Text label;

		[SerializeField]
		private float stampDuration;

		[SerializeField]
		private float stampStartScale;

		[SerializeField]
		private Ease stampEase;

		private Vector3 restScale;

		private bool isRestScaleKnown;

		private Sequence stamp;

		private TicketTiersConfig.TicketTierConfig shownTier;

		private IAssetsProvider assetsProvider;

		private CancellationTokenSource letteringLoad;

		private TicketTierLettering lettering;

		private string letteringAssetGuid;

		private Renderer originalLabelRenderer;

		[CompilerGenerated]
		private Action m_OnLetteringChanged;

		public bool IsVisible { get; private set; }

		private Renderer OriginalLabelRenderer => null;

		public event Action OnLetteringChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[Inject]
		private void Construct(IAssetsProvider assetsProvider)
		{
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void Show(TicketTiersConfig.TicketTierConfig tier)
		{
		}

		[AsyncStateMachine(typeof(_003CShowLettering_003Ed__26))]
		private UniTask ShowLettering(TicketTiersConfig.TicketTierConfig tier, CancellationToken cancellationToken)
		{
			return default;
		}

		private void AnimateStamp()
		{
		}

		private void ShowNameInLanguage(Locale language)
		{
		}

		private void SetOpacity(float opacity)
		{
		}

		private void RemoveLettering()
		{
		}

		private void CancelLetteringLoad()
		{
		}

		private void RememberRestScale()
		{
		}
	}
}
