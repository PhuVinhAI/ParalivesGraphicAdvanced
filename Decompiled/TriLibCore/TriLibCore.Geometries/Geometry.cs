using System;
using System.Collections.Generic;
using TriLibCore.Interfaces;
using UnityEngine;
using UnityEngine.Rendering;

namespace TriLibCore.Geometries;

public class Geometry : IGeometry
{
	public IList<int> OriginalVertexIndices { get; set; }

	public IList<int> VertexDataIndices { get; set; }

	public IGeometryGroup GeometryGroup { get; set; }

	public int MaterialIndex { get; set; }

	public bool IsQuad { get; set; }

	public int Index { get; set; }

	public int OriginalIndex { get; set; }

	[Obsolete("Not used anymore")]
	public List<int> VertexDataIndicesArray => (List<int>)VertexDataIndices;

	public void AddVertex<TVertexData>(AssetLoaderContext assetLoaderContext, int vertexIndex, TVertexData vertexData) where TVertexData : struct
	{
		OriginalVertexIndices.Add(vertexIndex);
		int item = ((IGeometryGroup<TVertexData>)GeometryGroup).AddVertex(assetLoaderContext, vertexIndex, vertexData);
		VertexDataIndices.Add(item);
	}

	public SubMeshDescriptor GetDescriptor(int indexStart)
	{
		return new SubMeshDescriptor(indexStart, VertexDataIndices.Count, IsQuad ? MeshTopology.Quads : MeshTopology.Triangles);
	}
}
