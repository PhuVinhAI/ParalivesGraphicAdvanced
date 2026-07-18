using System;
using System.Globalization;
using System.IO;
using TriLibCore.Utils;

namespace TriLibCore.Obj;

public class ObjStreamReader : StreamReader
{
	public const char NullChar = '\0';

	public const char SpaceChar = ' ';

	public const char TabChar = '\t';

	public const char LineWrapChar = '\\';

	public const char ElementSeparatorChar = '/';

	public const char CommentChar = '#';

	public const char CRChar = '\r';

	public const char LFChar = '\n';

	public const char HyphenChar = '-';

	private int _endOfLinePointer;

	private readonly char[] _charStream = new char[1024];

	private int _charPosition;

	public int Line { get; private set; }

	public int Column => (int)(BaseStream.Position - _endOfLinePointer);

	public float ReadTokenAsFloat(bool required = true, bool ignoreLineWrapChar = false, bool ignoreElementSeparatorChar = true)
	{
		if (ReadToken(required, ignoreLineWrapChar, ignoreElementSeparatorChar) == 0L)
		{
			return -1f;
		}
		if (!GetTokenAsFloat(out var value))
		{
			throw new Exception($"Expected float value at row {Line} and col {Column}");
		}
		return value;
	}

	public string ReadTokenAsString(bool required = true, bool ignoreLineWrapChar = false, bool ignoreElementSeparatorChar = true, bool ignoreSpaces = false, bool stopOnHyphen = false)
	{
		if (ReadToken(required, ignoreLineWrapChar, ignoreElementSeparatorChar, ignoreSpaces, stopOnHyphen) != 0L)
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
		string text = new string(_charStream, 0, _charPosition);
		if (!float.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
		{
			return text.Equals("nan", StringComparison.InvariantCultureIgnoreCase);
		}
		return true;
	}

	public bool GetTokenAsInt(out int value)
	{
		string text = new string(_charStream, 0, _charPosition);
		if (!int.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
		{
			return text.Equals("nan", StringComparison.InvariantCultureIgnoreCase);
		}
		return true;
	}

	public long ReadToken(bool required = true, bool ignoreLineWrapChar = false, bool ignoreElementSeparatorChar = true, bool ignoreSpaces = false, bool stopOnHyphen = false)
	{
		_charPosition = 0;
		char c = '\0';
		bool flag = true;
		bool flag2 = false;
		while (flag)
		{
			int num = Peek();
			if (num >= 0)
			{
				char c2 = (char)num;
				switch (c2)
				{
				case '\n':
					c = c2;
					Read();
					flag2 = true;
					flag = false;
					break;
				case '#':
					do
					{
						c = c2;
						int num2 = Read();
						if (num2 < 0)
						{
							break;
						}
						c2 = (char)num2;
					}
					while (c2 != '\n');
					flag = false;
					break;
				case '\0':
				case '\t':
				case '\r':
				case ' ':
				case '\\':
					c = c2;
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
			int num3 = Peek();
			if (num3 >= 0)
			{
				char c3 = (char)num3;
				switch (c3)
				{
				case '\n':
					flag = false;
					continue;
				case '/':
					if (ignoreElementSeparatorChar || stopOnHyphen)
					{
						_charStream[_charPosition++] = c3;
						c = c3;
						Read();
						continue;
					}
					if (_charPosition == 0)
					{
						_charStream[_charPosition++] = c3;
						c = c3;
						Read();
					}
					flag = false;
					continue;
				case '\0':
				case '\r':
					c = c3;
					Read();
					continue;
				case '-':
					if (stopOnHyphen && (c == ' ' || c == '\t'))
					{
						flag = false;
						continue;
					}
					break;
				case '\t':
				case ' ':
					if (ignoreSpaces || stopOnHyphen)
					{
						_charStream[_charPosition++] = c3;
						c = c3;
						Read();
					}
					else
					{
						flag = false;
					}
					continue;
				case '\\':
					if (ignoreLineWrapChar || stopOnHyphen)
					{
						_charStream[_charPosition++] = c3;
					}
					c = c3;
					Read();
					continue;
				}
				_charStream[_charPosition++] = c3;
				c = c3;
				Read();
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

	public ObjStreamReader(Stream stream)
		: base(stream)
	{
	}
}
