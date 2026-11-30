using System;
using GameScripts.BugReports;
using GameScripts.UI.Windows.DebugMenu.Common;

namespace GameScripts.UI.Windows.DebugMenu.Report;

public class ReportPageView : DebugMenuPage
{
	private LogListView logList;

	private LogDetailsView logDetails;

	private void OnEnable()
	{
		//IL_004c: Expected I, but got Obj
		//IL_006a: Expected I, but got Obj
		//IL_022a: Expected Obj, but got I
		//IL_0012: Expected I, but got Obj
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Expected Obj, but got Unknown
		//IL_0103: Expected Obj, but got I
		//IL_0134: Expected I, but got Obj
		//IL_00e9: Expected Obj, but got I
		//IL_018c: Expected I, but got Obj
		LogListView logListView = logList;
		object obj = logDetails;
		Action<LogEntry> action = logDetails.Show;
		if ((object)logList != null)
		{
			Delegate obj2 = logListView.OnEntryPicked;
			Delegate obj3;
			nint num;
			Action<LogEntry> action2 = default;
			LogDetailsView logDetailsView;
			nint num2;
			while (true)
			{
				obj3 = Delegate.Combine(obj2, action);
				Action<LogEntry> onEntryPicked;
				if ((object)obj3 == null)
				{
					num = (nint)action;
					onEntryPicked = null;
				}
				else
				{
					((LogDetailsView)(object)obj3).Show((LogEntry)(object)typeof(Action<LogEntry>));
					bool flag = action2 == null;
					num = (nint)typeof(Action<LogEntry>);
					onEntryPicked = action2;
					obj = obj3;
					num2 = (nint)typeof(Action<LogEntry>);
					if (flag)
					{
						((LogDetailsView)obj).Show((LogEntry)num2);
						return;
					}
				}
				bool flag2 = (object)obj2 == logListView.OnEntryPicked;
				Delegate obj4;
				if ((object)obj2 == logListView.OnEntryPicked)
				{
					logListView.OnEntryPicked = onEntryPicked;
					obj4 = obj2;
				}
				else
				{
					obj4 = logListView.OnEntryPicked;
				}
				logDetailsView = (LogDetailsView)(logList + 128);
				if (flag2)
				{
					break;
				}
				logDetailsView.Show((LogEntry)num);
				obj2 = obj4;
			}
			logDetailsView.Show((LogEntry)num);
			LogListView logListView2 = logList;
			bool flag3 = (object)logList == null;
			obj = obj3;
			num2 = (nint)typeof(Action<LogEntry>);
			if (!flag3)
			{
				if (logListView2.picked == null)
				{
					return;
				}
				bool flag4 = (object)logDetails == null;
				obj = obj3;
				num2 = (nint)typeof(Action<LogEntry>);
				if (!flag4)
				{
					logDetails.Show(logListView2.picked);
					return;
				}
			}
		}
		throw new NullReferenceException();
	}

	private void OnDisable()
	{
		//IL_004c: Expected I, but got Obj
		//IL_0133: Expected Obj, but got I
		//IL_0012: Expected I, but got Obj
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		//IL_00ec: Expected Obj, but got I
		//IL_00d2: Expected Obj, but got I
		LogListView logListView = logList;
		Action<LogEntry> action = logDetails.Show;
		Delegate obj = logListView.OnEntryPicked;
		Action<LogEntry> action2 = default;
		while (true)
		{
			Delegate obj2 = Delegate.Remove(obj, action);
			nint num;
			Action<LogEntry> onEntryPicked;
			if ((object)obj2 == null)
			{
				num = (nint)action;
				onEntryPicked = null;
			}
			else
			{
				((LogDetailsView)(object)obj2).Show((LogEntry)(object)typeof(Action<LogEntry>));
				bool flag = action2 == null;
				num = (nint)typeof(Action<LogEntry>);
				onEntryPicked = action2;
				if (flag)
				{
					break;
				}
			}
			bool flag2 = (object)obj == logListView.OnEntryPicked;
			Delegate obj3;
			if ((object)obj == logListView.OnEntryPicked)
			{
				logListView.OnEntryPicked = onEntryPicked;
				obj3 = obj;
			}
			else
			{
				obj3 = logListView.OnEntryPicked;
			}
			LogDetailsView logDetailsView = (LogDetailsView)(logListView + 128);
			if (!flag2)
			{
				logDetailsView.Show((LogEntry)num);
				obj = obj3;
				continue;
			}
			logDetailsView.Show((LogEntry)num);
			return;
		}
		IntPtr intPtr = default;
		logDetails.Show((LogEntry)(nint)intPtr);
	}
}
