using System;
using System.IO;
using TriLibCore.Utils;

namespace TriLibCore.Fbx.ASCII;

public class FBXASCIIReader : StreamReader
{
	private const char NullChar = '\0';

	private const char SpaceChar = ' ';

	private const char TabChar = '\t';

	private const char CommentChar = ';';

	private const char SemiColonChar = ',';

	private const char ColonChar = ':';

	private const char CRChar = '\r';

	private const char LFChar = '\n';

	private const char CurlyOpenChar = '{';

	private const char CurlyCloseChar = '}';

	private const char QuotationChar = '"';

	private const char AsteriskChar = '*';

	private readonly char[] _charStream = new char[1048576];

	private int _charPosition;

	private int _position;

	private int _endOfLinePosition;

	private long _lastToken;

	private readonly FBXProcessor _processor;

	private const long semiColonToken = 34902897112120551L;

	private const long colon_Token = 34902897112120565L;

	private const long curlyOpen_token = 34902897112120630L;

	private const long curlyClose_token = 34902897112120632L;

	public int Position => _position;

	public int Line { get; private set; }

	public int Column => Position - _endOfLinePosition;

	public override int Read()
	{
		_position++;
		return base.Read();
	}

	public FBXNode ReadDocument()
	{
		int nodesCount = 1;
		int propertiesCount = 0;
		int firstNodeIndex = -1;
		int nodesCount2 = ReadAllNodes(ref nodesCount, ref propertiesCount, ref firstNodeIndex, countOnly: true);
		_processor.ActiveASCIIReader = this;
		_processor.SetupNodesBuffer(nodesCount);
		_processor.SetupPropertiesBuffer(propertiesCount);
		nodesCount = 1;
		propertiesCount = 0;
		firstNodeIndex = -1;
		FBXNode fBXNode = new FBXNode(_processor, "FBXRoot", default(FBXProperties), nodesCount2);
		ReadAllNodes(ref nodesCount, ref propertiesCount, ref firstNodeIndex);
		fBXNode.FirstNodeIndex = firstNodeIndex;
		_processor.AddNode(fBXNode);
		return fBXNode;
	}

	private void Reset()
	{
		Line = 0;
		_position = 0;
		_endOfLinePosition = 0;
		BaseStream.Seek(0L, SeekOrigin.Begin);
	}

	private int ReadAllNodes(ref int nodesCount, ref int propertiesCount, ref int firstNodeIndex, bool countOnly = false)
	{
		Reset();
		int lastNodeIndex = -1;
		int innerNodesCount = 0;
		int basePropertyIndex = -1;
		string path = "";
		while (!base.EndOfStream)
		{
			ReadAndProcessNode(ref nodesCount, ref propertiesCount, ref firstNodeIndex, countOnly, isArrayParent: false, ref lastNodeIndex, ref innerNodesCount, ref basePropertyIndex, path);
		}
		return innerNodesCount;
	}

	private void ReadAndProcessNode(ref int nodesCount, ref int propertiesCount, ref int firstNodeIndex, bool countOnly, bool isArrayParent, ref int lastNodeIndex, ref int innerNodesCount, ref int basePropertyIndex, string path)
	{
		ReadNextValidToken();
		if (_lastToken == 34902897112120632L || base.EndOfStream)
		{
			return;
		}
		FBXNode node = ReadNode(ref nodesCount, ref propertiesCount, countOnly, isArrayParent, path);
		if (!countOnly)
		{
			int num = _processor.AddNode(node);
			if (lastNodeIndex == -1)
			{
				if (isArrayParent)
				{
					basePropertyIndex = node.Properties.BasePropertyIndex;
				}
				firstNodeIndex = num;
			}
			else
			{
				_processor.SetNodeNext(lastNodeIndex, num);
			}
			lastNodeIndex = num;
		}
		innerNodesCount++;
	}

