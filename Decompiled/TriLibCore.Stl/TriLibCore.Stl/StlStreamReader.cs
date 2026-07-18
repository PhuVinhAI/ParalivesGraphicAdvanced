using System;
using System.Globalization;
using System.IO;
using System.Text;
using TriLibCore.Utils;

namespace TriLibCore.Stl;

public class StlStreamReader : StreamReader
{
	public const char SpaceChar = ' ';

	public const char TabChar = '\t';

	public const char CRChar = '\r';

	public const char LFChar = '\n';

	private int _endOfLinePointer;

	private readonly char[] _charStream = new char[1024];

	private int _charPosition;

	public int Line { get; private set; }

	public int Column => (int)(BaseStream.Position - _endOfLinePointer);

	public float ReadTokenAsFloat(bool required = true)
	{
		if (ReadToken(required) == 0L)
		{
			return -1f;
		}
		if (!GetTokenAsFloat(out var value))
		{
			throw new Exception($"Expected float value at row {Line} and col {Column}");
		}
		return value;
	}

	public string ReadTokenAsString(bool required = true, bool ignoreSpaces = false)
	{
		if (ReadToken(required, ignoreSpaces) != 0L)
		{
			return GetTokenAsString();
		}
		return null;
	}

	public bool TokenStartsWith(string value)
	{
		if (value.Length > _charStream.Length)
		{
			return false;
		}
		for (int i = 0; i < value.Length; i++)
		{
			if (_charStream[i] != value[i])
			{
				return false;
			}
		}
		return true;
	}

	public int GetCharAt(int index)
	{
		return _charStream[index];
	}

	public string GetTokenAsString()
	{
		return new string(_charStream, 0, _charPosition);
	}

	public bool GetTokenAsFloat(out float value)
	{
		return float.TryParse(new string(_charStream, 0, _charPosition), NumberStyles.Any, CultureInfo.InvariantCulture, out value);
	}

	public bool GetTokenAsInt(out int value)
	{
		return int.TryParse(new string(_charStream, 0, _charPosition), NumberStyles.Any, CultureInfo.InvariantCulture, out value);
	}

	public long ReadToken(bool required = true, bool ignoreSpaces = false)
	{
		_charPosition = 0;
		bool flag = true;
		bool flag2 = false;
		while (flag)
		{
			int num = Peek();
			if (num >= 0)
			{
				switch ((char)(ushort)num)
				{
				case '\n':
					Read();
					flag2 = true;
					flag = false;
					break;
				case '\t':
				case '\r':
				case ' ':
					Read();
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
			int num2 = Peek();
			if (num2 >= 0)
			{
				char c = (char)num2;
				switch (c)
				{
				case '\n':
					flag = false;
					break;
				case '\r':
					Read();
					break;
				case '\t':
				case ' ':
					if (ignoreSpaces)
					{
						_charStream[_charPosition++] = c;
						Read();
					}
					else
					{
						flag = false;
					}
					break;
				default:
					_charStream[_charPosition++] = c;
					Read();
					break;
				}
			}
			else
			{
				flag = false;
			}
		}
		if (required && _charPosition == 0)
		{
			throw new Exception($"Required token missing at row {Line} and col {Column}");
		}
		if (_charPosition != 0)
		{
			return HashUtils.GetHash(_charStream, _charPosition);
		}
		return 0L;
	}

	public StlStreamReader(Stream stream)
		: base(stream)
	{
	}

	public StlStreamReader(Stream stream, bool detectEncodingFromByteOrderMarks)
		: base(stream, detectEncodingFromByteOrderMarks)
	{
	}

	public StlStreamReader(Stream stream, Encoding encoding)
		: base(stream, encoding)
	{
	}

	public StlStreamReader(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks)
		: base(stream, encoding, detectEncodingFromByteOrderMarks)
	{
	}

	public StlStreamReader(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize)
		: base(stream, encoding, detectEncodingFromByteOrderMarks, bufferSize)
	{
	}

	public StlStreamReader(string path)
		: base(path)
	{
	}

	public StlStreamReader(string path, bool detectEncodingFromByteOrderMarks)
		: base(path, detectEncodingFromByteOrderMarks)
	{
	}

	public StlStreamReader(string path, Encoding encoding)
		: base(path, encoding)
	{
	}

	public StlStreamReader(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks)
		: base(path, encoding, detectEncodingFromByteOrderMarks)
	{
	}

	public StlStreamReader(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize)
		: base(path, encoding, detectEncodingFromByteOrderMarks, bufferSize)
	{
	}
}
