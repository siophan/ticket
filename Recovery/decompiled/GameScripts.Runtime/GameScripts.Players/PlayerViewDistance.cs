using Cpp2ILInjected;
using Unity.Cinemachine;
using UnityEngine;

namespace GameScripts.Players;

public class PlayerViewDistance : MonoBehaviour
{
	private CinemachineCamera cinemachineCamera;

	private float roomViewDistance;

	private bool IsExtended__BackingField;

	public bool IsExtended
	{
		get
		{
			return IsExtended__BackingField;
		}
		private set
		{
			IsExtended__BackingField = value;
		}
	}

	private CinemachineCamera CinemachineCamera
	{
		get
		{
			if ((bool)cinemachineCamera)
			{
				return cinemachineCamera;
			}
			return cinemachineCamera = GetComponent<CinemachineCamera>();
		}
	}

	public void ExtendViewDistance(float metres)
	{
		//IL_0043: Expected F4, but got I
		if (!IsExtended__BackingField)
		{
			CinemachineCamera cinemachineCamera = CinemachineCamera;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ rax_v5 (Unity.Cinemachine.CinemachineCamera)+C4]");
			roomViewDistance = 0f;
		}
		IsExtended__BackingField = true;
		CinemachineCamera cinemachineCamera2 = CinemachineCamera;
		bool flag = !(metres < roomViewDistance);
		float num = metres;
		if (!flag)
		{
			num = roomViewDistance;
		}
	}

	public void RestoreViewDistance()
	{
		if (IsExtended__BackingField)
		{
			IsExtended__BackingField = false;
			CinemachineCamera cinemachineCamera = CinemachineCamera;
			_ = roomViewDistance;
		}
	}
}
