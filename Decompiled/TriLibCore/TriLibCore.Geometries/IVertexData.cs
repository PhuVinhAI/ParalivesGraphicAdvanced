using UnityEngine;
using UnityEngine.Rendering;

namespace TriLibCore.Geometries;

public interface IVertexData
{
	Vector3 Position { get; set; }

	Vector3 Normal { get; set; }

	Vector4 Tangent { get; set; }

	Color Color { get; set; }

	Vector2 UV1 { get; set; }

	Vector2 UV2 { get; set; }

	Vector2 UV3 { get; set; }

	Vector2 UV4 { get; set; }

	int GroupIndex { get; set; }

	BoneWeight BoneWeight { get; set; }

	bool UsesBoneWeight { get; }

	VertexAttributeDescriptor[] GetLayout();
}
