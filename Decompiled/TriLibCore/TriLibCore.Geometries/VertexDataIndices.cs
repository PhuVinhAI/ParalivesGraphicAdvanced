using System.Collections.Generic;

namespace TriLibCore.Geometries;

public struct VertexDataIndices : IEqualityComparer<VertexDataIndices>
{
	public readonly int VertexIndex;

	public readonly int NormalIndex;

	public readonly int TangentIndex;

	public readonly int UvIndex;

	public readonly int UvIndex2;

	public readonly int UvIndex3;

	public readonly int UvIndex4;

	public readonly int ColorIndex;

	private readonly int _hashCode;

	public VertexDataIndices(int vertexIndex, int normalIndex, int tangentIndex, int uvIndex, int uvIndex2, int uvIndex3, int uvIndex4, int colorIndex)
	{
		VertexIndex = vertexIndex;
		NormalIndex = normalIndex;
		TangentIndex = tangentIndex;
		UvIndex = uvIndex;
		UvIndex2 = uvIndex2;
		UvIndex3 = uvIndex3;
		UvIndex4 = uvIndex4;
		ColorIndex = colorIndex;
		_hashCode = VertexIndex;
		_hashCode = (_hashCode * 397) ^ NormalIndex;
		_hashCode = (_hashCode * 397) ^ TangentIndex;
		_hashCode = (_hashCode * 397) ^ UvIndex;
		_hashCode = (_hashCode * 397) ^ UvIndex2;
		_hashCode = (_hashCode * 397) ^ UvIndex3;
		_hashCode = (_hashCode * 397) ^ UvIndex4;
		_hashCode = (_hashCode * 397) ^ ColorIndex;
	}

	public bool Equals(VertexDataIndices other)
	{
		if (VertexIndex == other.VertexIndex && NormalIndex == other.NormalIndex && TangentIndex == other.TangentIndex && UvIndex == other.UvIndex && UvIndex2 == other.UvIndex2 && UvIndex3 == other.UvIndex3 && UvIndex4 == other.UvIndex4)
		{
			return ColorIndex == other.ColorIndex;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is VertexDataIndices other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _hashCode;
	}

	public bool Equals(VertexDataIndices x, VertexDataIndices y)
	{
		if (x.VertexIndex == y.VertexIndex && x.NormalIndex == y.NormalIndex && x.TangentIndex == y.TangentIndex && x.UvIndex == y.UvIndex && x.UvIndex2 == y.UvIndex2 && x.UvIndex3 == y.UvIndex3 && x.UvIndex4 == y.UvIndex4)
		{
			return x.ColorIndex == y.ColorIndex;
		}
		return false;
	}

	public int GetHashCode(VertexDataIndices obj)
	{
		return obj._hashCode;
	}
}
