using UnityEngine;

public struct BoundingBox
{
	public Vector3 min;

	public Vector3 max;

	public Vector3 BottomLeftBack => new Vector3(min.x, min.y, min.z);

	public Vector3 BottomRightBack => new Vector3(max.x, min.y, min.z);

	public Vector3 BottomLeftFront => new Vector3(min.x, min.y, max.z);

	public Vector3 BottomRightFront => new Vector3(max.x, min.y, max.z);

	public Vector3 Center => (min + max) / 2f;

	public Vector3 TopLeftBack => new Vector3(min.x, max.y, min.z);

	public Vector3 TopRightBack => new Vector3(max.x, max.y, min.z);

	public Vector3 TopLeftFront => new Vector3(min.x, max.y, max.z);

	public Vector3 TopRightFront => new Vector3(max.x, max.y, max.z);

	public Vector3 Size => max - min;

	public BoundingBox(Vector3 min, Vector3 max)
	{
		this.min = min;
		this.max = max;
	}

	public BoundingBox(Vector3 centerPosition, Vector3 size, Quaternion rotation)
	{
		Vector3 vector = rotation * size;
		min = centerPosition - vector / 2f;
		max = centerPosition + vector / 2f;
	}

	public BoundingBox(BoundingBox box)
	{
		min = box.min;
		max = box.max;
	}

	public void Expand(float amount)
	{
		min -= new Vector3(amount, amount, amount);
		max += new Vector3(amount, amount, amount);
	}

	public void Expand(Vector3 amount)
	{
		min -= amount;
		max += amount;
	}

	public void DrawGizmosFromCenter()
	{
		Debug.DrawLine(BottomLeftBack, Center, Color.red, 5f);
		Debug.DrawLine(BottomRightBack, Center, Color.red, 5f);
		Debug.DrawLine(BottomRightFront, Center, Color.red, 5f);
		Debug.DrawLine(BottomLeftFront, Center, Color.red, 5f);
		Debug.DrawLine(TopLeftBack, Center, Color.blue, 5f);
		Debug.DrawLine(TopRightBack, Center, Color.blue, 5f);
		Debug.DrawLine(TopRightFront, Center, Color.blue, 5f);
		Debug.DrawLine(TopLeftFront, Center, Color.blue, 5f);
	}

	public void DrawGizmos()
	{
		Debug.DrawLine(BottomLeftBack, BottomRightBack, Color.red, 0.01f);
		Debug.DrawLine(BottomLeftFront, BottomRightFront, Color.red, 0.01f);
		Debug.DrawLine(TopLeftBack, TopRightBack, Color.red, 0.01f);
		Debug.DrawLine(TopLeftFront, TopRightFront, Color.red, 0.01f);
		Debug.DrawLine(BottomLeftBack, TopLeftBack, Color.green, 0.01f);
		Debug.DrawLine(BottomRightBack, TopRightBack, Color.green, 0.01f);
		Debug.DrawLine(BottomLeftFront, TopLeftFront, Color.green, 0.01f);
		Debug.DrawLine(BottomRightFront, TopRightFront, Color.green, 0.01f);
		Debug.DrawLine(BottomLeftBack, BottomLeftFront, Color.blue, 0.01f);
		Debug.DrawLine(BottomRightBack, BottomRightFront, Color.blue, 0.01f);
		Debug.DrawLine(TopLeftBack, TopLeftFront, Color.blue, 0.01f);
		Debug.DrawLine(TopRightBack, TopRightFront, Color.blue, 0.01f);
	}

	public static implicit operator Bounds(BoundingBox box)
	{
		Vector3 center = (box.min + box.max) / 2f;
		Vector3 size = box.max - box.min;
		return new Bounds(center, size);
	}
}
