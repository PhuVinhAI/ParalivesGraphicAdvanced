using System.Collections.Generic;
using UnityEngine;

public sealed class SpatialGrid2D<T>
{
	private sealed class SpatialCell
	{
		public int OffsetX;

		public int OffsetY;

		public float OriginX;

		public float OriginY;

		public float Dimension;

		public List<SpatialGridItem> Contents;

		public SpatialCell(int x, int y, float dimension)
		{
			OffsetX = x;
			OffsetY = y;
			OriginX = (float)OffsetX * dimension;
			OriginY = (float)OffsetY * dimension;
			Dimension = dimension;
			Contents = new List<SpatialGridItem>();
		}

		public bool ContainsPoint(float x, float y)
		{
			if (x >= OriginX && x < OriginX + Dimension && y >= OriginY)
			{
				return y < OriginY + Dimension;
			}
			return false;
		}

		public bool IntersectsCell(float x, float y, float radius)
		{
			return BoxCircle(OriginX, OriginX + Dimension, OriginY, OriginY + Dimension, x, y, radius);
		}

		public static bool BoxCircle(float boxMinX, float boxMaxX, float boxMinY, float boxMaxY, float circleX, float circleY, float circleRadius)
		{
			float num = Mathf.Clamp(circleX, boxMinX, boxMaxX);
			float num2 = Mathf.Clamp(circleY, boxMinY, boxMaxY);
			float num3 = circleX - num;
			float num4 = circleY - num2;
			return num3 * num3 + num4 * num4 < circleRadius * circleRadius;
		}

		public bool IntersectsChild(float x, float y, float radius)
		{
			for (int i = 0; i < Contents.Count; i++)
			{
				if (new Vector2(Contents[i].X - x, Contents[i].Y - y).sqrMagnitude < radius * radius)
				{
					return true;
				}
			}
			return false;
		}

		public List<SpatialGridItem> GetIntersections(float x, float y, float radius)
		{
			List<SpatialGridItem> list = new List<SpatialGridItem>(Contents.Count);
			for (int i = 0; i < Contents.Count; i++)
			{
				if (new Vector2(Contents[i].X - x, Contents[i].Y - y).sqrMagnitude < radius * radius)
				{
					list.Add(Contents[i]);
				}
			}
			return list;
		}
	}

	private sealed class SpatialGridItem
	{
		public int Index;

		public float X;

		public float Y;

		public float Radius;
	}

	private List<SpatialCell> GridCells;

	private List<T> GridItems;

	public float Width { get; private set; }

	public float Height { get; private set; }

	public float CellLength { get; private set; }

	public int CellsPerX { get; private set; }

	public int CellsPerY { get; private set; }

	public SpatialGrid2D(float width, float height, float minRadius, float maxRadius)
	{
		Width = width;
		Height = height;
		CellLength = (minRadius + maxRadius) * 0.5f / Mathf.Sqrt(2f);
		CellsPerX = Mathf.CeilToInt(Width / CellLength);
		CellsPerY = Mathf.CeilToInt(Height / CellLength);
		int capacity = CellsPerX * CellsPerY;
		GridCells = new List<SpatialCell>(capacity);
		GridItems = new List<T>(capacity);
		for (int i = 0; i < CellsPerY; i++)
		{
			for (int j = 0; j < CellsPerX; j++)
			{
				GridCells.Add(new SpatialCell(j, i, CellLength));
			}
		}
	}

	public bool Add(T item, float x, float y, float radius)
	{
		int index = GetIndex(x, y);
		if (index == -1)
		{
			return false;
		}
		Add(item, index, x, y, radius);
		return true;
	}

	public bool AddIfOpen(T item, float x, float y, float radius)
	{
		int index = GetIndex(x, y);
		if (!IsOpen(index, x, y, radius))
		{
			return false;
		}
		Add(item, index, x, y, radius);
		return true;
	}

	private void Add(T item, int cellIndex, float x, float y, float radius)
	{
		int num = Mathf.CeilToInt(radius / CellLength);
		int count = GridItems.Count;
		GridItems.Add(item);
		SpatialGridItem item2 = new SpatialGridItem
		{
			Index = count,
			X = x,
			Y = y,
			Radius = radius
		};
		for (int i = -num; i <= num; i++)
		{
			for (int j = -num; j <= num; j++)
			{
				int num2 = cellIndex + j + i * CellsPerX;
				if (num2 >= 0 && num2 < GridCells.Count && GridCells[num2].IntersectsCell(x, y, radius))
				{
					GridCells[num2].Contents.Add(item2);
				}
			}
		}
	}

	public void Remove(T t)
	{
		int i;
		for (i = 0; i < GridItems.Count; i++)
		{
			if (Comparer<T>.Default.Compare(GridItems[i], t) == 0)
			{
				GridItems.RemoveAt(i);
				break;
			}
		}
		for (int j = 0; j < GridCells.Count; j++)
		{
			SpatialCell spatialCell = GridCells[j];
			for (int num = spatialCell.Contents.Count - 1; num >= 0; num--)
			{
				if (spatialCell.Contents[num].Index == i)
				{
					spatialCell.Contents.RemoveAt(num);
				}
			}
		}
	}

	public void Clear()
	{
		GridItems.Clear();
		foreach (SpatialCell gridCell in GridCells)
		{
			gridCell.Contents.Clear();
		}
	}

	public bool IsOpen(float x, float y, float radius)
	{
		int index = GetIndex(x, y);
		return IsOpen(index, x, y, radius);
	}

	private bool IsOpen(int centerIndex, float x, float y, float radius)
	{
		if (centerIndex == -1)
		{
			return false;
		}
		int num = Mathf.CeilToInt(radius / CellLength);
		for (int i = -num; i <= num; i++)
		{
			for (int j = -num; j <= num; j++)
			{
				int num2 = centerIndex + j + i * CellsPerX;
				if (num2 >= 0 && num2 < GridCells.Count && GridCells[num2].IntersectsCell(x, y, radius) && GridCells[num2].IntersectsChild(x, y, radius))
				{
					return false;
				}
			}
		}
		return true;
	}

	private int GetIndex(float x, float y)
	{
		if (x < 0f || x > Width || y < 0f || y > Height)
		{
			return -1;
		}
		int num = (int)(x / CellLength);
		int num2 = (int)(y / CellLength);
		return num + num2 * CellsPerX;
	}

	public List<T> GetAt(float x, float y, float radius)
	{
		List<T> list = new List<T>();
		int index = GetIndex(x, y);
		if (index != -1)
		{
			List<SpatialGridItem> intersections = GridCells[index].GetIntersections(x, y, radius);
			for (int i = 0; i < intersections.Count; i++)
			{
				list.Add(GridItems[intersections[i].Index]);
			}
		}
		return list;
	}
}
