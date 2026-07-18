using System;

public class PolyLabel
{
	private class Cell
	{
		public float X { get; private set; }

		public float Y { get; private set; }

		public float H { get; private set; }

		public float D { get; private set; }

		public float Max { get; private set; }

		public Cell(float x, float y, float h, float[][][] polygon)
		{
			X = x;
			Y = y;
			H = h;
			D = PointToPolygonDist(X, Y, polygon);
			Max = D + H * (float)Math.Sqrt(2.0);
		}
	}

	private const float EPSILON = 1E-08f;

	public static float[] GetPolyLabel(float[][][] polygon, float precision = 1f)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		for (int i = 0; i < polygon[0].Length; i++)
		{
			float[] array = polygon[0][i];
			if (i == 0 || array[0] < num)
			{
				num = array[0];
			}
			if (i == 0 || array[1] < num2)
			{
				num2 = array[1];
			}
			if (i == 0 || array[0] > num3)
			{
				num3 = array[0];
			}
			if (i == 0 || array[1] > num4)
			{
				num4 = array[1];
			}
		}
		float num5 = num3 - num;
		float num6 = num4 - num2;
		float num7 = Math.Min(num5, num6);
		float num8 = num7 / 2f;
		PriorityQueue<float, Cell> priorityQueue = new PriorityQueue<float, Cell>();
		if (!FloatEquals(num7, 0f))
		{
			for (float num9 = num; num9 < num3; num9 += num7)
			{
				for (float num10 = num2; num10 < num4; num10 += num7)
				{
					Cell cell = new Cell(num9 + num8, num10 + num8, num8, polygon);
					priorityQueue.Enqueue(cell.Max, cell);
				}
			}
			Cell cell2 = GetCentroidCell(polygon);
			Cell cell3 = new Cell(num + num5 / 2f, num2 + num6 / 2f, 0f, polygon);
			if (cell3.D > cell2.D)
			{
				cell2 = cell3;
			}
			int num11 = priorityQueue.Count;
			while (priorityQueue.Count > 0)
			{
				Cell cell4 = priorityQueue.Dequeue();
				if (cell4.D > cell2.D)
				{
					cell2 = cell4;
				}
				if (!(cell4.Max - cell2.D <= precision))
				{
					num8 = cell4.H / 2f;
					Cell cell5 = new Cell(cell4.X - num8, cell4.Y - num8, num8, polygon);
					priorityQueue.Enqueue(cell5.Max, cell5);
					Cell cell6 = new Cell(cell4.X + num8, cell4.Y - num8, num8, polygon);
					priorityQueue.Enqueue(cell6.Max, cell6);
					Cell cell7 = new Cell(cell4.X - num8, cell4.Y + num8, num8, polygon);
					priorityQueue.Enqueue(cell7.Max, cell7);
					Cell cell8 = new Cell(cell4.X + num8, cell4.Y + num8, num8, polygon);
					priorityQueue.Enqueue(cell8.Max, cell8);
					num11 += 4;
				}
			}
			return new float[2] { cell2.X, cell2.Y };
		}
		return new float[2] { num, num2 };
	}

	private static float PointToPolygonDist(float x, float y, float[][][] polygon)
	{
		bool flag = false;
		float num = float.PositiveInfinity;
		foreach (float[][] array in polygon)
		{
			int num2 = 0;
			int num3 = array.Length;
			int num4 = num3 - 1;
			while (num2 < num3)
			{
				float[] array2 = array[num2];
				float[] array3 = array[num4];
				if (array2[1] > y != array3[1] > y && x < (array3[0] - array2[0]) * (y - array2[1]) / (array3[1] - array2[1]) + array2[0])
				{
					flag = !flag;
				}
				num = Math.Min(num, GetSegDistSq(x, y, array2, array3));
				num4 = num2++;
			}
		}
		return (float)(flag ? 1 : (-1)) * (float)Math.Sqrt(num);
	}

	private static float GetSegDistSq(float px, float py, float[] a, float[] b)
	{
		float num = a[0];
		float num2 = a[1];
		float num3 = b[0] - num;
		float num4 = b[1] - num2;
		if (!FloatEquals(num3, 0f) || !FloatEquals(num4, 0f))
		{
			float num5 = ((px - num) * num3 + (py - num2) * num4) / (num3 * num3 + num4 * num4);
			if (num5 > 1f)
			{
				num = b[0];
				num2 = b[1];
			}
			else if (num5 > 0f)
			{
				num += num3 * num5;
				num2 += num4 * num5;
			}
		}
		num3 = px - num;
		num4 = py - num2;
		return num3 * num3 + num4 * num4;
	}

	private static Cell GetCentroidCell(float[][][] polygon)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float[][] array = polygon[0];
		int num4 = 0;
		int num5 = array.Length;
		int num6 = num5 - 1;
		while (num4 < num5)
		{
			float[] array2 = array[num4];
			float[] array3 = array[num6];
			float num7 = array2[0] * array3[1] - array3[0] * array2[1];
			num2 += (array2[0] + array3[0]) * num7;
			num3 += (array2[1] + array3[1]) * num7;
			num += num7 * 3f;
			num6 = num4++;
		}
		if (FloatEquals(num, 0f))
		{
			return new Cell(array[0][0], array[0][1], 0f, polygon);
		}
		return new Cell(num2 / num, num3 / num, 0f, polygon);
	}

	private static bool FloatEquals(float a, float b)
	{
		return Math.Abs(a - b) < 1E-08f;
	}
}
