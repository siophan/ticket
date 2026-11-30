using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Upgrades;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Upgrades;

public class UpgradeConnectorView : MonoBehaviour, IInjectable
{
	private Graphic line;

	private Color litColor;

	private Color dimColor;

	private float lightUpDuration;

	private IUpgradesService upgradesService;

	private Tween recolor;

	private bool isRefreshed;

	public UpgradeRank Target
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

	private void Construct(IUpgradesService upgradesService)
	{
		this.upgradesService = upgradesService;
	}

	private void OnDestroy()
	{
		if (recolor != null)
		{
			TweenExtensions.Kill(recolor);
		}
	}

	public unsafe void Refresh()
	{
		//IL_00a3: Expected VT, but got Ref
		//IL_007a: Expected I, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800154C0");
		object obj = default;
		if ((nint)obj <= 1)
		{
		}
		if (recolor != null)
		{
			TweenExtensions.Kill(recolor);
		}
		Graphic graphic = line;
		if (!isRefreshed)
		{
			nint num = (nint)graphic;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v155 @ r8_v5 (Il2CppClass<UnityEngine.UI.Graphic>)+2A0] (should have been resolved before IL gen)");
			isRefreshed = true;
		}
		else
		{
			object obj2 = default;
			TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTweenModuleUI.DOColor(graphic, (Color)(&obj2), lightUpDuration);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
			Tween tween = default;
			recolor = tween;
			isRefreshed = true;
		}
	}

	public UpgradeConnectorView()
	{
		//IL_0012: Expected VT, but got I
		//IL_0035: Expected VT, but got F4
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C60]");
		litColor = (Color)0;
		Color gray = Color.gray;
		lightUpDuration = 0.3f;
		dimColor = (Color)gray.r;
		base._002Ector();
	}
}
