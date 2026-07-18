using System;
using System.Diagnostics;
using UnityEngine;

public class GitService
{
	private static int _cachedGameVersion = -1;

	public static bool VersionIsIncorrect = false;

	private static string _cachedGameVersionHash = string.Empty;

	private static int _cachedNumberOfCommitsBehind = -2;

	private static bool _loadedBuiltGameVersionFile;

	public static int GameVersion
	{
		get
		{
			if (_cachedGameVersion == -1 && _cachedGameVersion == -1)
			{
				LoadBuiltGameVersionFile();
				if (Application.isEditor)
				{
					VersionIsIncorrect = true;
				}
			}
			return _cachedGameVersion;
		}
	}

	public static string GameVersionHash
	{
		get
		{
			if (_cachedGameVersionHash == string.Empty)
			{
				LoadBuiltGameVersionFile();
			}
			return _cachedGameVersionHash;
		}
	}

	private static string RemoteBranchName => "origin/master";

	private static string LocalBranchName => "master";

	public static int NumberOfCommitsBehind => -2;

	public static string BuiltGameVersionFileName => "BuiltGameVersion";

	public static string BuiltGameVersionFileNameWithExtension => BuiltGameVersionFileName + ".txt";

	private static void LoadBuiltGameVersionFile()
	{
		if (_loadedBuiltGameVersionFile)
		{
			return;
		}
		_loadedBuiltGameVersionFile = true;
		try
		{
			string[] array = Resources.Load<TextAsset>(BuiltGameVersionFileName).text.Split('/');
			_cachedGameVersion = int.Parse(array[0]);
			_cachedGameVersionHash = array[1];
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning(ex.Message);
		}
	}

	public static string RunGitCommand(string gitCommand)
	{
		string text = "no-git";
		string text2 = "no-git";
		ProcessStartInfo startInfo = new ProcessStartInfo("git", gitCommand)
		{
			CreateNoWindow = true,
			UseShellExecute = false,
			RedirectStandardOutput = true,
			RedirectStandardError = true
		};
		Process process = new Process
		{
			StartInfo = startInfo
		};
		try
		{
			process.Start();
		}
		catch (Exception)
		{
			UnityEngine.Debug.LogWarning("Git is not set-up correctly, required to be on PATH, and to be a git project.");
			return string.Empty;
		}
		text = process.StandardOutput.ReadToEnd();
		text2 = process.StandardError.ReadToEnd();
		process.WaitForExit();
		process.Close();
		if (text.Contains("fatal") || text == "no-git" || text == "")
		{
			throw new Exception("Command: git " + gitCommand + " Failed\n" + text + text2);
		}
		if (text2 != "")
		{
			UnityEngine.Debug.LogWarning("Git Error: " + text2);
		}
		return text;
	}
}
