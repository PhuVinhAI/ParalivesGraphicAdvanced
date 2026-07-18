using System;
using System.IO;

namespace TriLibCore.Ply;

public class PlyStreamReader : StreamReader
{
	public const char SpaceChar = ' ';

	public const char TabChar = '\t';

	public const char CRChar = '\r';

	public const char LFChar = '\n';

	private readonly char[] _charStream = new char[1024];

	public int Line => 0;

	public int Column => 0;

	public long Position { get; private set; }

	public string ReadToken(bool required = true, bool ignoreSpaces = false)
	{
		int num = 0;
		bool flag = true;
		bool flag2 = false;
		while (flag)
		{
			int num2 = Peek();
			if (num2 >= 0)
			{
				switch ((char)(ushort)num2)
				{
				case '\n':
					Read();
					Position++;
					flag2 = true;
					flag = false;
					break;
				case '\t':
				case '\r':
				case ' ':
					Read();
					Position++;
					break;
				default:
					flag = false;
					break;
				}
			}
			else
			{
				flag = false;
			}
		}
		flag = !flag2 && !base.EndOfStream;
		while (flag)
		{
			int num3 = Peek();
			if (num3 >= 0)
			{
				char c = (char)num3;
				switch (c)
				{
				case '\n':
					flag = false;
					break;
				case '\r':
					Read();
					Position++;
					break;
				case '\t':
				case ' ':
					if (ignoreSpaces)
					{
						_charStream[num++] = c;
						Read();
						Position++;
					}
					else
					{
						flag = false;
					}
					break;
				default:
					_charStream[num++] = c;
					Read();
					Position++;
					break;
				}
			}
			else
			{
				flag = false;
			}
		}
		string text = ((num > 0) ? new string(_charStream, 0, num) : null);
		if (required && text == null)
		{
			throw new Exception($"Required token missing at row {Line} and col {Column}");
		}
		return text;
	}

	public string ReadValidToken()
	{
		string text;
		do
		{
			text = ReadToken(required: false);
		}
		while (text == null && !base.EndOfStream);
		return text;
	}

	public PlyStreamReader(Stream stream)
		: base(stream)
	{
	}
}
