using System.Collections.Generic;
using UnityEngine;

namespace TriLibCore.Interfaces;

public interface IBlendShapeKey : IObject
{
	Dictionary<int, int> IndexMap { get; set; }

	IList<Vector3> Vertices { get; set; }

	IList<Vector3> Normals { get; set; }

	IList<Vector3> Tangents { get; set; }

	IList<int> Indices { get; set; }

	float FrameWeight { get; set; }

	bool FullGeometryShape { get; set; }
}
