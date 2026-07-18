using System.Collections.Generic;
using BrightBit.Geometry;
using Sebastian.Geometry;
using UnityEngine;

public class MeshHoleUtils : MonoBehaviour
{
	public static Mesh GetMeshWithHoles(List<Vector2> mainShape, List<List<Vector2>> holes)
	{
		MartinezClipping martinezClipping = new MartinezClipping();
		BrightBit.Geometry.Polygon polygon = new BrightBit.Geometry.Polygon();
		List<BrightBit.Geometry.Polygon> list = new List<BrightBit.Geometry.Polygon>();
		SimpleClosedPath simpleClosedPath = new SimpleClosedPath(polygon);
		List<SimpleClosedPath> list2 = new List<SimpleClosedPath>();
		foreach (Vector2 item in mainShape)
		{
			simpleClosedPath.Add(item);
		}
		polygon.Add(simpleClosedPath);
		foreach (List<Vector2> hole in holes)
		{
			BrightBit.Geometry.Polygon polygon2 = new BrightBit.Geometry.Polygon();
			list.Add(polygon2);
			SimpleClosedPath simpleClosedPath2 = new SimpleClosedPath(polygon2);
			foreach (Vector2 item2 in hole)
			{
				simpleClosedPath2.Add(item2);
			}
			list2.Add(simpleClosedPath2);
			polygon2.Add(simpleClosedPath2);
		}
		polygon.ComputeHoles();
		foreach (BrightBit.Geometry.Polygon item3 in list)
		{
			item3.ComputeHoles();
		}
		BrightBit.Geometry.Polygon polygon3 = polygon;
		foreach (BrightBit.Geometry.Polygon item4 in list)
		{
			martinezClipping.subject = polygon3;
			martinezClipping.clipper = item4;
			polygon3 = martinezClipping.Compute(OperationType.DIFFERENCE);
			polygon3.ComputeHoles();
			martinezClipping = new MartinezClipping();
		}
		List<Shape> list3 = new List<Shape>();
		bool flag = false;
		for (int i = 0; i < polygon3.GetNumPaths(); i++)
		{
			Shape shape = new Shape();
			SimpleClosedPath path = polygon3.GetPath(i);
			foreach (Vector2 item5 in path.Points())
			{
				shape.points.Add(new Vector3(item5.x, 0f, item5.y));
			}
			list3.Add(shape);
			if (!path.IsHole())
			{
				flag = true;
			}
		}
		if (!flag)
		{
			Shape shape2 = new Shape();
			foreach (Vector2 item6 in mainShape)
			{
				shape2.points.Add(new Vector3(item6.x, 0f, item6.y));
			}
			list3.Add(shape2);
		}
		return new CompositeShape(list3).GetMesh();
	}

	public static Mesh GetSimpleQuadMesh()
	{
		Mesh mesh = new Mesh();
		Vector3[] vertices = new Vector3[4]
		{
			new Vector3(0f, 0f, 0f),
			new Vector3(1f, 0f, 0f),
			new Vector3(0f, 0f, 1f),
			new Vector3(1f, 0f, 1f)
		};
		mesh.vertices = vertices;
		int[] triangles = new int[6] { 0, 2, 1, 2, 3, 1 };
		mesh.triangles = triangles;
		Vector3[] normals = new Vector3[4]
		{
			Vector3.up,
			Vector3.up,
			Vector3.up,
			Vector3.up
		};
		mesh.normals = normals;
		Vector2[] uv = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f)
		};
		mesh.uv = uv;
		return mesh;
	}
}
