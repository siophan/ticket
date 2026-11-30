using DG.Tweening;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Vaults
{
	public class VaultLock : MonoBehaviour, IInjectable
	{
		private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor"); // [recovered]

		[SerializeField]
		private MeshRenderer lamp;

		[SerializeField]
		private int lampMaterialIndex;

		[SerializeField]
		private Transform bolt;

		[SerializeField]
		[ColorUsage(false, true)]
		private Color lockedLight = new Color(1.4f, 0.12f, 0.06f, 1f);

		[SerializeField]
		[ColorUsage(false, true)]
		private Color releasedLight = new Color(0.2f, 1.4f, 0.35f, 1f);

		[SerializeField]
		private float boltTravel = 0.06f;

		[SerializeField]
		private float releaseDuration = 0.25f;

		private IAudioService audioService;

		private ICameraService cameraService;

		private Material lampMaterial;

		private Vector3 boltLockedPosition;

		private Sequence release;

		public bool IsReleased { get; private set; }

		// [recovered]
		private Material LampMaterial
		{
			get
			{
				if ((bool)lampMaterial)
				{
					return lampMaterial;
				}
				return lampMaterial = CopyLampMaterial();
			}
		}

		// [recovered]
		private Vector3 BoltReleasedPosition => boltLockedPosition + bolt.parent.InverseTransformVector(transform.forward * boltTravel);

		// [recovered]
		[Inject]
		private void Construct(IAudioService audioService, ICameraService cameraService)
		{
			this.audioService = audioService;
			this.cameraService = cameraService;
		}

		// [recovered]
		private void Awake()
		{
			boltLockedPosition = bolt.localPosition;
			if (!IsReleased)
			{
				LampMaterial.SetColor(EmissionColorId, lockedLight);
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			release?.Kill();
			if ((bool)lampMaterial)
			{
				Object.Destroy(lampMaterial);
			}
		}

		// [recovered]
		public void Release()
		{
			IsReleased = true;
			release?.Kill();
			release = DOTween.Sequence()
				.Join(bolt.DOLocalMove(BoltReleasedPosition, releaseDuration).SetEase(Ease.OutQuad))
				.Join(LampMaterial.DOColor(releasedLight, EmissionColorId, releaseDuration))
				.AppendCallback(() => cameraService.PlayShake(CameraShakeId.VaultLockReleased, transform.position))
				.SetLink(gameObject);
			audioService.PlayAt(SoundId.VaultLockReleased, bolt.position);
		}

		// [recovered]
		public void ShowReleased()
		{
			IsReleased = true;
			release?.Kill();
			bolt.localPosition = BoltReleasedPosition;
			LampMaterial.SetColor(EmissionColorId, releasedLight);
		}

		// [recovered]
		public void Engage()
		{
			IsReleased = false;
			release?.Kill();
			release = DOTween.Sequence()
				.Join(bolt.DOLocalMove(boltLockedPosition, releaseDuration).SetEase(Ease.InQuad))
				.Join(LampMaterial.DOColor(lockedLight, EmissionColorId, releaseDuration))
				.AppendCallback(() => cameraService.PlayShake(CameraShakeId.VaultLockEngaged, transform.position))
				.SetLink(gameObject);
			audioService.PlayAt(SoundId.VaultLockEngaged, bolt.position);
		}

		// [recovered]
		public void ShowEngaged()
		{
			IsReleased = false;
			release?.Kill();
			bolt.localPosition = boltLockedPosition;
			LampMaterial.SetColor(EmissionColorId, lockedLight);
		}

		// [recovered] material setter overload ambiguous in the dump (sharedMaterials read, so sharedMaterials written)
		private Material CopyLampMaterial()
		{
			Material[] materials = lamp.sharedMaterials;
			materials[lampMaterialIndex] = new Material(materials[lampMaterialIndex]);
			lamp.sharedMaterials = materials;
			return materials[lampMaterialIndex];
		}
	}
}
