using System.Collections.Generic;
using TriLibCore.Geometries;
using TriLibCore.Interfaces;
using UnityEngine;

namespace TriLibCore.Utils;

internal static class TangentSolver
{
	public static Vector3[] CalculateTangents<TVertexData>(Vector3[] vertices, Vector3[] normals, Dictionary<int, IGeometry> geometriesData, IList<TVertexData> verticesData, AssetLoaderContext assetLoaderContext) where TVertexData : struct, IVertexData
	{
		int num = vertices.Length;
		Vector3[] array = new Vector3[num];
		Vector3[] array2 = new Vector3[num];
		Vector3[] array3 = new Vector3[num];
		foreach (KeyValuePair<int, IGeometry> geometriesDatum in geometriesData)
		{
			IGeometry value = geometriesDatum.Value;
			IList<int> vertexDataIndices = value.VertexDataIndices;
			for (int i = 0; i < vertexDataIndices.Count; i += (value.IsQuad ? 4 : 3))
			{
				int num2 = vertexDataIndices[i];
				int num3 = vertexDataIndices[i + 1];
				int num4 = vertexDataIndices[i + 2];
				Vector3 vector = vertices[num2];
				Vector3 vector2 = vertices[num3];
				Vector3 vector3 = vertices[num4];
				Vector2 uV = verticesData[num2].UV1;
				Vector2 uV2 = verticesData[num3].UV1;
				Vector2 uV3 = verticesData[num4].UV1;
				float num5 = vector2.x - vector.x;
				float num6 = vector3.x - vector.x;
				float num7 = vector2.y - vector.y;
				float num8 = vector3.y - vector.y;
				float num9 = vector2.z - vector.z;
				float num10 = vector3.z - vector.z;
				float num11 = uV2.x - uV.x;
				float num12 = uV3.x - uV.x;
				float num13 = uV2.y - uV.y;
				float num14 = uV3.y - uV.y;
				float num15 = 1f / (num11 * num14 - num12 * num13);
				Vector3 vector4 = new Vector3((num14 * num5 - num13 * num6) * num15, (num14 * num7 - num13 * num8) * num15, (num14 * num9 - num13 * num10) * num15);
				Vector3 vector5 = new Vector3((num11 * num6 - num12 * num5) * num15, (num11 * num8 - num12 * num7) * num15, (num11 * num10 - num12 * num9) * num15);
				array2[num2] += vector4;
				array2[num3] += vector4;
				array2[num4] += vector4;
				array3[num2] += vector5;
				array3[num3] += vector5;
				array3[num4] += vector5;
			}
		}
		for (int j = 0; j < num; j++)
		{
			Vector3 normal = normals[j];
			Vector3 tangent = array2[j];
			Vector3.OrthoNormalize(ref normal, ref tangent);
			Vector3 vector6 = array[j];
			vector6.x = tangent.x;
			vector6.y = tangent.y;
			vector6.z = tangent.z;
			array[j] = vector6;
			assetLoaderContext.CancellationToken.ThrowIfCancellationRequested();
		}
		return array;
	}
}
