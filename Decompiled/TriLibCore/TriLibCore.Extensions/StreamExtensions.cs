using System.IO;
using System.Text.RegularExpressions;
using TriLibCore.Pooling;

namespace TriLibCore.Extensions;

public static class StreamExtensions
{
	public static byte[] ReadBytes(this Stream input)
	{
		using ArrayPool<byte> arrayPool = new ArrayPool<byte>(16384);
		using MemoryStream memoryStream = new MemoryStream();
		int count;
		while ((count = input.Read(arrayPool.Array, 0, arrayPool.Count)) > 0)
		{
			memoryStream.Write(arrayPool.Array, 0, count);
		}
		return memoryStream.ToArray();
	}

	public static bool MatchRegex(this Stream stream, params string[] patterns)
	{
		bool result = true;
		StreamReader streamReader = new StreamReader(stream);
		foreach (string pattern in patterns)
		{
			bool flag = false;
			Regex regex = new Regex(pattern);
			while (!streamReader.EndOfStream)
			{
				string text = streamReader.ReadLine();
				if (text != null && regex.Match(text).Success)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				result = false;
				break;
			}
		}
		stream.Seek(0L, SeekOrigin.Begin);
		return result;
	}

	public static void TryToDispose(this Stream stream)
	{
		try
		{
			stream.Dispose();
		}
		catch
		{
		}
	}
}
