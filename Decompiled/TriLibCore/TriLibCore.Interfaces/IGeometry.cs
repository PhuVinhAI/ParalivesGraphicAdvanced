using System;
using System.Collections.Generic;
using UnityEngine.Rendering;

namespace TriLibCore.Interfaces;

public interface IGeometry
{
	int Index { get; set; }

	int OriginalIndex { get; set; }

	int MaterialIndex { get; set; }

	bool IsQuad { get; set; }

	IList<int> OriginalVertexIndices { get; set; }

	IList<int> VertexDataIndices { get; set; }

	[Obsolete("Not used anymore")]
	List<int> VertexDataIndicesArray { get; }

	IGeometryGroup GeometryGroup { get; set; }

	SubMeshDescriptor GetDescriptor(int indexStart);
}
