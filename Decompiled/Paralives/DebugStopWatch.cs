using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

public class DebugStopWatch
{
	private class LevelTimes
	{
		public string Name;

		public string Caller;

		public int LineNumber;

		public string FilePath;

		public long ElapsedTicks;

		public List<LevelTimes> SubLevels = new List<LevelTimes>();

		public LevelTimes Parent;

		public LevelTimes(string name, LevelTimes parent = null)
		{
			Name = name;
			Parent = parent;
		}
	}

	private struct StartData
	{
		public string Name;

		public string Caller;

		public int LineNumber;

		public string FilePath;

		public long StartTime;
	}

	private Stack<long> _stopWatchs = new Stack<long>();

	private LevelTimes levelRoot = new LevelTimes("Root");

	private LevelTimes currentLevel;

	private Stopwatch StopWatch = new Stopwatch();

	public DebugStopWatch()
	{
		currentLevel = levelRoot;
		StopWatch.Start();
	}

	public void Start(string name, [CallerMemberName] string caller = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		_stopWatchs.Push(StopWatch.ElapsedTicks);
		LevelTimes item = new LevelTimes(name, currentLevel)
		{
			Caller = caller,
			LineNumber = lineNumber,
			FilePath = filePath
		};
		currentLevel.SubLevels.Add(item);
		currentLevel = item;
	}

	public void StopOneLevel()
	{
		if (_stopWatchs.Count != 0)
		{
			long num = _stopWatchs.Pop();
			currentLevel.ElapsedTicks = StopWatch.ElapsedTicks - num;
			currentLevel = currentLevel.Parent;
		}
	}

	public void PrintFirstLevelResultsIfTimeIsMoreThen(long printOverMs)
	{
		foreach (LevelTimes subLevel in levelRoot.SubLevels)
		{
			if (subLevel.ElapsedTicks > printOverMs)
			{
				UnityEngine.Debug.Log(LevelToString(subLevel, 0));
			}
		}
	}

	public void PrintAll()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (LevelTimes subLevel in levelRoot.SubLevels)
		{
			stringBuilder.Append(LevelToString(subLevel, 0));
		}
		UnityEngine.Debug.Log(stringBuilder.ToString());
	}

	public string GetPrintString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (LevelTimes subLevel in levelRoot.SubLevels)
		{
			stringBuilder.Append(LevelToString(subLevel, 0));
		}
		return stringBuilder.ToString();
	}

	private string LevelToString(LevelTimes level, int indentation)
	{
		StringBuilder stringBuilder = new StringBuilder();
		float num = (float)level.ElapsedTicks / ((float)Stopwatch.Frequency / 1000f);
		string arg = $"<a href=\"{level.FilePath}\" line=\"{level.LineNumber}\">{level.Name} </a>";
		stringBuilder.AppendLine(new string(' ', indentation * 4) + $"{arg} ({num} ms)");
		foreach (LevelTimes subLevel in level.SubLevels)
		{
			stringBuilder.Append(LevelToString(subLevel, indentation + 1));
		}
		return stringBuilder.ToString();
	}
}
