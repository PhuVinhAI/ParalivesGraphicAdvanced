using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace TriLibCore.Geometries;

public struct PositionNormalColorUV1UV2UV3UV4VertexData : IVertexData, IEquatable<PositionNormalColorUV1UV2UV3UV4VertexData>
{
	private static readonly VertexAttributeDescriptor[] Layout = new VertexAttributeDescriptor[9]
	{
		new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3, 0),
		new VertexAttributeDescriptor(VertexAttribute.Normal),
		new VertexAttributeDescriptor(VertexAttribute.Tangent, VertexAttributeFormat.Float32, 4),
		new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.Float32, 4),
		new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2),
		new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 2),
		new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.Float32, 2),
		new VertexAttributeDescriptor(VertexAttribute.TexCoord3, VertexAttributeFormat.Float32, 2),
		new VertexAttributeDescriptor(VertexAttribute.TexCoord4, VertexAttributeFormat.UInt32, 1)
	};

	public Vector3 Position { get; set; }

	public Vector3 Normal { get; set; }

	public Vector4 Tangent { get; set; }

	public Color Color { get; set; }

	public Vector2 UV1 { get; set; }

	public Vector2 UV2 { get; set; }

	public Vector2 UV3 { get; set; }

	public Vector2 UV4 { get; set; }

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

	public PositionNormalColorUV1UV2UV3UV4VertexData(Vector3 position, Vector3 normal = default(Vector3), Vector4 tangent = default(Vector4), Color color = default(Color), Vector2 uv1 = default(Vector2), Vector2 uv2 = default(Vector2), Vector2 uv3 = default(Vector2), Vector2 uv4 = default(Vector2), int groupIndex = 0)
	{
		Position = position;
		Normal = normal;
		Tangent = tangent;
		Color = color;
		UV1 = uv1;
		UV2 = uv2;
		UV3 = uv3;
		UV4 = uv4;
		GroupIndex = groupIndex;
	}

	public override int GetHashCode()
	{
		return (((((((((((((((Position.GetHashCode() * 397) ^ Normal.GetHashCode()) * 397) ^ Tangent.GetHashCode()) * 397) ^ Color.GetHashCode()) * 397) ^ UV1.GetHashCode()) * 397) ^ UV2.GetHashCode()) * 397) ^ UV3.GetHashCode()) * 397) ^ UV4.GetHashCode()) * 397) ^ GroupIndex.GetHashCode();
	}

	public VertexAttributeDescriptor[] GetLayout()
	{
		return Layout;
	}

	public bool Equals(PositionNormalColorUV1UV2UV3UV4VertexData other)
	{
		if (Position.Equals(other.Position) && Normal.Equals(other.Normal) && Tangent.Equals(other.Tangent) && Color.Equals(other.Color) && UV1.Equals(other.UV1) && UV2.Equals(other.UV2) && UV3.Equals(other.UV3) && UV4.Equals(other.UV4))
		{
			return GroupIndex.Equals(other.GroupIndex);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is PositionNormalColorUV1UV2UV3UV4VertexData other)
		{
			return Equals(other);
		}
		return false;
	}
}
