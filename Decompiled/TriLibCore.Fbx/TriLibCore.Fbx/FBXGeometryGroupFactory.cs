using TriLibCore.Geometries;

namespace TriLibCore.Fbx;

public static class FBXGeometryGroupFactory
{
	public static IFBXGeometryGroup Get(bool hasNormal, bool hasMaterial, bool hasColor, bool hasUv0, bool hasUv1, bool hasUv2, bool hasUv3, bool hasSkin, FBXDocument document, string name, long objectId, string objectClass, bool cloned = false)
	{
		IFBXGeometryGroup iFBXGeometryGroup = (hasSkin ? new FBXGeometryGroup<FullVertexData>(document, name, objectId, objectClass, cloned) : (hasUv3 ? new FBXGeometryGroup<PositionNormalColorUV1UV2UV3UV4VertexData>(document, name, objectId, objectClass, cloned) : (hasUv2 ? new FBXGeometryGroup<PositionNormalColorUV1UV2UV3VertexData>(document, name, objectId, objectClass, cloned) : (hasUv1 ? new FBXGeometryGroup<PositionNormalColorUV1UV2VertexData>(document, name, objectId, objectClass, cloned) : (hasUv0 ? new FBXGeometryGroup<PositionNormalColorUV1VertexData>(document, name, objectId, objectClass, cloned) : ((!hasColor) ? ((IFBXGeometryGroup)new FBXGeometryGroup<PositionNormalVertexData>(document, name, objectId, objectClass, cloned)) : ((IFBXGeometryGroup)new FBXGeometryGroup<PositionNormalColorVertexData>(document, name, objectId, objectClass, cloned))))))));
		iFBXGeometryGroup.HasMaterial = hasMaterial;
		iFBXGeometryGroup.HasNormal = hasNormal;
		iFBXGeometryGroup.HasColor = hasColor;
		iFBXGeometryGroup.HasUv0 = hasUv0;
		iFBXGeometryGroup.HasUv1 = hasUv1;
		iFBXGeometryGroup.HasUv2 = hasUv2;
		iFBXGeometryGroup.HasUv3 = hasUv3;
		iFBXGeometryGroup.HasSkin = hasSkin;
		return iFBXGeometryGroup;
	}
}
