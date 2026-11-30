using GameScripts.UI.Common;

namespace GameScripts.UI.Windows.DebugMenu.Common
{
	public class DebugMenuPage : UIPanel
	{
		// [recovered] virtual OnShown via vtable after ShowRoot
		public void Show()
		{
			ShowRoot();
			OnShown();
		}

		// [recovered] virtual OnHidden via vtable after HideRoot
		public void Hide()
		{
			HideRoot();
			OnHidden();
		}

		protected virtual void OnShown()
		{
		}

		protected virtual void OnHidden()
		{
		}
	}
}
