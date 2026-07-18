using TriLibCore.Interfaces;
using UnityEngine;

namespace TriLibCore.Fbx;

public interface IFBXGeometryGroup : IFBXGeometryGroupBase, IFBXObject, IObject, IGeometryGroup
{
	Color Color { get; set; }

	Vector3 BBoxMin { get; set; }

	Vector3 BBoxMax { get; set; }

	bool PrimaryVisibility { get; set; }

	bool CastShadows { get; set; }

	bool ReceiveShadows { get; set; }

	int BlendShapeGeometryBindingsCount { get; set; }

	FBXModel Model { get; set; }

	bool HasNormal { get; set; }

	bool HasMaterial { get; set; }

	bool HasColor { get; set; }

	bool HasUv0 { get; set; }

	bool HasUv1 { get; set; }

	bool HasUv2 { get; set; }

	bool HasUv3 { get; set; }

	bool HasSkin { get; set; }

	FBXGeometryProcessor VertexProcessor { get; set; }

	FBXGeometryProcessor NormalProcessor { get; set; }

	FBXGeometryProcessor TangentProcessor { get; set; }

	FBXGeometryProcessor ColorProcessor { get; set; }

	FBXGeometryProcessor UVProcessor0 { get; set; }

	FBXGeometryProcessor UVProcessor1 { get; set; }

	FBXGeometryProcessor UVProcessor2 { get; set; }

	FBXGeometryProcessor UVProcessor3 { get; set; }

	FBXGeometryProcessor MaterialProcessor { get; set; }

	void CopyFrom(AssetLoaderContext assetLoaderContext, IFBXGeometryGroup other);
}
