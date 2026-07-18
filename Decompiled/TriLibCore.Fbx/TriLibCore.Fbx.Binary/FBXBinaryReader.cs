using System;
using System.IO;
using System.Text;
using ICSharpCode.SharpZipLib.Zip.Compression;
using ICSharpCode.SharpZipLib.Zip.Compression.Streams;

namespace TriLibCore.Fbx.Binary;

public class FBXBinaryReader : BinaryReader
{
	public const int MaxChars = 1024;

	public readonly char[] Chars = new char[1024];

	public readonly byte[] Buffer = new byte[1024];

	private readonly ReaderBase _reader;

	private bool _is64Bits;

	private int _version;

	public InflaterInputStream InflaterInputStream;

	public Inflater Inflater;

	private readonly FBXProcessor _processor;

	public void Unload()
	{
		if (InflaterInputStream != null)
		{
			InflaterInputStream.Dispose();
			InflaterInputStream = null;
		}
	}

	public FBXBinaryReader(Stream inputStream, ReaderBase reader, FBXProcessor processor)
		: base(inputStream, Encoding.UTF8, leaveOpen: true)
	{
		_reader = reader;
		Inflater = new Inflater(noHeader: true);
		InflaterInputStream = new InflaterInputStream(inputStream, Inflater);
		_processor = processor;
		_processor.FBXBinaryReader = this;
	}

	public FBXNode ReadDocument()
	{
		BaseStream.Seek(23L, SeekOrigin.Begin);
		_version = ReadInt32();
		if (_version < 7000)
		{
			throw new Exception("Only files generated with FBX SDK prior to version 7 can be loaded.");
		}
		_is64Bits = _version >= 7500;
		CountNodes();
		return ReadRootNode();
	}

	public static bool BinaryIsEncoded(FBXProperty binaryProperty)
	{
		if (binaryProperty.PropertyType != 'R' && binaryProperty.PropertyType != 'S')
		{
			return binaryProperty.Encoded;
		}
		return false;
	}

	private void CountNodes()
	{
		int childCount = 1;
		int propertiesCount = 0;
		while (BaseStream.Position < BaseStream.Length && CountChildNodes(ref childCount, ref propertiesCount))
		{
		}
		BaseStream.Seek(27L, SeekOrigin.Begin);
		_processor.SetupNodesBuffer(childCount);
		_processor.SetupPropertiesBuffer(propertiesCount);
	}

	private bool CountChildNodes(ref int childCount, ref int propertiesCount)
	{
		long num;
		long num2;
		long num3;
		if (_is64Bits)
		{
			num = ReadInt64();
			num2 = ReadInt64();
			num3 = ReadInt64();
		}
		else
		{
			num = ReadInt32();
			num2 = ReadInt32();
			num3 = ReadInt32();
		}
		propertiesCount += (int)num2;
		SkipStringEx();
		if (num == 0L && num2 == 0L && num3 == 0L)
		{
			return false;
		}
		BaseStream.Seek(num3, SeekOrigin.Current);
		while (BaseStream.Position < num && CountChildNodes(ref childCount, ref propertiesCount))
		{
		}
		childCount++;
		return true;
	}

	private void SkipStringEx()
	{
		int num = Read7BitEncodedInt();
		if (num > 1024)
		{
			throw new Exception("Invalid string");
		}
		BaseStream.Seek(num, SeekOrigin.Current);
	}

	private string ReadStringEx()
	{
		int num = Read7BitEncodedInt();
		if (num <= 0)
		{
			return null;
		}
		if (num > 1024)
		{
			throw new Exception("Invalid string");
		}
		Array.Clear(Buffer, 0, Buffer.Length);
		Array.Clear(Chars, 0, Chars.Length);
		BaseStream.Read(Buffer, 0, num);
		long hash = FBXProcessor.GetHash(Buffer, num);
		if (!_processor.Strings.TryGetValue(hash, out var value))
		{
			Encoding.UTF8.GetChars(Buffer, 0, num, Chars, 0);
			int num2 = 0;
			int num3 = 0;
			do
			{
				num3 = ((Chars[num2++] == '\0') ? (num3 + 1) : 0);
			}
			while (num2 < Buffer.Length && num3 < 2);
			value = new string(Chars, 0, num2 - 2);
			_processor.Strings.Add(hash, value);
		}
		return value;
	}

