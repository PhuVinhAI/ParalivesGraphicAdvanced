using System.Collections.Generic;
using TriLibCore.Interfaces;
using UnityEngine;

namespace TriLibCore.Gltf;

public class GltfBlendShapeKey : IBlendShapeKey, IObject
{
	public Dictionary<int, int> IndexMap { get; set; }

	public IList<Vector3> Vertices { get; set; }

	public IList<Vector3> Normals { get; set; }

	public IList<Vector3> Tangents { get; set; }

	public IList<int> Indices { get; set; }

	public float FrameWeight { get; set; }

	public bool FullGeometryShape { get; set; }

	public string Name { get; set; }

	public bool Used { get; set; }
}
