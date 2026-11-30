using System;
using System.Threading;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.SettingsService;
using Lofelt.NiceVibrations;
using UnityEngine;

namespace GameScripts.Services.VibrationsService;

public class VibrationsService : MonoBehaviour, IVibrationsService, IService, IInjectable
{
	private float delay = 0.05f;

	private float currentDelay;

	private bool isContinuousVibrationActive;

	private ISettingsService settingsService;

	private Action<bool> m_OnVibroToggled;

	public bool IsVibroEnabled
	{
		get
		{
			//IL_0022: Expected I4, but got Obj
			if (settingsService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				bool result = default;
				return result;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public bool IsContinuousVibrationActive => isContinuousVibrationActive;

	public event Action<bool> OnVibroToggled
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnVibroToggled;
			Action<bool> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<bool> onVibroToggled;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onVibroToggled = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<bool>);
					onVibroToggled = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnVibroToggled;
				Delegate obj3;
				if ((object)obj == this.m_OnVibroToggled)
				{
					this.m_OnVibroToggled = onVibroToggled;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnVibroToggled;
				}
				object obj4 = this + 56;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_003e: Expected I, but got Obj
			//IL_00e8: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_0118: Expected Obj, but got I
			//IL_047a: Unknown result type (might be due to invalid IL or missing references)
			//IL_047f: Expected Obj, but got Unknown
			Delegate obj = this.m_OnVibroToggled;
			Delegate obj2;
			Action<bool> action = default;
			while (true)
			{
				obj2 = Delegate.Remove(obj, value);
				Action<bool> onVibroToggled;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onVibroToggled = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<bool>);
					onVibroToggled = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnVibroToggled;
				Delegate obj3;
				if ((object)obj == this.m_OnVibroToggled)
				{
					this.m_OnVibroToggled = onVibroToggled;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnVibroToggled;
				}
				object obj4 = this + 56;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
			nint num2 = (nint)obj2;
			if (num2 >= 0)
			{
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rax_v3 (System.Delegate)+8]");
			object obj5 = 0;
			SemaphoreSlim semaphoreSlim = (SemaphoreSlim)obj5;
			if (obj5 != null)
			{
				semaphoreSlim = (SemaphoreSlim)(object)semaphoreSlim.m_waitHandle;
				if (semaphoreSlim.m_waitHandle != null)
				{
					int num3 = ((SemaphoreSlim)(object)semaphoreSlim.m_waitHandle).Release();
					return;
				}
			}
			throw new NullReferenceException();
		}
	}

	private void Construct(ISettingsService settingsService)
	{
		this.settingsService = settingsService;
		Action<SettingId> action = AnswerRumbleSwitchedOn;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void OnDestroy()
	{
		Action<SettingId> action = AnswerRumbleSwitchedOn;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void AnswerRumbleSwitchedOn(SettingId id)
	{
		//IL_0083: Invalid comparison between I4 and F4
		if (id != SettingId.Rumble)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			object obj2 = default;
			if (obj2 != null && !(0f < currentDelay))
			{
				HapticPatterns.PlayPreset(HapticPatterns.PresetType.MediumImpact);
				currentDelay = delay;
			}
		}
	}

	private void Update()
	{
		//IL_0015: Invalid comparison between F4 and I4
		//IL_0094: Invalid comparison between I4 and F4
		float num = currentDelay;
		if (currentDelay > 0f)
		{
			float unscaledDeltaTime = Time.unscaledDeltaTime;
			float num2 = currentDelay - unscaledDeltaTime;
			currentDelay = num2;
			num = unscaledDeltaTime;
		}
		if (isContinuousVibrationActive)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			object obj = default;
			if (obj != null && !(0f < currentDelay))
			{
				HapticPatterns.PlayPreset(HapticPatterns.PresetType.LightImpact);
				currentDelay = delay;
			}
		}
	}

