using System.Collections.Generic;
using TriLibCore.Geometries;
using UnityEngine;

namespace TriLibCore.Gltf;

public class GltfGeometryGroup<T> : GeometryGroup<T> where T : struct, IVertexData
{
	public IList<Vector3> Vertices;

	public IList<Vector3> NormalsList;

	public IList<Vector2> UVsList;

	public IList<Color> ColorsList;

	public IList<int> IndicesList;
}
