using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PolygonMeshCreationService
{
	public static Mesh CreateFloorMesh(List<Vector2> points, List<List<Vector2>> holes)
	{
		Mesh mesh = new Mesh();
		if (holes.Count > 0)
		{
			try
			{
				mesh = MeshHoleUtils.GetMeshWithHoles(points, holes);
			}
			catch
			{
				mesh = CreateMeshWithNoHoles(points);
			}
		}
		else
		{
			mesh = CreateMeshWithNoHoles(points);
		}
		mesh.uv = BuildUVs(mesh.vertices);
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		return mesh;
	}

	public static Mesh CreateFlippedMesh(Mesh mesh)
	{
		Mesh mesh2 = new Mesh();
		mesh2.vertices = mesh.vertices;
		mesh2.triangles = mesh.triangles.Reverse().ToArray();
		mesh2.uv = BuildUVs(mesh.vertices);
		mesh2.RecalculateNormals();
		mesh2.RecalculateBounds();
		return mesh2;
	}

	private static Mesh CreateMeshWithNoHoles(List<Vector2> points)
	{
		Mesh mesh = new Mesh();
		float num = float.MaxValue;
		float num2 = float.MinValue;
		float num3 = float.MaxValue;
		float num4 = float.MinValue;
		Vector3[] array = new Vector3[points.Count];
		for (int i = 0; i < points.Count; i++)
		{
			Vector2 vector = points[i];
			array[i] = new Vector3(vector.x, 0f, vector.y);
			if (vector.x < num)
			{
				num = vector.x;
			}
			if (vector.x > num2)
			{
				num2 = vector.x;
			}
			if (vector.y < num3)
			{
				num3 = vector.y;
			}
			if (vector.y > num4)
			{
				num4 = vector.y;
			}
		}
		mesh.vertices = array;
		mesh.triangles = Triangulate(array);
		return mesh;
	}

	private static Vector2[] BuildUVs(Vector3[] vertices, bool isLocalUVs = false)
	{
		Vector2[] array = new Vector2[vertices.Length];
		if (isLocalUVs)
		{
			float num = float.PositiveInfinity;
			float num2 = float.PositiveInfinity;
			float num3 = float.NegativeInfinity;
			float num4 = float.NegativeInfinity;
			for (int i = 0; i < vertices.Length; i++)
			{
				Vector3 vector = vertices[i];
				if (vector.x < num)
				{
					num = vector.x;
				}
				if (vector.z < num2)
				{
					num2 = vector.z;
				}
				if (vector.x > num3)
				{
					num3 = vector.x;
				}
				if (vector.z > num4)
				{
					num4 = vector.z;
				}
			}
			float num5 = num3 - num;
			float num6 = num4 - num2;
			for (int j = 0; j < vertices.Length; j++)
			{
				array[j].x = (vertices[j].x - num) / num5;
				array[j].y = (vertices[j].z - num2) / num6;
			}
		}
		else
		{
			for (int k = 0; k < vertices.Length; k++)
			{
				array[k].x = vertices[k].x;
				array[k].y = vertices[k].z;
			}
		}
		return array;
	}

	private static int[] Triangulate(Vector3[] poly)
	{
		List<int> list = new List<int>();
		int num = poly.Length;
		if (num < 3)
		{
			return list.ToArray();
		}
		int[] array = new int[num];
		if (Area(poly) > 0f)
		{
			for (int i = 0; i < num; i++)
			{
				array[i] = i;
			}
		}
		else
		{
			for (int j = 0; j < num; j++)
			{
				array[j] = num - 1 - j;
			}
		}
		int num2 = num;
		int num3 = 2 * num2;
		int num4 = 0;
		int num5 = num2 - 1;
		while (num2 > 2)
		{
			if (num3-- <= 0)
			{
				return list.ToArray();
			}
			int num6 = num5;
			if (num2 <= num6)
			{
				num6 = 0;
			}
			num5 = num6 + 1;
			if (num2 <= num5)
			{
				num5 = 0;
			}
			int num7 = num5 + 1;
			if (num2 <= num7)
			{
				num7 = 0;
			}
			if (Snip(poly, num6, num5, num7, num2, array))
			{
				int item = array[num6];
				int item2 = array[num5];
				int item3 = array[num7];
				list.Add(item);
				list.Add(item2);
				list.Add(item3);
				num4++;
				int num8 = num5;
				for (int k = num5 + 1; k < num2; k++)
				{
					array[num8] = array[k];
					num8++;
				}
				num2--;
				num3 = 2 * num2;
			}
		}
		list.Reverse();
		return list.ToArray();
	}

	public static float Area(Vector3[] poly)
	{
		int num = poly.Length;
		float num2 = 0f;
		int num3 = num - 1;
		int num4 = 0;
		while (num4 < num)
		{
			Vector2 vector = new Vector2(poly[num3].x, poly[num3].z);
			Vector2 vector2 = new Vector2(poly[num4].x, poly[num4].z);
			num2 += vector.x * vector2.y - vector2.x * vector.y;
			num3 = num4++;
		}
		return num2 * 0.5f;
	}

	private static bool Snip(Vector3[] poly, int u, int v, int w, int n, int[] V)
	{
		Vector2 a = new Vector2(poly[V[u]].x, poly[V[u]].z);
		Vector2 b = new Vector2(poly[V[v]].x, poly[V[v]].z);
		Vector2 c = new Vector2(poly[V[w]].x, poly[V[w]].z);
		if (Mathf.Epsilon > (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x))
		{
			return false;
		}
		for (int i = 0; i < n; i++)
		{
			if (i != u && i != v && i != w && InsideTriangle(P: new Vector2(poly[V[i]].x, poly[V[i]].z), A: a, B: b, C: c))
			{
				return false;
			}
		}
		return true;
	}

	private static bool InsideTriangle(Vector2 A, Vector2 B, Vector2 C, Vector2 P)
	{
		float num = C.x - B.x;
		float num2 = C.y - B.y;
		float num3 = A.x - C.x;
		float num4 = A.y - C.y;
		float num5 = B.x - A.x;
		float num6 = B.y - A.y;
		float num7 = P.x - A.x;
		float num8 = P.y - A.y;
		float num9 = P.x - B.x;
		float num10 = P.y - B.y;
		float num11 = P.x - C.x;
		float num12 = P.y - C.y;
		float num13 = num * num10 - num2 * num9;
		float num14 = num5 * num8 - num6 * num7;
		float num15 = num3 * num12 - num4 * num11;
		if (num13 >= 0f && num15 >= 0f)
		{
			return num14 >= 0f;
		}
		return false;
	}
}
