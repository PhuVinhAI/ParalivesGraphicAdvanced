using System;
using UnityEngine;

public class ConsoleLogItemData
{
	public ulong ID;

	public float TimeSinceStartupInSeconds;

	public TimeSpan RealLifeTimeOfDay;

	public string Log;

	public string StackTrace;

	public LogType Type;

	public int CollapsedCount;

	public string LogAndStrackTrace => Log + Environment.NewLine + StackTrace;
}
