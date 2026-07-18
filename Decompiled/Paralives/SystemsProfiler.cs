using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Setting;

public class SystemsProfiler : ParaSystemBase
{
	public static readonly Dictionary<Type, List<long>> _systemTimeFramesOverThresholdFrameValues = new Dictionary<Type, List<long>>();

	public static readonly Dictionary<Type, List<long>> _systemMemoryFramesOverThresholdFrameValues = new Dictionary<Type, List<long>>();

	public static ulong TotalFrames { get; set; }

	public override void Update()
	{
		SystemManager instance = SystemManager.Instance;
		long num = 50000L;
		int num2 = 1;
		if (!Settings.Get<Loggers>().LogSystemsProfiler)
		{
			if (TotalFrames != 0)
			{
				_systemTimeFramesOverThresholdFrameValues.Clear();
				_systemMemoryFramesOverThresholdFrameValues.Clear();
				TotalFrames = 0uL;
			}
			return;
		}
		foreach (KeyValuePair<Type, long> systemExecutionTimeInTick in instance.SystemExecutionTimeInTicks)
		{
			Type key = systemExecutionTimeInTick.Key;
			long value = systemExecutionTimeInTick.Value;
			if (value > num)
			{
				if (!_systemTimeFramesOverThresholdFrameValues.ContainsKey(key))
				{
					_systemTimeFramesOverThresholdFrameValues.Add(key, new List<long>());
				}
				_systemTimeFramesOverThresholdFrameValues[key].Add(value);
			}
		}
		foreach (KeyValuePair<Type, long> item in instance.SystemMemoryAllocation)
		{
			Type key2 = item.Key;
			long value2 = item.Value;
			if (value2 > num2)
			{
				if (!_systemMemoryFramesOverThresholdFrameValues.ContainsKey(key2))
				{
					_systemMemoryFramesOverThresholdFrameValues.Add(key2, new List<long>());
				}
				_systemMemoryFramesOverThresholdFrameValues[key2].Add(value2);
			}
		}
		TotalFrames++;
		if (TotalFrames % 60 == 0L && _systemTimeFramesOverThresholdFrameValues.Count > 0)
		{
			List<(double, string)> list = new List<(double, string)>();
			_systemTimeFramesOverThresholdFrameValues.Select((KeyValuePair<Type, List<long>> x) => x.Key.Name.Length).Max();
			foreach (Type key3 in _systemTimeFramesOverThresholdFrameValues.Keys)
			{
				_systemTimeFramesOverThresholdFrameValues[key3].Sum();
				long num3 = _systemTimeFramesOverThresholdFrameValues[key3].Max();
				double num4 = (double)_systemTimeFramesOverThresholdFrameValues[key3].Count / (double)TotalFrames * 100.0;
				double time = _systemTimeFramesOverThresholdFrameValues[key3].Average();
				string formatedTime = GetFormatedTime(time, 5f);
				string formatedTime2 = GetFormatedTime(num3, 20f);
				list.Add((num4, $"-System {key3.Name}:\n\tFrame Over: <color=#aa55dd>{num4:F2}%</color>\tAverage Execution Time: {formatedTime}\t Longest Frame: {formatedTime2}\t Total Frames: {_systemTimeFramesOverThresholdFrameValues[key3].Count}"));
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine($"System Benchmark of frames over {num / 10000}ms, after {TotalFrames} frames :");
			foreach (var item2 in list.OrderByDescending(((double, string) tm) => tm.Item1))
			{
				stringBuilder.AppendLine(item2.Item2);
			}
			Logger<SystemsProfiler>.GetLogger()?.LogMsg(stringBuilder.ToString(), "Update", 85, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\General\\SystemsProfiler.cs");
		}
		if (TotalFrames % 60 != 0L || _systemMemoryFramesOverThresholdFrameValues.Count <= 0)
		{
			return;
		}
		List<(double, string)> list2 = new List<(double, string)>();
		_systemMemoryFramesOverThresholdFrameValues.Max((KeyValuePair<Type, List<long>> x) => x.Key.Name.Length);
		foreach (Type key4 in _systemMemoryFramesOverThresholdFrameValues.Keys)
		{
			_systemMemoryFramesOverThresholdFrameValues[key4].Sum();
			long memory = _systemMemoryFramesOverThresholdFrameValues[key4].Max();
			double num5 = (double)_systemMemoryFramesOverThresholdFrameValues[key4].Count / (double)TotalFrames * 100.0;
			double num6 = _systemMemoryFramesOverThresholdFrameValues[key4].Average();
			string formatedMemory = GetFormatedMemory((long)num6, 5120L);
			string formatedMemory2 = GetFormatedMemory(memory, 20480L);
			list2.Add((num5, $"-System {key4.Name}:\n\tFrame Over: <color=#aa55dd>{num5:F2}%</color>\tAverage Memory Allocation: {formatedMemory}\t Longest Frame: {formatedMemory2}\t Total Frames: {_systemMemoryFramesOverThresholdFrameValues[key4].Count}"));
		}
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.AppendLine($"System Benchmark of memory allocations over {(double)num2 / 1024.0:0.00} KB, after {TotalFrames} frames :");
		foreach (var item3 in list2.OrderByDescending(((double, string) tm) => tm.Item1))
		{
			stringBuilder2.AppendLine(item3.Item2);
		}
		Logger<SystemsProfiler>.GetLogger()?.LogMsg(stringBuilder2.ToString(), "Update", 110, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\General\\SystemsProfiler.cs");
	}

	private string GetFormatedTime(double time, float highThresholdInMs)
	{
		double totalMilliseconds = new TimeSpan((long)time).TotalMilliseconds;
		string arg = ((totalMilliseconds < (double)highThresholdInMs) ? "#4488bb" : "#bb4444");
		return $"<color={arg}>{totalMilliseconds:00.00} ms</color>";
	}

	private string GetFormatedMemory(long memory, long highThresholdInBytes)
	{
		string arg = ((memory < highThresholdInBytes) ? "#4488bb" : "#bb4444");
		return $"<color={arg}>{(double)memory / 1024.0:0.00} KB</color>";
	}
}