	private void CountDownDelay()
	{
		//IL_000b: Invalid comparison between F4 and I4
		if (currentDelay > 0f)
		{
			float unscaledDeltaTime = Time.unscaledDeltaTime;
			float num = currentDelay - unscaledDeltaTime;
			currentDelay = num;
		}
	}

	private void PulseContinuousVibration()
	{
		//IL_0056: Invalid comparison between I4 and F4
		if (isContinuousVibrationActive)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			object obj = default;
			if (obj != null && !(0f < currentDelay))
			{
				HapticPatterns.PlayPreset(HapticPatterns.PresetType.LightImpact);
				currentDelay = delay;
			}
		}
	}

	public void StartContinuousVibration()
	{
		isContinuousVibrationActive = true;
	}

	public void StopContinuousVibration()
	{
		isContinuousVibrationActive = false;
	}

	public void ToggleVibro()
	{
		//IL_0050: Expected Obj, but got I4
		//IL_003d: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if (obj != null)
		{
			ISettingsService settingsService = this.settingsService;
			object obj2 = 16;
		}
		else
		{
			ISettingsService settingsService = this.settingsService;
			object obj2 = 15;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		Action<bool> onVibroToggled = this.m_OnVibroToggled;
		if (this.m_OnVibroToggled != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v49 @ rdi_v2 (System.Action`1<System.Boolean>)+18] (should have been resolved before IL gen)");
		}
	}

	public void TriggerLightImpact()
	{
		//IL_0037: Invalid comparison between I4 and F4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if (obj != null && !(0f < currentDelay))
		{
			HapticPatterns.PlayPreset(HapticPatterns.PresetType.LightImpact);
			currentDelay = delay;
		}
	}

	public void TriggerMediumImpact()
	{
		//IL_0037: Invalid comparison between I4 and F4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if (obj != null && !(0f < currentDelay))
		{
			HapticPatterns.PlayPreset(HapticPatterns.PresetType.MediumImpact);
			currentDelay = delay;
		}
	}

	public void TriggerHeavyImpact()
	{
		//IL_0037: Invalid comparison between I4 and F4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if (obj != null && !(0f < currentDelay))
		{
			HapticPatterns.PlayPreset(HapticPatterns.PresetType.HeavyImpact);
			currentDelay = delay;
		}
	}

	public void TriggerSuccess()
	{
		//IL_0037: Invalid comparison between I4 and F4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if (obj != null && !(0f < currentDelay))
		{
			HapticPatterns.PlayPreset(HapticPatterns.PresetType.Success);
			currentDelay = delay;
		}
	}

	public void TriggerSelection()
	{
		//IL_0037: Invalid comparison between I4 and F4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if (obj != null && !(0f < currentDelay))
		{
			HapticPatterns.PlayPreset(HapticPatterns.PresetType.Selection);
			currentDelay = delay;
		}
	}

	public void TriggerWarning()
	{
		//IL_0037: Invalid comparison between I4 and F4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if (obj != null && !(0f < currentDelay))
		{
			HapticPatterns.PlayPreset(HapticPatterns.PresetType.Warning);
			currentDelay = delay;
		}
	}

	public void TriggerFailure()
	{
		//IL_0037: Invalid comparison between I4 and F4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if (obj != null && !(0f < currentDelay))
		{
			HapticPatterns.PlayPreset(HapticPatterns.PresetType.Failure);
			currentDelay = delay;
		}
	}

	public void TriggerRigidImpact()
	{
		//IL_0037: Invalid comparison between I4 and F4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if (obj != null && !(0f < currentDelay))
		{
			HapticPatterns.PlayPreset(HapticPatterns.PresetType.RigidImpact);
			currentDelay = delay;
		}
	}

	public void TriggerSoftImpact()
	{
		//IL_0037: Invalid comparison between I4 and F4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		if (obj != null && !(0f < currentDelay))
		{
			HapticPatterns.PlayPreset(HapticPatterns.PresetType.SoftImpact);
			currentDelay = delay;
		}
	}

	private void EnableVibro()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
	}

	private void DisableVibro()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
	}
}
