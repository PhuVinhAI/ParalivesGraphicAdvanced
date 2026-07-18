using TriLibCore.Geometries;
using TriLibCore.Interfaces;
using UnityEngine;

namespace TriLibCore.Fbx;

public class FBXGeometry : Geometry, IFBXObject, IObject, IFBXGeometry, IGeometry
{
	public string Name { get; set; }

	public bool Used { get; set; }

	public FBXDocument Document { get; set; }

	public long Id { get; set; }

	public FBXObjectType ObjectType { get; set; }

	public string Class { get; set; }

	public int IndicesCount { get; set; }

	public void LoadDefinition()
	{
	}

	public void ReleaseTemporary()
	{
	}

	public void AddVertex(AssetLoaderContext assetLoaderContext, int originalVertexIndex, Vector3 position, Vector3 normal, Vector4 tangent, Color color, Vector2 uv0, Vector2 uv1, Vector2 uv2, Vector2 uv3)
	{
		IFBXGeometryGroup iFBXGeometryGroup = (IFBXGeometryGroup)base.GeometryGroup;
		if (iFBXGeometryGroup.HasSkin)
		{
			AddVertex(assetLoaderContext, originalVertexIndex, new FullVertexData(position, normal, tangent, color, uv0, uv1, uv2, uv3));
		}
		else if (iFBXGeometryGroup.HasUv3)
		{
			AddVertex(assetLoaderContext, originalVertexIndex, new PositionNormalColorUV1UV2UV3UV4VertexData(position, normal, tangent, color, uv0, uv1, uv2, uv3));
		}
		else if (iFBXGeometryGroup.HasUv2)
		{
			AddVertex(assetLoaderContext, originalVertexIndex, new PositionNormalColorUV1UV2UV3VertexData(position, normal, tangent, color, uv0, uv1, uv2));
		}
		else if (iFBXGeometryGroup.HasUv1)
		{
			AddVertex(assetLoaderContext, originalVertexIndex, new PositionNormalColorUV1UV2VertexData(position, normal, tangent, color, uv0, uv1));
		}
		else if (iFBXGeometryGroup.HasUv0)
		{
			AddVertex(assetLoaderContext, originalVertexIndex, new PositionNormalColorUV1VertexData(position, normal, tangent, color, uv0));
		}
		else if (iFBXGeometryGroup.HasColor)
		{
			AddVertex(assetLoaderContext, originalVertexIndex, new PositionNormalColorVertexData(position, normal, tangent, color));
		}
		else
		{
			AddVertex(assetLoaderContext, originalVertexIndex, new PositionNormalVertexData(position, normal, tangent));
		}
	}
}
