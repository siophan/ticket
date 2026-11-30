using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.SettingsService;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Cameras;

public class CameraMotionBlur : MonoBehaviour, IInjectable
{
	private ISettingsService settingsService;

	private Volume volume;

	private Volume Volume
	{
		get
		{
			if ((bool)volume)
			{
				return volume;
			}
			return volume = GetComponent<Volume>();
		}
	}

	private void Construct(ISettingsService settingsService)
	{
		this.settingsService = settingsService;
	}

	private void Start()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected I4, but got Unknown
		Volume volume = ((!this.volume) ? (this.volume = GetComponent<Volume>()) : this.volume);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		bool flag = (byte)(obj ^ 1) != 0;
		volume.enabled = flag;
		Action<SettingId> action = FollowSetting;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void OnDestroy()
	{
		if (settingsService != null)
		{
			Action<SettingId> action = FollowSetting;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	private void FollowSetting(SettingId id)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected I4, but got Unknown
		if (id == SettingId.MotionBlur)
		{
			Volume volume = ((!this.volume) ? (this.volume = GetComponent<Volume>()) : this.volume);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
			object obj = default;
			bool flag = (byte)(obj ^ 1) != 0;
			volume.enabled = flag;
		}
	}
}
