using UnityEngine;

public struct OrientedPoint(Vector3 position, Quaternion rotation)
{
	public Vector3 position = position;

	public Quaternion rotation = rotation;

	public Vector3 LocalToWorld(Vector3 point)
	{
		return position + rotation * point;
	}

	public Vector3 WorldToLocal(Vector3 point)
	{
		return Quaternion.Inverse(rotation) * (point - position);
	}

	public Vector3 LocalToWorldDirection(Vector3 dir)
	{
		return rotation * dir;
	}
}
