using System.Collections.Generic;
using UnityEngine;

public class DebugLogService : MonoBehaviour
{
	public static List<DebugLog> LogList = new List<DebugLog>();

	public static List<DebugLog> CollapsedLogList = new List<DebugLog>();

	public static bool IsDirty;

	private void OnEnable()
	{
		Application.logMessageReceivedThreaded += HandleLog;
	}

	private void OnDisable()
	{
		Application.logMessageReceivedThreaded -= HandleLog;
	}

	private void HandleLog(string message, string stackTrace, LogType type)
	{
		IsDirty = true;
		DebugLog item = new DebugLog
		{
			Message = message,
			StackTrace = stackTrace,
			Type = type
		};
		LogList.Add(item);
		bool flag = false;
		foreach (DebugLog collapsedLog in CollapsedLogList)
		{
			if (collapsedLog.Message == message)
			{
				flag = true;
				collapsedLog.CollapseRepeatCount++;
				break;
			}
		}
		if (!flag)
		{
			CollapsedLogList.Add(item);
		}
	}
}
