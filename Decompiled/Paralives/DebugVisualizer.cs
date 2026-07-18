using System.Collections.Generic;
using UnityEngine;

public class DebugVisualizer : MonoBehaviour
{
	private class DebugPlane
	{
		public Vector3 Position;

		public Vector3 Normal;

		public float Size;

		public Color Color;

		public DebugPlane(Vector3 normal, Vector3 position, Color color = default(Color), float size = 2f)
		{
			Normal = normal;
			Position = position;
			Size = size;
			Color = ((color == default(Color)) ? _defaultColor : color);
		}
	}

	private struct DebugSphere(Vector3 position, Color color = default(Color), float size = 0.2f)
	{
		public Vector3 Position = position;

		public float Size = size;

		public Color Color = ((color == default(Color)) ? _defaultColor : color);
	}

	private struct DebugLine(Vector3 startPosition, Vector3 endPosition, Color color = default(Color))
	{
		public Vector3 StartPosition = startPosition;

		public Vector3 EndPosition = endPosition;

		public Color Color = ((color == default(Color)) ? _defaultColor : color);
	}

	private struct DebugRay(Vector3 position, Vector3 direction, Color color = default(Color))
	{
		public Vector3 Position = position;

		public Vector3 Direction = direction;

		public Color Color = ((color == default(Color)) ? _defaultColor : color);
	}

	private static Color _defaultColor = Color.green;

	private List<DebugPlane> _planes = new List<DebugPlane>();

	private List<DebugSphere> _spheres = new List<DebugSphere>();

	private List<DebugLine> _lines = new List<DebugLine>();

	private List<DebugRay> _rays = new List<DebugRay>();

	public static DebugVisualizer Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	private void OnDrawGizmos()
	{
		foreach (DebugPlane plane in _planes)
		{
			Gizmos.color = plane.Color;
			DrawDebugPlane(plane.Normal, plane.Position, plane.Size);
		}
		_planes.Clear();
		foreach (DebugSphere sphere in _spheres)
		{
			Gizmos.color = sphere.Color;
			Gizmos.DrawSphere(sphere.Position, sphere.Size);
		}
		_spheres.Clear();
		foreach (DebugLine line in _lines)
		{
			Gizmos.color = line.Color;
			Gizmos.DrawLine(line.StartPosition, line.EndPosition);
		}
		_lines.Clear();
		foreach (DebugRay ray in _rays)
		{
			Gizmos.color = ray.Color;
			Gizmos.DrawRay(ray.Position, ray.Direction);
		}
		_rays.Clear();
	}

	public void DrawPlane(Vector3 normal, Vector3 position, Color color = default(Color), float size = 2f)
	{
		_planes.Add(new DebugPlane(normal, position, color, size));
	}

	public void DrawLine(Vector3 startPosition, Vector3 endPosition, Color color = default(Color))
	{
		_lines.Add(new DebugLine(startPosition, endPosition, color));
	}

	public void DrawSphere(Vector3 position, Color color = default(Color), float size = 0.2f)
	{
		_spheres.Add(new DebugSphere(position, color, size));
	}

	public void DrawRay(Vector3 position, Vector3 direction, Color color = default(Color))
	{
		_rays.Add(new DebugRay(position, direction, color));
	}

	private void DrawDebugPlane(Vector3 normal, Vector3 position, float size)
	{
		Vector3 zero = Vector3.zero;
		zero = ((!(normal.normalized != Vector3.forward)) ? (Vector3.Cross(normal, Vector3.up).normalized * size) : (Vector3.Cross(normal, Vector3.forward).normalized * size));
		Vector3 vector = position + zero;
		Vector3 vector2 = position - zero;
		zero = Quaternion.AngleAxis(90f, normal) * zero;
		Vector3 vector3 = position + zero;
		Vector3 vector4 = position - zero;
		Gizmos.DrawLine(vector, vector2);
		Gizmos.DrawLine(vector3, vector4);
		Gizmos.DrawLine(vector, vector3);
		Gizmos.DrawLine(vector3, vector2);
		Gizmos.DrawLine(vector2, vector4);
		Gizmos.DrawLine(vector4, vector);
		Gizmos.DrawRay(position, normal);
	}

	public static void DebugLogColor(object obj, Color color)
	{
		Debug.Log($"<color=#{(byte)(color.r * 255f):X2}{(byte)(color.g * 255f):X2}{(byte)(color.b * 255f):X2}>{obj}</color>");
	}
}
