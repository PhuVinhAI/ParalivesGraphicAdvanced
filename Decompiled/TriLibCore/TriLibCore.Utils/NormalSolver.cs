using System;
using System.Collections.Generic;
using TriLibCore.Geometries;
using TriLibCore.Interfaces;
using UnityEngine;

namespace TriLibCore.Utils;

internal static class NormalSolver
{
	private struct VertexKey(Vector3 position)
	{
		private readonly long _x = (long)Mathf.Round(position.x * 100000f);

		private readonly long _y = (long)Mathf.Round(position.y * 100000f);

		private readonly long _z = (long)Mathf.Round(position.z * 100000f);

		private const int Tolerance = 100000;

		public override bool Equals(object obj)
		{
			VertexKey vertexKey = (VertexKey)obj;
			if (_x == vertexKey._x && _y == vertexKey._y)
			{
				return _z == vertexKey._z;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return ((_x * 7) ^ (_y * 13) ^ (_z * 27)).GetHashCode();
		}
	}

	private struct VertexEntry(int meshIndex, int elementIndex, int vertexIndex)
	{
		public int MeshIndex = meshIndex;

		public int ElementIndex = elementIndex;

		public int VertexIndex = vertexIndex;
	}

	public static Vector3[] CalculateNormals(IList<Vector3> verticesData, Dictionary<int, IGeometry> geometriesData, AssetLoaderContext assetLoaderContext)
	{
		Vector3[] array = new Vector3[verticesData.Count];
		Dictionary<VertexKey, List<VertexEntry>> dictionary = new Dictionary<VertexKey, List<VertexEntry>>(verticesData.Count);
		float num = Mathf.Cos(assetLoaderContext.Options.SmoothingAngle * ((float)Math.PI / 180f));
		Vector3[][] array2 = new Vector3[geometriesData.Count][];
		foreach (IGeometry value2 in geometriesData.Values)
		{
			int index = value2.Index;
			IList<int> vertexDataIndices = value2.VertexDataIndices;
			array2[index] = new Vector3[value2.IsQuad ? (vertexDataIndices.Count / 4) : (vertexDataIndices.Count / 3)];
			for (int i = 0; i < vertexDataIndices.Count; i += (value2.IsQuad ? 4 : 3))
			{
				int num2 = vertexDataIndices[i];
				int num3 = vertexDataIndices[i + 1];
				int num4 = vertexDataIndices[i + 2];
				Vector3 normalized = (verticesData[num3] - verticesData[num2]).normalized;
				Vector3 normalized2 = (verticesData[num4] - verticesData[num2]).normalized;
				int num5 = i / (value2.IsQuad ? 4 : 3);
				array2[index][num5] = Vector3.Cross(normalized, normalized2).normalized;
				AddToDictionary(num2, index, num5);
				AddToDictionary(num3, index, num5);
				AddToDictionary(num4, index, num5);
				if (value2.IsQuad)
				{
					AddToDictionary(vertexDataIndices[i + 3], index, num5);
				}
			}
		}
		foreach (List<VertexEntry> value3 in dictionary.Values)
		{
			for (int j = 0; j < value3.Count; j++)
			{
				VertexEntry vertexEntry = value3[j];
				Vector3 vector = default(Vector3);
				for (int k = 0; k < value3.Count; k++)
				{
					assetLoaderContext.CancellationToken.ThrowIfCancellationRequested();
					VertexEntry vertexEntry2 = value3[k];
					if (vertexEntry.VertexIndex == vertexEntry2.VertexIndex)
					{
						vector += array2[vertexEntry2.MeshIndex][vertexEntry2.ElementIndex];
					}
					else if (Vector3.Dot(array2[vertexEntry.MeshIndex][vertexEntry.ElementIndex], array2[vertexEntry2.MeshIndex][vertexEntry2.ElementIndex]) >= num)
					{
						vector += array2[vertexEntry2.MeshIndex][vertexEntry2.ElementIndex];
					}
				}
				array[vertexEntry.VertexIndex] = vector.normalized;
			}
		}
		return array;
		void AddToDictionary(int vertexIndex, int geometryIndex, int elementIndex)
		{
			VertexKey key = new VertexKey(verticesData[vertexIndex]);
			if (!dictionary.TryGetValue(key, out var value))
			{
				value = new List<VertexEntry>(4);
				dictionary.Add(key, value);
			}
			VertexEntry item = new VertexEntry(geometryIndex, elementIndex, vertexIndex);
			value.Add(item);
		}
	}

