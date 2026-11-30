using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Settings
{
	[RequireComponent(typeof(SettingRow))]
	public class SettingRowFocus : Selectable, ISubmitHandler, IEventSystemHandler
	{
		private SettingRow row;

		// [recovered]
		private SettingRow Row
		{
			get
			{
				if ((bool)row)
				{
					return row;
				}
				return row = GetComponent<SettingRow>();
			}
		}

		// [recovered]
		public override void OnMove(AxisEventData eventData)
		{
			if (eventData.moveDir == MoveDirection.Left)
			{
				Row.StepLeft();
				return;
			}
			if (eventData.moveDir == MoveDirection.Right)
			{
				Row.StepRight();
				return;
			}
			base.OnMove(eventData);
		}

		// [recovered]
		public void OnSubmit(BaseEventData eventData)
		{
			Row.Press();
		}

		// [recovered] (empty in original)
		public override void OnPointerDown(PointerEventData eventData)
		{
		}

		// [recovered] (empty in original)
		protected override void DoStateTransition(SelectionState state, bool instant)
		{
		}
	}
}
