using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.PlayerProgressService;
using UnityEngine;

namespace GameScripts.Utilities.Draw;

public class UniqueColorGenerator : MonoBehaviour, IInjectable
{
	private float saturation = 0.8f;

	private float minBrightness = 0.5f;

	private float maxBrightness = 1f;

	private IPlayerProgressService playerProgressService;

	private const float GoldenRatioConjugate = 0.618034f;

	private float Hue__BackingField;

	private float Hue
	{
		get
		{
			return Hue__BackingField;
		}
		set
		{
			Hue__BackingField = value;
		}
	}

	private void Construct(IPlayerProgressService playerProgressService)
	{
		this.playerProgressService = playerProgressService;
	}

	public unsafe Color GetNextColor()
	{
		//IL_006a: Expected native int or pointer, but got VT
		float num = Hue__BackingField + 0.618034f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803BF1B0");
		Hue__BackingField = num;
		float v = Random.Range(minBrightness, maxBrightness);
		Color color = default;
		bool hdr = default;
		((Color*)(nint)color)->r = Color.HSVToRGB(Hue__BackingField, saturation, v, hdr).r;
		return color;
	}

	public void Clear()
	{
		Hue__BackingField = 0f;
	}
}
