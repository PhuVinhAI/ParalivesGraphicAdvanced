using System.IO;
using System.Text;

namespace HDRLoader;

internal static class BinaryReaderExtension
{
	public static string ReadLine(this BinaryReader reader)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		while (!flag)
		{
			char c;
			try
			{
				c = reader.ReadChar();
			}
			catch (EndOfStreamException)
			{
				if (stringBuilder.Length == 0)
				{
					return null;
				}
				break;
			}
			switch (c)
			{
			case '\r':
				if (reader.PeekChar() == 10)
				{
					reader.ReadChar();
				}
				flag = true;
				break;
			case '\n':
				flag = true;
				break;
			default:
				stringBuilder.Append(c);
				break;
			}
		}
		return stringBuilder.ToString();
	}

	public static void ReadFully(this BinaryReader stream, byte[] buffer, int offset = 0, int? expected = null)
	{
		if (!expected.HasValue)
		{
			expected = buffer.Length;
		}
		if (stream.Read(buffer, offset, expected.Value) != expected.Value)
		{
			throw new EndOfStreamException();
		}
	}
}
