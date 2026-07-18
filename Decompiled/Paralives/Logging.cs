using System.Runtime.CompilerServices;
using UnityEngine;

public static class Logging<T>
{
	public static void Log(string message, [CallerMemberName] string caller = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		Debug.Log($"[{Time.frameCount}] <a href=\"{filePath}\" line=\"{lineNumber}\">{typeof(T).Name}.{caller} </a>: {message}");
	}

	public static void LogError(string message, [CallerMemberName] string caller = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		Debug.LogError($"[{Time.frameCount}] <a href=\"{filePath}\" line=\"{lineNumber}\">{typeof(T).Name}.{caller} </a>: {message}");
	}

	public static void LogFrameless(string message, [CallerMemberName] string caller = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		Debug.Log($"<a href=\"{filePath}\" line=\"{lineNumber}\">{typeof(T).Name}.{caller} </a>: {message}");
	}
}
public static class Logging
{
	public static void Log(string message, [CallerMemberName] string caller = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		Debug.Log($"[{Time.frameCount}] <a href=\"{filePath}\" line=\"{lineNumber}\">asset{caller} </a>: {message}");
	}

	public static void LogFrameless(string message, [CallerMemberName] string caller = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		Debug.Log($"<a href=\"{filePath}\" line=\"{lineNumber}\">asset{caller} </a>: {message}");
	}
}
