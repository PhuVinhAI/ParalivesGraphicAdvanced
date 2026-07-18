using System;
using System.IO;
using TriLibCore.Extensions;
using TriLibCore.Pooling;

namespace TriLibCore.Fbx;

public struct FBXProperty : IDisposable
{
	public ArrayPool<byte> Decoded;

	public int ArrayLength;

	public bool Encoded;

	public int CompressedLength;

	public char PropertyType;

	public long Position;

	public long OriginalPosition;

	public BinaryReader DecodedBinaryReader;

	public Stream DecodedMemoryStream;

	public string StringValue;

	public bool CanDecode
	{
		get
		{
			if (Encoded)
			{
				return Decoded == null;
			}
			return false;
		}
	}

	public void Dispose()
	{
		DecodedMemoryStream?.Dispose();
		DecodedBinaryReader?.Dispose();
		Decoded.TryToDispose();
		Decoded = null;
	}

	public int GetDataSize(out int subDataSize)
	{
		subDataSize = GetSubDataSize();
		return subDataSize * ArrayLength;
	}

	private int GetSubDataSize()
	{
		switch (PropertyType)
		{
		case 'B':
		case 'C':
		case 'R':
		case 'S':
		case 'b':
		case 'c':
			return 1;
		case 'Y':
		case 'y':
			return 2;
		case 'I':
		case 'i':
			return 4;
		case 'F':
		case 'f':
			return 4;
		case 'D':
		case 'd':
			return 8;
		case 'L':
		case 'l':
			return 8;
		default:
			return -1;
		}
	}
}
