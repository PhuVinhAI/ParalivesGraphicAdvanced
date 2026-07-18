using UnityEngine;

public class SegmentMeshCreationService
{
	public static Mesh GenerateMesh(Vector3[] positions, float width, float height = 0f, Vector3 startDirection = default(Vector3), Vector3 endDirection = default(Vector3))
	{
		ExtrudeShape extrudeShape = GetExtrudeShape(width, height);
		Mesh mesh = new Mesh();
		if (positions.Length <= 1 || (positions.Length == 2 && positions[0].x == positions[1].x && positions[0].y == positions[1].y && positions[0].z == positions[1].z) || Vector3.Distance(positions[0], positions[^1]) <= 0.01f)
		{
			return mesh;
		}
		bool flag = height > 0f;
		int num = extrudeShape.verts.Length;
		int num2 = positions.Length - 1;
		int num3 = positions.Length;
		int num4 = num * num3 + (flag ? 8 : 0);
		int[] array = new int[(extrudeShape.lines.Length * num2 + (flag ? 4 : 0)) * 3];
		Vector3[] array2 = new Vector3[num4];
		Vector3[] array3 = new Vector3[num4];
		Vector2[] array4 = new Vector2[num4];
		OrientedPoint[] array5 = new OrientedPoint[positions.Length];
		for (int i = 0; i < positions.Length; i++)
		{
			Vector3 zero = Vector3.zero;
			zero = ((i != 0) ? ((!(endDirection != default(Vector3)) || i != positions.Length - 1) ? (positions[i] - positions[i - 1]) : endDirection) : ((!(startDirection == default(Vector3))) ? startDirection : (positions[i + 1] - positions[i])));
			Quaternion rotation = ((zero == Vector3.zero) ? Quaternion.identity : Quaternion.LookRotation(zero, Vector3.up));
			array5[i] = new OrientedPoint(positions[i], rotation);
		}
		for (int j = 0; j < positions.Length; j++)
		{
			int num5 = j * num;
			for (int k = 0; k < num; k++)
			{
				int num6 = num5 + k;
				Vector2 vector = extrudeShape.verts[k];
				array2[num6] = array5[j].LocalToWorld(vector);
				array3[num6] = array5[j].LocalToWorldDirection(extrudeShape.normals[k]);
				array4[num6] = new Vector2((float)j / ((float)num3 - 1f), extrudeShape.us[k] * 2.5f);
			}
		}
		int num7 = 0;
		for (int l = 0; l < num2; l++)
		{
			int num8 = l * num;
			for (int m = 0; m < extrudeShape.lines.Length; m += 2)
			{
				int num9 = num8 + extrudeShape.lines[m] + num;
				int num10 = num8 + extrudeShape.lines[m];
				int num11 = num8 + extrudeShape.lines[m + 1];
				int num12 = num8 + extrudeShape.lines[m + 1] + num;
				array[num7] = num9;
				num7++;
				array[num7] = num10;
				num7++;
				array[num7] = num11;
				num7++;
				array[num7] = num11;
				num7++;
				array[num7] = num12;
				num7++;
				array[num7] = num9;
				num7++;
			}
		}
		if (flag)
		{
			float num13 = width * 0.5f;
			OrientedPoint orientedPoint = array5[0];
			array2[^8] = orientedPoint.LocalToWorld(new Vector3(0f - num13, 0f, 0f));
			array2[^7] = orientedPoint.LocalToWorld(new Vector3(0f - num13, height, 0f));
			array2[^6] = orientedPoint.LocalToWorld(new Vector3(num13, height, 0f));
			array2[^5] = orientedPoint.LocalToWorld(new Vector3(num13, 0f, 0f));
			array4[array2.Length - 8] = new Vector2(0f, 0f);
			array4[array2.Length - 7] = new Vector2(0f, 1f);
			array4[array2.Length - 6] = new Vector2(1f, 1f);
			array4[array2.Length - 5] = new Vector2(1f, 0f);
			Vector3 vector2 = orientedPoint.LocalToWorldDirection(Vector3.back);
			array3[array2.Length - 8] = vector2;
			array3[array2.Length - 7] = vector2;
			array3[array2.Length - 6] = vector2;
			array3[array2.Length - 5] = vector2;
			array[^12] = array2.Length - 8;
			array[^11] = array2.Length - 7;
			array[^10] = array2.Length - 6;
			array[^9] = array2.Length - 8;
			array[^8] = array2.Length - 6;
			array[^7] = array2.Length - 5;
			OrientedPoint orientedPoint2 = array5[^1];
			array2[^4] = orientedPoint2.LocalToWorld(new Vector3(0f - num13, 0f, 0f));
			array2[^3] = orientedPoint2.LocalToWorld(new Vector3(0f - num13, height, 0f));
			array2[^2] = orientedPoint2.LocalToWorld(new Vector3(num13, height, 0f));
			array2[^1] = orientedPoint2.LocalToWorld(new Vector3(num13, 0f, 0f));
			array4[array2.Length - 4] = new Vector2(0f, 0f);
			array4[array2.Length - 3] = new Vector2(0f, 1f);
			array4[array2.Length - 2] = new Vector2(1f, 1f);
			array4[array2.Length - 1] = new Vector2(1f, 0f);
			Vector3 vector3 = orientedPoint2.LocalToWorldDirection(Vector3.forward);
			array3[array2.Length - 4] = vector3;
			array3[array2.Length - 3] = vector3;
			array3[array2.Length - 2] = vector3;
			array3[array2.Length - 1] = vector3;
			array[^6] = array2.Length - 2;
			array[^5] = array2.Length - 3;
			array[^4] = array2.Length - 4;
			array[^3] = array2.Length - 1;
			array[^2] = array2.Length - 2;
			array[^1] = array2.Length - 4;
		}
		mesh.vertices = array2;
		mesh.triangles = array;
		mesh.normals = array3;
		mesh.uv = array4;
		mesh.RecalculateBounds();
		return mesh;
	}

	private static ExtrudeShape GetExtrudeShape(float width, float wallHeight)
	{
		ExtrudeShape result = default(ExtrudeShape);
		float num = width * 0.5f;
		if (wallHeight > 0f)
		{
			result.verts = new Vector2[6]
			{
				new Vector2(num, 0f),
				new Vector2(num, wallHeight),
				new Vector2(num, wallHeight),
				new Vector2(0f - num, wallHeight),
				new Vector2(0f - num, wallHeight),
				new Vector2(0f - num, 0f)
			};
			result.normals = new Vector2[6]
			{
				Vector2.right,
				Vector2.right,
				Vector2.up,
				Vector2.up,
				Vector2.left,
				Vector2.left
			};
			result.us = new float[6] { 0f, 0.4f, 0.4f, 0.6f, 0.6f, 1f };
			result.lines = new int[6] { 0, 1, 2, 3, 4, 5 };
		}
		else
		{
			result.verts = new Vector2[2]
			{
				new Vector2(num, 0.01f),
				new Vector2(0f - num, 0.01f)
			};
			result.normals = new Vector2[2]
			{
				Vector2.up,
				Vector2.up
			};
			result.us = new float[2] { 0f, 1f };
			result.lines = new int[2] { 0, 1 };
		}
		return result;
	}
}