	private FBXNode ReadNode(ref int nodesCount, ref int propertiesCount, bool countOnly = false, bool isArrayChild = false, string path = null)
	{
		string tokenAsString = GetTokenAsString();
		ReadNextValidToken(required: true);
		if (_lastToken != 34902897112120565L)
		{
			throw new Exception("Expected: colon");
		}
		int result = -1;
		int basePropertyIndex = -1;
		int num = 0;
		bool isArrayParent = false;
		ReadNextValidToken();
		while ((isArrayChild && _lastToken != 34902897112120632L) || (!isArrayChild && _lastToken != 0L && _lastToken != 34902897112120630L))
		{
			if (_lastToken != 34902897112120551L && _lastToken != 0L)
			{
				if (!isArrayChild && _charStream[0] == '*')
				{
					int.TryParse(new string(_charStream, 1, _charPosition - 1), out result);
					isArrayParent = true;
				}
				else
				{
					if (!countOnly)
					{
						FBXProperty property = default(FBXProperty);
						bool flag = _charStream[0] == '"';
						if ((flag && _charPosition > 1) || !flag)
						{
							property.StringValue = GetTokenAsString(flag);
							property.ArrayLength = (flag ? (_charPosition - 2) : _charPosition);
							property.DecodedMemoryStream = BaseStream;
							if (result == -1)
							{
								result = 1;
							}
						}
						if (basePropertyIndex == -1)
						{
							basePropertyIndex = _processor.PropertiesCount;
						}
						_processor.AddProperty(property);
					}
					num++;
				}
			}
			bool flag2 = _lastToken == 34902897112120551L;
			do
			{
				ReadToken(required: false);
			}
			while (flag2 && _lastToken == 0L);
		}
		propertiesCount += num;
		int firstNodeIndex = -1;
		int lastNodeIndex = -1;
		int innerNodesCount = 0;
		bool flag3 = _lastToken == 34902897112120630L;
		if (!isArrayChild)
		{
			while (!base.EndOfStream && ((flag3 && _lastToken != 34902897112120632L) || (!flag3 && _lastToken != 0L)))
			{
				ReadAndProcessNode(ref nodesCount, ref propertiesCount, ref firstNodeIndex, countOnly, isArrayParent, ref lastNodeIndex, ref innerNodesCount, ref basePropertyIndex, path);
			}
		}
		FBXNode result2 = default(FBXNode);
		if (!countOnly)
		{
			result2 = new FBXNode(properties: new FBXProperties(_processor, num, basePropertyIndex, result), processor: _processor, name: tokenAsString, nodesCount: innerNodesCount);
			result2.FirstNodeIndex = firstNodeIndex;
		}
		if (flag3 && _lastToken == 34902897112120632L)
		{
			_lastToken = 0L;
		}
		nodesCount++;
		return result2;
	}

	private string GetTokenAsString(bool isString = false)
	{
		return new string(_charStream, isString ? 1 : 0, isString ? (_charPosition - 2) : _charPosition);
	}

	private long ReadNextValidToken(bool required = false, bool ignoreSpace = false)
	{
		long num;
		do
		{
			num = ReadToken(required: false, ignoreSpace);
		}
		while (num == 0L && !base.EndOfStream);
		return num;
	}

	private long ReadToken(bool required = true, bool ignoreSpaces = false)
	{
		_charPosition = 0;
		while (true)
		{
			bool flag = false;
			bool flag2 = true;
			bool flag3 = false;
			while (flag2)
			{
				int num = Peek();
				if (num >= 0)
				{
					switch ((char)(ushort)num)
					{
					case '\n':
						_endOfLinePosition = Position;
						Line++;
						Read();
						flag3 = true;
						flag2 = false;
						break;
					case '"':
						flag = true;
						flag2 = false;
						break;
					case ',':
					case ':':
					case '{':
					case '}':
						flag2 = false;
						break;
					case ';':
					{
						char c;
						do
						{
							int num2 = Read();
							if (num2 < 0)
							{
								break;
							}
							c = (char)num2;
						}
						while (c != '\n');
						flag2 = false;
						break;
					}
					case '\0':
					case '\t':
					case '\r':
					case ' ':
						Read();
						break;
					default:
						flag2 = false;
						break;
					}
				}
				else
				{
					flag2 = false;
				}
			}
			flag2 = !flag3 && !base.EndOfStream;
			while (true)
			{
				if (flag2)
				{
					int num3 = Peek();
					if (!flag && num3 == 59)
					{
						break;
					}
					if (num3 >= 0)
					{
						char c2 = (char)num3;
						if (flag)
						{
							_charStream[_charPosition++] = c2;
							if (c2 == '\n')
							{
								_endOfLinePosition = Position;
								Line++;
							}
							Read();
							if (c2 == '"' && _charPosition > 1)
							{
								flag2 = false;
							}
							continue;
						}
						switch (c2)
						{
						case '\n':
							_endOfLinePosition = Position;
							Line++;
							flag2 = false;
							break;
						case ',':
						case ':':
						case '{':
						case '}':
							if (_charPosition == 0)
							{
								_charStream[_charPosition++] = c2;
								Read();
							}
							flag2 = false;
							break;
						case '\0':
						case '\r':
							Read();
							break;
						case '\t':
						case ' ':
							if (ignoreSpaces)
							{
								_charStream[_charPosition++] = c2;
								Read();
							}
							else
							{
								flag2 = false;
							}
							break;
						default:
							_charStream[_charPosition++] = c2;
							Read();
							break;
						}
					}
					else
					{
						flag2 = false;
					}
					continue;
				}
				if (required && _charPosition == 0)
				{
					throw new Exception($"Required token missing at row {Line} and col {Column}");
				}
				return _lastToken = ((_charPosition == 0) ? 0 : HashUtils.GetHash(_charStream, _charPosition));
			}
		}
	}

	public FBXASCIIReader(FBXProcessor processor, Stream stream)
		: this(stream)
	{
		_processor = processor;
	}

	public FBXASCIIReader(Stream stream)
		: base(stream)
	{
	}
}
