using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Players;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Vaults;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace GameScripts.Endings
{
	[RequireComponent(typeof(Vault))]
	public class VaultEnding : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private Transform contentAnchor;

		[SerializeField]
		private Transform restartPoint;

		[SerializeField]
		private GameObject backWall;

		[SerializeField]
		private Transform body;

		private IAssetsProvider assetsProvider;

		private IPlayerProgressService playerProgressService;

		private EndingsConfig config;

		private Vault vault;

		private VaultEndingContent content;

		private AssetReferenceGameObject contentPrefab;

		private CancellationTokenSource playing;

		private int loadNumber;

		private bool isLoading;

		private bool isBodyMoved;

		private Vector3 bodyRestPosition;

		private Quaternion bodyRestRotation;

		// [recovered]
		public bool CanPlay => vault.IsOpen && !vault.IsEndingPlayed;

		// [recovered]
		[Inject]
		private void Construct(IAssetsProvider assetsProvider, IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
		{
			this.assetsProvider = assetsProvider;
			this.playerProgressService = playerProgressService;
			config = configsProvider.GetConfig<EndingsConfig>();
		}

		// [recovered]
		private void Awake()
		{
			vault = GetComponent<Vault>();
		}

		// [recovered]
		private void Start()
		{
			vault.OnOpened += LoadDrawnEnding;
			if (vault.IsOpen)
			{
				LoadDrawnEnding();
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			vault.OnOpened -= LoadDrawnEnding;
			loadNumber++;
			StopPlaying();
			if (contentPrefab != null)
			{
				assetsProvider.Release(contentPrefab);
			}
		}

		// [recovered]
		public async UniTask PlayAsync(Player player, CancellationToken cancellationToken)
		{
			StopPlaying();
			playing = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, this.GetCancellationTokenOnDestroy());
			CancellationToken token = playing.Token;
			await UniTask.WaitWhile(() => isLoading, PlayerLoopTiming.Update, token);
			await vault.LockBehindPlayerAsync(token);
			if (content != null)
			{
				await content.PlayAsync(player, token);
			}
			FinishEnding();
		}

		// [recovered]
		public UniTask PlayAgainAsync(Player player, CancellationToken cancellationToken)
		{
			player.Movement.TeleportTo(restartPoint.position, restartPoint.rotation);
			player.Look.LookStraightAhead();
			return PlayAsync(player, cancellationToken);
		}

		// [recovered]
		private void FinishEnding()
		{
			PlayerProgress progress = playerProgressService.PlayerProgress;
			progress.Vault.FinishEnding();
			if (vault.Ending != EndingId.None)
			{
				progress.Endings.See(vault.Ending);
			}
			playerProgressService.Save();
		}

		// [recovered]
		private void LoadDrawnEnding()
		{
			StopPlaying();
			UnloadContent();
			loadNumber++;
			isLoading = config.Contains(vault.Ending);
			if (isLoading)
			{
				LoadAsync(config.GetConfig(vault.Ending), loadNumber).Forget();
			}
		}

		// [recovered] a load superseded by a newer one destroys its instance (no Release, as in the original)
		private async UniTaskVoid LoadAsync(EndingsConfig.EndingConfig ending, int number)
		{
			VaultEndingContent loaded;
			try
			{
				loaded = await assetsProvider.InstantiateAsync<VaultEndingContent>(ending.Prefab, InjectionMethod.GameObjectHierarchy);
			}
			finally
			{
				if (number == loadNumber)
				{
					isLoading = false;
				}
			}
			if (number != loadNumber)
			{
				Destroy(loaded.gameObject);
				return;
			}
			content = loaded;
			contentPrefab = ending.Prefab;
			content.transform.SetPositionAndRotation(contentAnchor.position, contentAnchor.rotation);
			content.transform.SetParent(contentAnchor, true);
			backWall.SetActive(!ending.ReplacesBackWall);
			if (content.BodyPose != null)
			{
				MoveBody(content.BodyPose);
			}
		}

		// [recovered]
		private void MoveBody(Transform pose)
		{
			if (!isBodyMoved)
			{
				bodyRestPosition = body.position;
				bodyRestRotation = body.rotation;
				isBodyMoved = true;
			}
			body.SetPositionAndRotation(pose.position, pose.rotation);
		}

		// [recovered]
		private void ReturnBody()
		{
			if (isBodyMoved)
			{
				body.SetPositionAndRotation(bodyRestPosition, bodyRestRotation);
				isBodyMoved = false;
			}
		}

		// [recovered]
		private void UnloadContent()
		{
			backWall.SetActive(true);
			ReturnBody();
			if (content != null)
			{
				content.gameObject.SetActive(false);
				Destroy(content.gameObject);
				assetsProvider.Release(contentPrefab);
				content = null;
				contentPrefab = null;
			}
		}

		// [recovered]
		private void StopPlaying()
		{
			if (playing != null)
			{
				playing.Cancel();
			}
			if (playing != null)
			{
				playing.Dispose();
			}
			playing = null;
		}
	}
}
