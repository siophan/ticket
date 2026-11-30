using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Vaults
{
	public class VaultLock : MonoBehaviour, IInjectable
	{
		private static readonly int EmissionColorId;

		[SerializeField]
		private MeshRenderer lamp;

		[SerializeField]
		private int lampMaterialIndex;

		[SerializeField]
		private Transform bolt;

		[SerializeField]
		[ColorUsage(false, true)]
		private Color lockedLight;

		[SerializeField]
		[ColorUsage(false, true)]
		private Color releasedLight;

		[SerializeField]
		private float boltTravel;

		[SerializeField]
		private float releaseDuration;

		private IAudioService audioService;

		private ICameraService cameraService;

		private Material lampMaterial;

		private Vector3 boltLockedPosition;

		private Sequence release;

		public bool IsReleased { get; private set; }

		private Material LampMaterial => null;

		private Vector3 BoltReleasedPosition => default;

		[Inject]
		private void Construct(IAudioService audioService, ICameraService cameraService)
		{
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void Release()
		{
		}

		public void ShowReleased()
		{
		}

		public void Engage()
		{
		}

		public void ShowEngaged()
		{
		}

		private Material CopyLampMaterial()
		{
			return null;
		}
	}
}
