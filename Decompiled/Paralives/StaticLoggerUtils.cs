using System.Runtime.CompilerServices;

public static class StaticLoggerUtils
{
	public static string GetUrledMsg(string msg, [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		return $"<a href=\"{filePath}\" line=\"{lineNumber}\"><color=#c3c3c3c3>{msg}</color></a>";
	}

	public static string GetUrledMsgResult(string msg, bool success, [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		string text = (success ? "#449944" : "#aa0000");
		return $"<a href=\"{filePath}\" line=\"{lineNumber}\"><color={text}>{msg}</color></a>";
	}

	public static string GetUrledMsgError(string msg, [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		return $"<a href=\"{filePath}\" line=\"{lineNumber}\"><color=#aa0000>{msg}</color></a>";
	}

	public static string GetUrledMsgGood(string msg, [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		return $"<a href=\"{filePath}\" line=\"{lineNumber}\"><color=#449944>{msg}</color></a>";
	}
}
