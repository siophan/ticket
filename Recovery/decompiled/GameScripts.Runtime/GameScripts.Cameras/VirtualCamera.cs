using Cpp2ILInjected;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using Unity.Cinemachine;
using UnityEngine;

namespace GameScripts.Cameras;

public class VirtualCamera : MonoBehaviour, IInjectable
{
	private sealed class _003C_003Ec__DisplayClass22_0
	{
		public VirtualCamera _003C_003E4__this;

		public float smoothness;

		internal void _003CSetCameraDistance_003Eg__SetDistance_007C0(float distance)
		{
			//IL_0097: Invalid comparison between I4 and F4
			//IL_00a6: Expected F4, but got I4
			VirtualCamera virtualCamera = _003C_003E4__this;
			CinemachinePositionComposer cinemachinePositionComposer = virtualCamera.FramingTransposer__BackingField;
			float cameraDistance;
			if (!(smoothness < 1f))
			{
				cameraDistance = distance;
			}
			else
			{
				VirtualCamera virtualCamera2 = _003C_003E4__this;
				CinemachinePositionComposer cinemachinePositionComposer2 = virtualCamera2.FramingTransposer__BackingField;
				float deltaTime = Time.deltaTime;
				float num = deltaTime * smoothness;
				float num2 = num * 50f;
				bool flag = 0f > num2;
				float num3 = 0f;
				if (!flag)
				{
					bool flag2 = !(1f > num2);
					num3 = 1f;
					if (!flag2)
					{
						num3 = num2;
					}
				}
				float num4 = distance - cinemachinePositionComposer2.CameraDistance;
				float num5 = num4 * num3;
				cameraDistance = num5 + cinemachinePositionComposer2.CameraDistance;
			}
			cinemachinePositionComposer.CameraDistance = cameraDistance;
		}
	}

	private bool autoRegister = true;

	private CinemachineCamera cinemachineCamera;

	private ICameraService cameraService;

	private CinemachineFollow Follow__BackingField;

	private CinemachinePositionComposer FramingTransposer__BackingField;

	public VirtualCameraId Id
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public CinemachineFollow Follow
	{
		get
		{
			return Follow__BackingField;
		}
		private set
		{
			Follow__BackingField = value;
		}
	}

	public CinemachinePositionComposer FramingTransposer
	{
		get
		{
			return FramingTransposer__BackingField;
		}
		private set
		{
			FramingTransposer__BackingField = value;
		}
	}

	public CinemachineCamera CinemachineCamera => cinemachineCamera;

