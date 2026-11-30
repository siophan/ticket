using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Settings
{
	[RequireComponent(typeof(SettingRow))]
	public class SettingRowFocus : Selectable, ISubmitHandler, IEventSystemHandler
	{
		private SettingRow row;

		private SettingRow Row => null;

		public override void OnMove(AxisEventData eventData)
		{
		}

		public void OnSubmit(BaseEventData eventData)
		{
		}

		public override void OnPointerDown(PointerEventData eventData)
		{
		}

		protected override void DoStateTransition(SelectionState state, bool instant)
		{
		}
	}
}
