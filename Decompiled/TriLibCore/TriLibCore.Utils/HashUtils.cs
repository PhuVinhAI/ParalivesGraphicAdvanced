using System.Collections.Generic;

namespace TriLibCore.Utils;

public static class HashUtils
{
	public static long GetHash(string chars)
	{
		long num = 1125899906842597L;
		for (int i = 0; i < chars.Length; i++)
		{
			num = 31 * num + chars[i];
		}
		return num;
	}

	public static long GetHash(IList<char> chars, int count)
	{
		long num = 1125899906842597L;
		for (int i = 0; i < count; i++)
		{
			num = 31 * num + chars[i];
		}
		return num;
	}

	public static long GetHash(IList<byte> bytes, int count)
	{
		long num = 1125899906842597L;
		for (int i = 0; i < count; i++)
		{
			num = 31 * num + bytes[i];
		}
		return num;
	}
}
