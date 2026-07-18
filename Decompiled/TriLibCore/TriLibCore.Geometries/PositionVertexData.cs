using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace TriLibCore.Geometries;

public struct PositionVertexData : IVertexData, IEquatable<PositionVertexData>
{
	private static readonly VertexAttributeDescriptor[] Layout = new VertexAttributeDescriptor[2]
	{
		new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3, 0),
		new VertexAttributeDescriptor(VertexAttribute.TexCoord4, VertexAttributeFormat.UInt32, 1)
	};

	public Vector3 Position { get; set; }

	public Vector3 Normal
	{
		get
		{
			return default(Vector3);
		}
		set
		{
		}
	}

	public Vector4 Tangent
	{
		get
		{
			return default(Vector4);
		}
		set
		{
		}
	}

	public Color Color
	{
		get
		{
			return default(Color);
		}
		set
		{
		}
	}

	public Vector2 UV1
	{
		get
		{
			return default(Vector2);
		}
		set
		{
		}
	}

	public Vector2 UV2
	{
		get
		{
			return default(Vector2);
		}
		set
		{
		}
	}

	public Vector2 UV3
	{
		get
		{
			return default(Vector2);
		}
		set
		{
		}
	}

	public Vector2 UV4
	{
		get
		{
			return default(Vector2);
		}
		set
		{
		}
	}

	public BoneWeight BoneWeight
	{
		get
		{
			return default(BoneWeight);
		}
		set
		{
		}
	}

	public int GroupIndex { get; set; }

	public bool UsesBoneWeight => false;

	public PositionVertexData(Vector3 position, int groupIndex = 0)
	{
		Position = position;
		GroupIndex = groupIndex;
	}

	public override int GetHashCode()
	{
		return (Position.GetHashCode() * 397) ^ GroupIndex.GetHashCode();
	}

	public VertexAttributeDescriptor[] GetLayout()
	{
		return Layout;
	}

	public bool Equals(PositionVertexData other)
	{
		if (Position.Equals(other.Position))
		{
			return GroupIndex.Equals(other.GroupIndex);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is PositionVertexData other)
		{
			return Equals(other);
		}
		return false;
	}
}
