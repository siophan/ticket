using GameScripts.UI.Popups;
using GameScripts.UI.Windows.DebugMenu.Common;
using UnityEngine;

namespace GameScripts.UI.Windows.DebugMenu.Report;

public class CrashReportPopup : OverlayPopup
{
	public CrashReportPopup()
	{
		animationDuration = 0.2f;
		((UIPopup)this).scaleAnimationMultiplier = 1.1f;
		((MonoBehaviour)this)._002Ector();
	}
}
