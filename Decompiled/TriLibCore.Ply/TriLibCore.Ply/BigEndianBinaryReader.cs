using System;
using System.IO;

namespace TriLibCore.Ply;

internal class BigEndianBinaryReader : BinaryReader
{
	public BigEndianBinaryReader(Stream stream)
		: base(stream)
	{
	}

	public override int ReadInt32()
	{
		byte[] array = base.ReadBytes(4);
		Array.Reverse((Array)array);
		return BitConverter.ToInt32(array, 0);
	}

	public new short ReadInt16()
	{
		byte[] array = base.ReadBytes(2);
		Array.Reverse((Array)array);
		return BitConverter.ToInt16(array, 0);
	}

	public new long ReadInt64()
	{
		byte[] array = base.ReadBytes(8);
		Array.Reverse((Array)array);
		return BitConverter.ToInt64(array, 0);
	}

	public new uint ReadUInt32()
	{
		byte[] array = base.ReadBytes(4);
		Array.Reverse((Array)array);
		return BitConverter.ToUInt32(array, 0);
	}

	public new float ReadSingle()
	{
		byte[] array = base.ReadBytes(4);
		Array.Reverse((Array)array);
		return BitConverter.ToSingle(array, 0);
	}

	public new double ReadDouble()
	{
		byte[] array = base.ReadBytes(4);
		Array.Reverse((Array)array);
		return BitConverter.ToDouble(array, 0);
	}
}
