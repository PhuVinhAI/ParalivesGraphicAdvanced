using System.Collections;

namespace TriLibCore.Utils;

public static class ArrayUtils
{
	public static string DebugArray(IEnumerable array)
	{
		string text = "";
		foreach (object item in array)
		{
			text += $"{item},";
		}
		return text;
	}
}
