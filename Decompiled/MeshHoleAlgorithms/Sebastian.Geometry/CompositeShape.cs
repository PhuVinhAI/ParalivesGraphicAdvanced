using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Sebastian.Geometry;

public class CompositeShape
{
	public class CompositeShapeData
	{
		public struct LineSegment(Vector2 a, Vector2 b)
		{
			public readonly Vector2 a = a;

			public readonly Vector2 b = b;
		}

		public readonly Vector2[] points;

		public readonly Polygon polygon;

		public readonly int[] triangles;

		public List<CompositeShapeData> parents = new List<CompositeShapeData>();

		public List<CompositeShapeData> holes = new List<CompositeShapeData>();

		public bool IsValidShape { get; private set; }

		public CompositeShapeData(Vector3[] points)
		{
			this.points = points.Select((Vector3 v) => new Vector2(v.x, v.z)).ToArray();
			IsValidShape = points.Length >= 3 && !IntersectsWithSelf();
			if (IsValidShape)
			{
				polygon = new Polygon(this.points);
				Triangulator triangulator = new Triangulator(polygon);
				triangles = triangulator.Triangulate();
			}
		}

		public void ValidateHoles()
		{
			for (int i = 0; i < holes.Count; i++)
			{
				for (int j = i + 1; j < holes.Count; j++)
				{
					if (holes[i].OverlapsPartially(holes[j]))
					{
						holes[i].IsValidShape = false;
						break;
					}
				}
			}
			for (int num = holes.Count - 1; num >= 0; num--)
			{
				if (!holes[num].IsValidShape)
				{
					holes.RemoveAt(num);
				}
			}
		}

		public bool IsParentOf(CompositeShapeData otherShape)
		{
			if (otherShape.parents.Contains(this))
			{
				return true;
			}
			if (parents.Contains(otherShape))
			{
				return false;
			}
			bool flag = false;
			try
			{
				for (int i = 0; i < triangles.Length; i += 3)
				{
					if (Maths2D.PointInTriangle(polygon.points[triangles[i]], polygon.points[triangles[i + 1]], polygon.points[triangles[i + 2]], otherShape.points[0]))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
				for (int j = 0; j < points.Length; j++)
				{
					LineSegment lineSegment = new LineSegment(points[j], points[(j + 1) % points.Length]);
					for (int k = 0; k < otherShape.points.Length; k++)
					{
						LineSegment lineSegment2 = new LineSegment(otherShape.points[k], otherShape.points[(k + 1) % otherShape.points.Length]);
						if (Maths2D.LineSegmentsIntersect(lineSegment.a, lineSegment.b, lineSegment2.a, lineSegment2.b))
						{
							return false;
						}
					}
				}
			}
			catch (Exception)
			{
				return false;
			}
			return true;
		}

		public bool OverlapsPartially(CompositeShapeData otherShape)
		{
			for (int i = 0; i < points.Length; i++)
			{
				LineSegment lineSegment = new LineSegment(points[i], points[(i + 1) % points.Length]);
				for (int j = 0; j < otherShape.points.Length; j++)
				{
					LineSegment lineSegment2 = new LineSegment(otherShape.points[j], otherShape.points[(j + 1) % otherShape.points.Length]);
					if (Maths2D.LineSegmentsIntersect(lineSegment.a, lineSegment.b, lineSegment2.a, lineSegment2.b))
					{
						return true;
					}
				}
			}
			return false;
		}

		public bool IntersectsWithSelf()
		{
			for (int i = 0; i < points.Length; i++)
			{
				LineSegment lineSegment = new LineSegment(points[i], points[(i + 1) % points.Length]);
				for (int j = i + 2; j < points.Length; j++)
				{
					if ((j + 1) % points.Length != i)
					{
						LineSegment lineSegment2 = new LineSegment(points[j], points[(j + 1) % points.Length]);
						if (Maths2D.LineSegmentsIntersect(lineSegment.a, lineSegment.b, lineSegment2.a, lineSegment2.b))
						{
							return true;
						}
					}
				}
			}
			return false;
		}
	}

	public Vector3[] vertices;

	public int[] triangles;

	private Shape[] shapes;

	private float height;

	public CompositeShape(IEnumerable<Shape> shapes)
	{
		this.shapes = shapes.ToArray();
	}

	public Mesh GetMesh()
	{
		Process();
		return new Mesh
		{
			vertices = vertices,
			triangles = triangles,
			normals = vertices.Select((Vector3 x) => Vector3.up).ToArray()
		};
	}

	public void Process()
	{
		CompositeShapeData[] array = (from x in shapes
			select new CompositeShapeData(x.points.ToArray()) into x
			where x.IsValidShape
			select x).ToArray();
		for (int num = 0; num < array.Length; num++)
		{
			for (int num2 = 0; num2 < array.Length; num2++)
			{
				if (num != num2 && array[num].IsParentOf(array[num2]))
				{
					array[num2].parents.Add(array[num]);
				}
			}
		}
		CompositeShapeData[] array2 = array.Where((CompositeShapeData x) => x.parents.Count % 2 != 0).ToArray();
		foreach (CompositeShapeData compositeShapeData in array2)
		{
			compositeShapeData.parents.OrderByDescending((CompositeShapeData x) => x.parents.Count).First().holes.Add(compositeShapeData);
		}
		CompositeShapeData[] array3 = array.Where((CompositeShapeData x) => x.parents.Count % 2 == 0).ToArray();
		array2 = array3;
		for (int num3 = 0; num3 < array2.Length; num3++)
		{
			array2[num3].ValidateHoles();
		}
		Polygon[] array4 = array3.Select((CompositeShapeData x) => new Polygon(x.polygon.points, x.holes.Select((CompositeShapeData h) => h.polygon.points).ToArray())).ToArray();
		vertices = array4.SelectMany((Polygon x) => x.points.Select((Vector2 v2) => new Vector3(v2.x, height, v2.y))).ToArray();
		List<int> list = new List<int>();
		int num4 = 0;
		for (int num5 = 0; num5 < array4.Length; num5++)
		{
			int[] array5 = new Triangulator(array4[num5]).Triangulate();
			if (array5 != null)
			{
				for (int num6 = 0; num6 < array5.Length; num6++)
				{
					list.Add(array5[num6] + num4);
				}
			}
			num4 += array4[num5].numPoints;
		}
		triangles = list.ToArray();
	}
}
