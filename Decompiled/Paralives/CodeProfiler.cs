using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

public class CodeProfiler
{
	private class ProfilingSection
	{
		public string Name;

		public string Caller;

		public int LineNumber;

		public string FilePath;

		public long StartTime;

		public long ElapsedTicks;

		public bool IsRunning;

		public long MemoryAtStart;

		public long MemoryUsed;

		public List<ProfilingSection> SubSection = new List<ProfilingSection>();

		public ProfilingSection Parent;

		public ProfilingSection(string name, ProfilingSection parent = null)
		{
			Name = name;
			Parent = parent;
			IsRunning = true;
			MemoryAtStart = 0L;
			MemoryUsed = 0L;
		}
	}

	public enum ProfilingMode
	{
		ExecutionTime = 1,
		MemoryUsage,
		All
	}

	private ProfilingSection _root;

	private readonly Stopwatch _stopWatch = new Stopwatch();

	private ProfilingSection _currentLevel;

	private readonly ProfilingMode _profilingMode;

	public CodeProfiler(ProfilingMode profilingMode = ProfilingMode.ExecutionTime)
	{
		_profilingMode = profilingMode;
		_root = new ProfilingSection("Root");
		_currentLevel = _root;
		_stopWatch.Start();
	}

	public void Start(string name, [CallerMemberName] string caller = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		for (int i = 0; i < _currentLevel.SubSection.Count; i++)
		{
			if (_currentLevel.SubSection[i].Name == name)
			{
				_currentLevel = _currentLevel.SubSection[i];
				if (!_currentLevel.IsRunning)
				{
					_currentLevel.StartTime = _stopWatch.ElapsedTicks;
				}
				_currentLevel.IsRunning = true;
				return;
			}
		}
		ProfilingSection profilingSection = new ProfilingSection(name, _currentLevel)
		{
			Caller = caller,
			LineNumber = lineNumber,
			FilePath = filePath,
			StartTime = _stopWatch.ElapsedTicks,
			MemoryAtStart = (_profilingMode.HasFlag(ProfilingMode.MemoryUsage) ? GC.GetTotalMemory(forceFullCollection: false) : 0),
			IsRunning = true
		};
		_currentLevel.SubSection.Add(profilingSection);
		_currentLevel = profilingSection;
	}

	public void StopOneLevel()
	{
		if (_currentLevel.IsRunning)
		{
			_currentLevel.ElapsedTicks += _stopWatch.ElapsedTicks - _currentLevel.StartTime;
			if (_profilingMode.HasFlag(ProfilingMode.MemoryUsage))
			{
				_currentLevel.MemoryUsed = GC.GetTotalMemory(forceFullCollection: false) - _currentLevel.MemoryAtStart;
			}
			_currentLevel.IsRunning = false;
			if (_currentLevel.Parent != null)
			{
				_currentLevel = _currentLevel.Parent;
			}
		}
	}

	public void Reset()
	{
		_root = new ProfilingSection("Root");
		_currentLevel = _root;
		_stopWatch.Restart();
	}

	public float GetTotalMilliseconds()
	{
		if (!_root.IsRunning)
		{
			return (float)_root.ElapsedTicks / (float)_root.ElapsedTicks;
		}
		return (float)(_stopWatch.ElapsedTicks - _root.StartTime) / 10000f;
	}

	public long GetTotalMemoryUsed()
	{
		return _root.MemoryUsed;
	}

	public void WriteToFile(string fileName)
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
		string text = "/" + fileName + ".txt";
		if (!Directory.Exists(folderPath))
		{
			Directory.CreateDirectory(folderPath);
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (ProfilingSection item in _root.SubSection)
		{
			stringBuilder.Append(LevelToString(item, 0, includeCallingFunctionNames: false, nameIsOnlyName: true));
		}
		AssetManager.WriteAllText(folderPath + text, stringBuilder.ToString());
	}

	public string GetFormattedResults(bool includeCallingFunctionNames = false, bool includeURLs = true)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (ProfilingSection item in _root.SubSection)
		{
			stringBuilder.Append(LevelToString(item, 0, includeCallingFunctionNames, nameIsOnlyName: false, includeURLs));
		}
		return stringBuilder.ToString();
	}

	public void PrintAll(bool includeCallingFunctionNames = false, bool includeURLs = true)
	{
		string formattedResults = GetFormattedResults(includeCallingFunctionNames, includeURLs);
		if (formattedResults.Length != 0)
		{
			UnityEngine.Debug.Log(formattedResults.ToString());
		}
	}

	private string LevelToString(ProfilingSection level, int indentation, bool includeCallingFunctionNames, bool nameIsOnlyName = false, bool includeURLs = true)
	{
		StringBuilder stringBuilder = new StringBuilder();
		float num = (float)level.ElapsedTicks / 10000f;
		string text = (includeCallingFunctionNames ? (level.Caller + " - ") : "");
		string text2 = (includeURLs ? $"<a href=\"{level.FilePath}\" line=\"{level.LineNumber}\">{text}{level.Name} </a>" : (text + level.Name));
		if (nameIsOnlyName)
		{
			text2 = level.Name;
		}
		string text3 = (_profilingMode.HasFlag(ProfilingMode.ExecutionTime) ? $"{num:N2} ms" : "");
		string text4 = (_profilingMode.HasFlag(ProfilingMode.MemoryUsage) ? (GetFormatedMemory(level.MemoryUsed) ?? "") : "");
		stringBuilder.AppendLine(new string(' ', indentation * 4) + text2 + " (" + text3 + ((text3 != "" && text4 != "") ? " - " : "") + text4 + ")");
		foreach (ProfilingSection item in level.SubSection)
		{
			stringBuilder.Append(LevelToString(item, indentation + 1, includeCallingFunctionNames, nameIsOnlyName: false, includeURLs));
		}
		return stringBuilder.ToString();
	}

	private string GetFormatedMemory(long memoryUsedInByte)
	{
		float num = memoryUsedInByte;
		if (num > 1048576f)
		{
			return $"{(float)memoryUsedInByte / 1048576f:0.00} MB";
		}
		if (num > 1024f)
		{
			return $"{(float)memoryUsedInByte / 1024f:0.00} KB";
		}
		return $"{memoryUsedInByte} B";
	}
}
