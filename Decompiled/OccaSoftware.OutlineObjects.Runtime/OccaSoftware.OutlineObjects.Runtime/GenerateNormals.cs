using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace OccaSoftware.OutlineObjects.Runtime;

public class GenerateNormals
{
	private class UniqueVertexDataComparer : IEqualityComparer<VertexData>
	{
		public bool Equals(VertexData x, VertexData y)
		{
			return x.Index == y.Index;
		}

		public int GetHashCode(VertexData obj)
		{
			return obj.Index.GetHashCode();
		}
	}

	private class UniqueVertex
	{
		private const float Precision = 1E-05f;

		private const int Tolerance = 100000;

		private long x;

		private long y;

		private long z;

		public UniqueVertex(Vector3 position)
		{
			x = (long)Mathf.Round(position.x * 100000f);
			y = (long)Mathf.Round(position.y * 100000f);
			z = (long)Mathf.Round(position.z * 100000f);
		}

		public override bool Equals(object obj)
		{
			UniqueVertex uniqueVertex = (UniqueVertex)obj;
			if (x == uniqueVertex.x && y == uniqueVertex.y)
			{
				return z == uniqueVertex.z;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return Tuple.Create(x, y, z).GetHashCode();
		}
	}

	private class VertexData
	{
		public int Index;

		public Vector3 Normal;

		public VertexData(int vertexIndex, Vector3 normal)
		{
			Index = vertexIndex;
			Normal = normal;
		}
	}

	private List<Vector3> vertices = new List<Vector3>();

	private List<Vector3> normals = new List<Vector3>();

	private List<int> vertexIndices = new List<int>();

	private Dictionary<UniqueVertex, List<VertexData>> meshData = new Dictionary<UniqueVertex, List<VertexData>>();

	public void GenerateSmoothNormals(Mesh mesh)
	{
		mesh.GetVertices(vertices);
		vertexIndices = mesh.GetTriangles(0).ToList();
		meshData.Clear();
		normals.Clear();
		int[] array = new int[3];
		Vector3[] array2 = new Vector3[3];
		for (int i = 0; i < vertexIndices.Count; i += 3)
		{
			Array.Clear(array, 0, 3);
			Array.Clear(array2, 0, 3);
			for (int j = 0; j < 3; j++)
			{
				array[j] = vertexIndices[i + j];
				array2[j] = vertices[array[j]];
			}
			Vector3 lhs = array2[1] - array2[0];
			Vector3 rhs = array2[2] - array2[0];
			Vector3 normal = Vector3.Cross(lhs, rhs);
			if (normal.magnitude > 0f)
			{
				normal /= normal.magnitude;
			}
			for (int k = 0; k < 3; k++)
			{
				UniqueVertex key = new UniqueVertex(array2[k]);
				if (!meshData.TryGetValue(key, out var value))
				{
					value = new List<VertexData>();
					meshData.Add(key, value);
				}
				value.Add(new VertexData(array[k], normal));
			}
		}
		for (int l = 0; l < mesh.vertexCount; l++)
		{
			Vector3 zero = Vector3.zero;
			foreach (VertexData item in meshData[new UniqueVertex(vertices[l])].Distinct(new UniqueVertexDataComparer()).ToList())
			{
				zero += item.Normal.normalized;
			}
			zero.Normalize();
			normals.Add(zero);
		}
		mesh.SetUVs(3, normals);
	}
}
