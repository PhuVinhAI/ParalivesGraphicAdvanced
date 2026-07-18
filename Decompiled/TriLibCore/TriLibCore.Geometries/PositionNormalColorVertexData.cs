using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace TriLibCore.Geometries;

public struct PositionNormalColorVertexData : IVertexData, IEquatable<PositionNormalColorVertexData>
{
	private static readonly VertexAttributeDescriptor[] Layout = new VertexAttributeDescriptor[5]
	{
		new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3, 0),
		new VertexAttributeDescriptor(VertexAttribute.Normal),
		new VertexAttributeDescriptor(VertexAttribute.Tangent, VertexAttributeFormat.Float32, 4),
		new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.Float32, 4),
		new VertexAttributeDescriptor(VertexAttribute.TexCoord4, VertexAttributeFormat.UInt32, 1)
	};

	public Vector3 Position { get; set; }

	public Vector3 Normal { get; set; }

	public Vector4 Tangent { get; set; }

	public Color Color { get; set; }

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

	public int GroupIndex { get; set; }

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

	public bool UsesBoneWeight => false;

	public PositionNormalColorVertexData(Vector3 position, Vector3 normal = default(Vector3), Vector4 tangent = default(Vector4), Color color = default(Color), int groupIndex = 0)
	{
		Position = position;
		Normal = normal;
		Tangent = tangent;
		Color = color;
		GroupIndex = groupIndex;
	}

	public override int GetHashCode()
	{
		return (((((((Position.GetHashCode() * 397) ^ Normal.GetHashCode()) * 397) ^ Tangent.GetHashCode()) * 397) ^ Color.GetHashCode()) * 397) ^ GroupIndex.GetHashCode();
	}

	public VertexAttributeDescriptor[] GetLayout()
	{
		return Layout;
	}

	public bool Equals(PositionNormalColorVertexData other)
	{
		if (Position.Equals(other.Position) && Normal.Equals(other.Normal) && Tangent.Equals(other.Tangent) && Color.Equals(other.Color))
		{
			return GroupIndex.Equals(other.GroupIndex);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is PositionNormalColorVertexData other)
		{
			return Equals(other);
		}
		return false;
	}
}
