using System;
using System.Collections.Generic;
using UnityEngine;

public class ConsoleManager : MonoBehaviour
{
	public List<ConsoleLogItemData> Logs = new List<ConsoleLogItemData>();

	public List<ConsoleLogItemData> CollapsedLogs = new List<ConsoleLogItemData>();

	private int _maxLogCount = 2000;

	public static ConsoleManager Instance { get; set; }

	private void Awake()
	{
		Instance = this;
	}

	private void OnEnable()
	{
		Application.logMessageReceived += LogCallback;
	}

	private void OnDisable()
	{
		Application.logMessageReceived -= LogCallback;
	}

	private void LogCallback(string log, string stackTrace, LogType type)
	{
		ConsoleLogItemData consoleLogItemData = new ConsoleLogItemData
		{
			ID = AssetManager.GetNewGUID(),
			TimeSinceStartupInSeconds = Time.realtimeSinceStartup,
			RealLifeTimeOfDay = DateTime.Now.TimeOfDay,
			Log = log,
			StackTrace = stackTrace,
			Type = type,
			CollapsedCount = 1
		};
		Logs.Add(consoleLogItemData);
		if (Logs.Count > _maxLogCount + 1)
		{
			Logs.RemoveAt(0);
		}
		bool flag = false;
		foreach (ConsoleLogItemData collapsedLog in CollapsedLogs)
		{
			if (collapsedLog.Type == consoleLogItemData.Type && collapsedLog.Log == consoleLogItemData.Log && collapsedLog.StackTrace == consoleLogItemData.StackTrace)
			{
				collapsedLog.CollapsedCount++;
				collapsedLog.TimeSinceStartupInSeconds = Time.realtimeSinceStartup;
				collapsedLog.RealLifeTimeOfDay = DateTime.Now.TimeOfDay;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			CollapsedLogs.Add(consoleLogItemData);
			if (CollapsedLogs.Count > _maxLogCount + 1)
			{
				CollapsedLogs.RemoveAt(0);
			}
		}
	}
}
