using System.Collections.Generic;
using UnityEngine;

namespace TriLibCore.Interfaces;

public interface IGeometryGroup : IObject
{
	int VerticesCount { get; set; }

	int VerticesCapacity { get; set; }

	Dictionary<int, IGeometry> GeometriesData { get; }

	IList<IBlendShapeKey> BlendShapeKeys { get; set; }

	Vector3 Pivot { get; set; }

	IList<BoneWeight1>[] RawBoneWeights { get; set; }

	IList<BoneWeight> ProcessedBoneWeights { get; set; }

	int GeometriesCapacity { get; set; }

	int BonesCapacity { get; set; }

	IEnumerable<Vector3> VerticesStream { get; }

	IEnumerable<Vector3> NormalsStream { get; }

	int VerticesDataCount { get; }

	Mesh GenerateMesh(AssetLoaderContext assetLoaderContext, Matrix4x4[] bindPoses = null);

	void Setup(AssetLoaderContext assetLoaderContext, int verticesCount, int verticesCapacity, int geometriesCapacity, int bonesCapacity);

	TGeometry GetGeometry<TGeometry>(AssetLoaderContext assetLoaderContext, int materialIndex, bool isQuad) where TGeometry : class, IGeometry, new();

	void AddBoneWeight(int vertexIndex, BoneWeight1 boneWeight1);

	void LimitBoneWeights(AssetLoaderContext assetLoaderContext);

	void ProcessBlendShapeKey(AssetLoaderContext assetLoaderContext, IBlendShapeKey blendShapeKey);

	void TransferToBlendShape(IGeometryGroup @base, IBlendShapeKey blendShapeKey, IList<int> originalVertexIndices);
}
public interface IGeometryGroup<TVertexData> : IGeometryGroup, IObject where TVertexData : struct
{
	IList<TVertexData> VerticesData { get; }

	int AddVertex(AssetLoaderContext assetLoaderContext, int vertexIndex, TVertexData vertexData);
}
