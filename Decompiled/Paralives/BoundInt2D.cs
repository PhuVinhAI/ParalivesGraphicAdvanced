using Unity.Mathematics;

public struct BoundInt2D
{
	public int2 min;

	public int2 max;

	public int Left => min.x;

	public int Right => max.x;

	public int Top => max.y;

	public int Bottom => min.y;

	public int Width => max.x - min.x + 1;

	public int Height => max.y - min.y + 1;

	public BoundInt2D(int2 min, int2 max)
	{
		this.min = min;
		this.max = max;
	}

	public BoundInt2D(int minX, int minY, int maxX, int maxY)
	{
		min = new int2(minX, minY);
		max = new int2(maxX, maxY);
	}

	public bool Contains(int2 point)
	{
		if (point.x >= min.x && point.x <= max.x && point.y >= min.y)
		{
			return point.y <= max.y;
		}
		return false;
	}

	public bool Contains(int x, int y)
	{
		if (x >= min.x && x <= max.x && y >= min.y)
		{
			return y <= max.y;
		}
		return false;
	}

	public BoundInt2D Encapsulate(int2 coords)
	{
		return new BoundInt2D
		{
			min = new int2(math.min(min.x, coords.x), math.min(min.y, coords.y)),
			max = new int2(math.max(max.x, coords.x), math.max(max.y, coords.y))
		};
	}

	public BoundInt2D Intersect(BoundInt2D bound)
	{
		return new BoundInt2D
		{
			min = new int2(math.max(min.x, bound.min.x), math.max(min.y, bound.min.y)),
			max = new int2(math.min(max.x, bound.max.x), math.min(max.y, bound.max.y))
		};
	}

	public BoundInt2D Grow(int amount)
	{
		return new BoundInt2D
		{
			min = new int2(min.x - amount, min.y - amount),
			max = new int2(max.x + amount, max.y + amount)
		};
	}

	public int2 CoordsInBounds(int2 coord)
	{
		return new int2(math.clamp(coord.x, min.x, max.x), math.clamp(coord.y, min.y, max.y));
	}

	public override string ToString()
	{
		return $"BoundInt2D(min: {min}, max: {max})";
	}
}