	public static void CalculateNormals<T>(IList<T> verticesData, Dictionary<int, IGeometry> geometriesData, AssetLoaderContext assetLoaderContext) where T : IVertexData
	{
		Dictionary<VertexKey, List<VertexEntry>> dictionary = new Dictionary<VertexKey, List<VertexEntry>>(verticesData.Count);
		float num = Mathf.Cos(assetLoaderContext.Options.SmoothingAngle * ((float)Math.PI / 180f));
		Vector3[][] array = new Vector3[geometriesData.Count][];
		foreach (IGeometry value3 in geometriesData.Values)
		{
			int index = value3.Index;
			IList<int> vertexDataIndices = value3.VertexDataIndices;
			array[index] = new Vector3[value3.IsQuad ? (vertexDataIndices.Count / 4) : (vertexDataIndices.Count / 3)];
			for (int i = 0; i < vertexDataIndices.Count; i += (value3.IsQuad ? 4 : 3))
			{
				int num2 = vertexDataIndices[i];
				int num3 = vertexDataIndices[i + 1];
				int num4 = vertexDataIndices[i + 2];
				Vector3 normalized = (verticesData[num3].Position - verticesData[num2].Position).normalized;
				Vector3 normalized2 = (verticesData[num4].Position - verticesData[num2].Position).normalized;
				int num5 = i / (value3.IsQuad ? 4 : 3);
				array[index][num5] = Vector3.Cross(normalized, normalized2).normalized;
				AddToDictionary(num2, index, num5);
				AddToDictionary(num3, index, num5);
				AddToDictionary(num4, index, num5);
				if (value3.IsQuad)
				{
					AddToDictionary(vertexDataIndices[i + 3], index, num5);
				}
			}
		}
		foreach (List<VertexEntry> value4 in dictionary.Values)
		{
			for (int j = 0; j < value4.Count; j++)
			{
				VertexEntry vertexEntry = value4[j];
				Vector3 vector = default(Vector3);
				for (int k = 0; k < value4.Count; k++)
				{
					assetLoaderContext.CancellationToken.ThrowIfCancellationRequested();
					VertexEntry vertexEntry2 = value4[k];
					if (vertexEntry.VertexIndex == vertexEntry2.VertexIndex)
					{
						vector += array[vertexEntry2.MeshIndex][vertexEntry2.ElementIndex];
					}
					else if (Vector3.Dot(array[vertexEntry.MeshIndex][vertexEntry.ElementIndex], array[vertexEntry2.MeshIndex][vertexEntry2.ElementIndex]) >= num)
					{
						vector += array[vertexEntry2.MeshIndex][vertexEntry2.ElementIndex];
					}
				}
				T value = verticesData[vertexEntry.VertexIndex];
				value.Normal = vector.normalized;
				verticesData[vertexEntry.VertexIndex] = value;
			}
		}
		void AddToDictionary(int vertexIndex, int geometryIndex, int elementIndex)
		{
			VertexKey key = new VertexKey(verticesData[vertexIndex].Position);
			if (!dictionary.TryGetValue(key, out var value2))
			{
				value2 = new List<VertexEntry>(4);
				dictionary.Add(key, value2);
			}
			VertexEntry item = new VertexEntry(geometryIndex, elementIndex, vertexIndex);
			value2.Add(item);
		}
	}
}