	private void Construct(ICameraService cameraService)
	{
		this.cameraService = cameraService;
		CinemachineFollow component = GetComponent<CinemachineFollow>();
		Follow__BackingField = component;
		if (autoRegister && isActiveAndEnabled)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	private void OnEnable()
	{
		if (autoRegister && cameraService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	private void OnDisable()
	{
		if (autoRegister && cameraService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	public void SetPriority(int priority)
	{
		CinemachineCamera cinemachineCamera = this.cinemachineCamera;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182041120");
		PrioritySettings priority2 = default;
		cinemachineCamera.Priority = priority2;
	}

	public void SetTarget(Transform target)
	{
		//IL_0017: Expected I, but got Obj
		//IL_0027: Expected Obj, but got I
		//IL_0037: Expected Obj, but got I
		CinemachineCamera cinemachineCamera = this.cinemachineCamera;
		nint num = (nint)cinemachineCamera;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ r8_v1 (Il2CppClass<Unity.Cinemachine.CinemachineCamera>)+270]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ r8_v1 (Il2CppClass<Unity.Cinemachine.CinemachineCamera>)+278]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void SetCameraDistance(float distance = 10f, float duration = 0.3f, float smoothness = 1f)
	{
		//IL_0079: Invalid comparison between F4 and I4
		//IL_0111: Invalid comparison between I4 and F4
		//IL_0120: Expected F4, but got I4
		_003C_003Ec__DisplayClass22_0 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass22_0();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.smoothness = smoothness;
		if (!FramingTransposer__BackingField)
		{
			CinemachinePositionComposer component = cinemachineCamera.GetComponent<CinemachinePositionComposer>();
			FramingTransposer__BackingField = component;
		}
		int num = DOTween.Kill(this);
		if (!(duration > 0f))
		{
			VirtualCamera virtualCamera = CS_0024_003C_003E8__locals9._003C_003E4__this;
			CinemachinePositionComposer cinemachinePositionComposer = virtualCamera.FramingTransposer__BackingField;
			float cameraDistance;
			if (!(CS_0024_003C_003E8__locals9.smoothness < 1f))
			{
				cameraDistance = distance;
			}
			else
			{
				float deltaTime = Time.deltaTime;
				float num2 = deltaTime * CS_0024_003C_003E8__locals9.smoothness;
				float num3 = num2 * 50f;
				bool flag = 0f > num3;
				float num4 = 0f;
				if (!flag)
				{
					bool flag2 = !(1f > num3);
					num4 = 1f;
					if (!flag2)
					{
						num4 = num3;
					}
				}
				float num5 = distance - cinemachinePositionComposer.CameraDistance;
				float num6 = num5 * num4;
				cameraDistance = num6 + cinemachinePositionComposer.CameraDistance;
			}
			cinemachinePositionComposer.CameraDistance = cameraDistance;
			return;
		}
		CinemachinePositionComposer cinemachinePositionComposer2 = FramingTransposer__BackingField;
		TweenCallback<float> onVirtualUpdate = (float num7) =>
		{
			//IL_0097: Invalid comparison between I4 and F4
			//IL_00a6: Expected F4, but got I4
			VirtualCamera virtualCamera2 = CS_0024_003C_003E8__locals9._003C_003E4__this;
			CinemachinePositionComposer cinemachinePositionComposer3 = virtualCamera2.FramingTransposer__BackingField;
			float cameraDistance2;
			if (!(CS_0024_003C_003E8__locals9.smoothness < 1f))
			{
				cameraDistance2 = num7;
			}
			else
			{
				VirtualCamera virtualCamera3 = CS_0024_003C_003E8__locals9._003C_003E4__this;
				CinemachinePositionComposer cinemachinePositionComposer4 = virtualCamera3.FramingTransposer__BackingField;
				float deltaTime2 = Time.deltaTime;
				float num8 = deltaTime2 * CS_0024_003C_003E8__locals9.smoothness;
				float num9 = num8 * 50f;
				bool flag3 = 0f > num9;
				float num10 = 0f;
				if (!flag3)
				{
					bool flag4 = !(1f > num9);
					num10 = 1f;
					if (!flag4)
					{
						num10 = num9;
					}
				}
				float num11 = num7 - cinemachinePositionComposer4.CameraDistance;
				float num12 = num11 * num10;
				cameraDistance2 = num12 + cinemachinePositionComposer4.CameraDistance;
			}
			cinemachinePositionComposer3.CameraDistance = cameraDistance2;
		};
		Tweener tweener = DOVirtual.Float(cinemachinePositionComposer2.CameraDistance, distance, 0.3f, onVirtualUpdate);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
	}

	public void SnapToTarget()
	{
		//IL_000d: Expected I, but got Obj
		CinemachineCamera cinemachineCamera = this.cinemachineCamera;
		nint num = (nint)cinemachineCamera;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v42 @ rdx_v2 (Il2CppClass<Unity.Cinemachine.CinemachineCamera>)+260] (should have been resolved before IL gen)");
		Object obj = default;
		if ((bool)obj)
		{
			this.cinemachineCamera.enabled = false;
			this.cinemachineCamera.enabled = true;
			CinemachinePositionComposer component = this.cinemachineCamera.GetComponent<CinemachinePositionComposer>();
			if ((bool)component)
			{
				SetCameraDistance(component.CameraDistance, 0f);
			}
		}
	}

	public void SetPathPosition(float position)
	{
		CinemachineSplineDolly component = cinemachineCamera.GetComponent<CinemachineSplineDolly>();
		component.CameraPosition = position;
	}

	public void SetConfinerBounds(Collider2D bounds)
	{
		CinemachineConfiner2D component = cinemachineCamera.GetComponent<CinemachineConfiner2D>();
		component.BoundingShape2D = bounds;
	}
}
