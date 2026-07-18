using TriLibCore.Geometries;
using TriLibCore.Interfaces;
using UnityEngine;

namespace TriLibCore.Fbx;

public class FBXGeometryGroup<T> : GeometryGroup<T>, IFBXGeometryGroup, IFBXGeometryGroupBase, IFBXObject, IObject, IGeometryGroup where T : struct, IVertexData
{
	public FBXDocument Document { get; set; }

	public long Id { get; set; }

	public FBXObjectType ObjectType { get; set; }

	public string Class { get; set; }

	public FBXNode Node { get; set; }

	public Color Color { get; set; }

	public Vector3 BBoxMin { get; set; }

	public Vector3 BBoxMax { get; set; }

	public bool PrimaryVisibility { get; set; }

	public bool CastShadows { get; set; }

	public bool ReceiveShadows { get; set; }

	public int BlendShapeGeometryBindingsCount { get; set; }

	public FBXModel Model { get; set; }

	public bool HasNormal { get; set; }

	public bool HasMaterial { get; set; }

	public bool HasColor { get; set; }

	public bool HasUv0 { get; set; }

	public bool HasUv1 { get; set; }

	public bool HasUv2 { get; set; }

	public bool HasUv3 { get; set; }

	public bool HasSkin { get; set; }

	public FBXGeometryProcessor VertexProcessor { get; set; }

	public FBXGeometryProcessor NormalProcessor { get; set; }

	public FBXGeometryProcessor TangentProcessor { get; set; }

	public FBXGeometryProcessor ColorProcessor { get; set; }

	public FBXGeometryProcessor UVProcessor0 { get; set; }

	public FBXGeometryProcessor UVProcessor1 { get; set; }

	public FBXGeometryProcessor UVProcessor2 { get; set; }

	public FBXGeometryProcessor UVProcessor3 { get; set; }

	public FBXGeometryProcessor MaterialProcessor { get; set; }

	public FBXGeometryGroup(FBXDocument document, string name, long objectId, string objectClass, bool cloned = false)
	{
		Document = document;
		base.Name = name;
		Id = objectId;
		Class = objectClass;
		ObjectType = FBXObjectType.Geometry;
		if (!cloned && objectId > -1)
		{
			LoadDefinition();
		}
	}

	public void LoadDefinition()
	{
		if (Document.GeometryGroupDefinition != null)
		{
			Color = Document.GeometryGroupDefinition.Color;
			BBoxMin = Document.GeometryGroupDefinition.BBoxMin;
			BBoxMax = Document.GeometryGroupDefinition.BBoxMax;
			PrimaryVisibility = Document.GeometryGroupDefinition.PrimaryVisibility;
			CastShadows = Document.GeometryGroupDefinition.CastShadows;
			ReceiveShadows = Document.GeometryGroupDefinition.ReceiveShadows;
		}
	}

	public void ReleaseTemporary()
	{
	}

	public void CopyFrom(AssetLoaderContext assetLoaderContext, IFBXGeometryGroup other)
	{
		Node = other.Node;
		Color = other.Color;
		BBoxMin = other.BBoxMin;
		BBoxMax = other.BBoxMax;
		PrimaryVisibility = other.PrimaryVisibility;
		CastShadows = other.CastShadows;
		ReceiveShadows = other.ReceiveShadows;
		BlendShapeGeometryBindingsCount = other.BlendShapeGeometryBindingsCount;
		Setup(assetLoaderContext, other.VerticesCount, other.VerticesCapacity, 32, 32);
		VertexProcessor = other.VertexProcessor;
		NormalProcessor = other.NormalProcessor;
		ColorProcessor = other.ColorProcessor;
		UVProcessor0 = other.UVProcessor0;
		UVProcessor1 = other.UVProcessor1;
		UVProcessor2 = other.UVProcessor2;
		UVProcessor3 = other.UVProcessor3;
		MaterialProcessor = other.MaterialProcessor;
	}
}