	private FBXNode ReadRootNode()
	{
		int num = -1;
		int num2 = -1;
		int num3 = 0;
		while (BaseStream.Position < BaseStream.Length)
		{
			_reader.UpdateLoadingPercentage((float)BaseStream.Position / (float)BaseStream.Length);
			int num4 = ReadNode();
			if (num4 == -1)
			{
				break;
			}
			num3++;
			if (num == -1)
			{
				num = num4;
			}
			if (num2 != -1)
			{
				_processor.SetNodeNext(num2, num4);
			}
			num2 = num4;
		}
		FBXNode fBXNode = new FBXNode(_processor, "FBXRoot", new FBXProperties(_processor, 0), num3);
		if (num != -1)
		{
			fBXNode.FirstNodeIndex = num;
		}
		_processor.AddNode(fBXNode);
		return fBXNode;
	}

	private int ReadNode()
	{
		long num;
		long num2;
		if (_is64Bits)
		{
			num = ReadInt64();
			num2 = ReadInt64();
			ReadInt64();
		}
		else
		{
			num = ReadInt32();
			num2 = ReadInt32();
			ReadInt32();
		}
		string text = ReadStringEx();
		FBXProperties properties = new FBXProperties(_processor, (int)num2);
		if (num2 > 0)
		{
			for (int i = 0; i < num2; i++)
			{
				char c = ReadChar();
				FBXProperty property = new FBXProperty
				{
					PropertyType = c
				};
				switch (c)
				{
				case 'R':
				case 'S':
					property.ArrayLength = ReadInt32();
					property.Encoded = false;
					property.CompressedLength = 0;
					property.Position = BaseStream.Position;
					BaseStream.Seek(property.ArrayLength, SeekOrigin.Current);
					break;
				case 'b':
				case 'c':
				case 'd':
				case 'f':
				case 'i':
				case 'l':
				case 'y':
					property.ArrayLength = ReadInt32();
					property.Encoded = ReadInt32() == 1;
					property.CompressedLength = ReadInt32();
					property.Position = BaseStream.Position;
					BaseStream.Seek(property.CompressedLength, SeekOrigin.Current);
					break;
				default:
				{
					int num3;
					switch (c)
					{
					case 'B':
					case 'C':
						num3 = 1;
						break;
					case 'Y':
						num3 = 2;
						break;
					case 'F':
					case 'I':
						num3 = 4;
						break;
					case 'D':
					case 'L':
						num3 = 8;
						break;
					default:
						throw new Exception($"Unknown data type: {c}");
					}
					property.ArrayLength = 1;
					property.Encoded = false;
					property.CompressedLength = 0;
					property.Position = BaseStream.Position;
					BaseStream.Seek(num3, SeekOrigin.Current);
					break;
				}
				}
				property.OriginalPosition = property.Position;
				_processor.AddProperty(property);
			}
		}
		int num4 = -1;
		int num5 = -1;
		int num6 = 0;
		while (BaseStream.Position < num)
		{
			int num7 = ReadNode();
			if (num7 == -1)
			{
				break;
			}
			num6++;
			if (num4 == -1)
			{
				num4 = num7;
			}
			if (num5 != -1)
			{
				_processor.SetNodeNext(num5, num7);
			}
			num5 = num7;
		}
		if (!string.IsNullOrEmpty(text))
		{
			FBXNode node = new FBXNode(_processor, text, properties, num6);
			if (num4 != -1)
			{
				node.FirstNodeIndex = num4;
			}
			return _processor.AddNode(node);
		}
		return -1;
	}
}
