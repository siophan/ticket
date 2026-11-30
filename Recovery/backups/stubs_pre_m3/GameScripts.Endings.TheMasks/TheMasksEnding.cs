using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Owners;
using GameScripts.Players;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.LevelsFactory;
using GameScripts.Services.UIService;
using GameScripts.UI.Common;
using Unity.Cinemachine;
using UnityEngine;

namespace GameScripts.Endings.TheMasks
{
	public class TheMasksEnding : VaultEndingContent, IInjectable
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass15_0
		{
			public CinemachineBrain brain;

			internal bool _003CLookOutOfPortraitAsync_003Eb__0()
			{
				return false;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLookOutOfPortraitAsync_003Ed__15 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public TheMasksEnding _003C_003E4__this;

			public CancellationToken cancellationToken;

			public OwnerId owner;

			public Player player;

			private _003C_003Ec__DisplayClass15_0 _003C_003E8__1;

			private EyeHolesView _003CeyeHoles_003E5__2;

			private UniTask.Awaiter _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CPlayAsync_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public TheMasksEnding _003C_003E4__this;

			public CancellationToken cancellationToken;

			public Player player;

			private UniTask.Awaiter _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CPutOnAsync_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public TheMasksEnding _003C_003E4__this;

			public Player player;

			public OwnerMask mask;

			public CancellationToken cancellationToken;

			private float _003CcloseInDuration_003E5__2;

			private UniTask.Awaiter _003C_003Eu__1;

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
		private OwnerMask[] masks;

		[SerializeField]
		private PortraitEyesView portraitView;

		private TheMasksConfig config;

		private IUIService uiService;

		private IAudioService audioService;

		private ICameraService cameraService;

		private ILevelsService levelsService;

		private OwnerMask pickedMask;

		private Player wearer;

		[Inject]
		private void Construct(IConfigsProvider configsProvider, IUIService uiService, IAudioService audioService, ICameraService cameraService, ILevelsService levelsService)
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

		[AsyncStateMachine(typeof(_003CPlayAsync_003Ed__13))]
		public override UniTask PlayAsync(Player player, CancellationToken cancellationToken)
		{
			return default;
		}

		[AsyncStateMachine(typeof(_003CPutOnAsync_003Ed__14))]
		private UniTask PutOnAsync(Player player, OwnerMask mask, CancellationToken cancellationToken)
		{
			return default;
		}

		[AsyncStateMachine(typeof(_003CLookOutOfPortraitAsync_003Ed__15))]
		private UniTask LookOutOfPortraitAsync(Player player, OwnerId owner, CancellationToken cancellationToken)
		{
			return default;
		}

		private void EnablePicking()
		{
		}

		private void DisablePicking()
		{
		}

		private void Pick(OwnerMask mask)
		{
		}

		private static UniTask DelayAsync(float seconds, CancellationToken cancellationToken)
		{
			return default;
		}
	}
}
