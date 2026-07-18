using TriLibCore.Interfaces;
using UnityEngine;

namespace TriLibCore.Fbx;

public interface IFBXGeometry : IGeometry
{
	int IndicesCount { get; set; }

	void AddVertex(AssetLoaderContext assetLoaderContext, int originalVertexIndex, Vector3 position, Vector3 normal, Vector4 tangent, Color color, Vector2 uv0, Vector2 uv1, Vector2 uv2, Vector2 uv3);
}
