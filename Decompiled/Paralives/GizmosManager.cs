using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class GizmosManager : MonoBehaviour
{
	public Material TransparentMaterial;

	public Material TransparentOverEverythingMaterial;

	public List<(GameObject, float)> GizmosDestructionTime = new List<(GameObject, float)>();

	public static GizmosManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public void DrawSceneTextGizmos(string text, Vector3 position, Color color, float duration = 5f)
	{
		TextMesh textMesh = new GameObject("TextGizmos").AddComponent<TextMesh>();
		textMesh.transform.parent = base.transform;
		textMesh.transform.position = position;
		textMesh.transform.localScale = new Vector3(0.025f, 0.025f, 0.025f);
		textMesh.text = text;
		textMesh.characterSize = 1f;
		textMesh.color = color;
		textMesh.fontSize = 64;
		textMesh.anchor = TextAnchor.MiddleCenter;
		textMesh.alignment = TextAlignment.Center;
		textMesh.gameObject.layer = HybridReferences.Instance.LayerResizeWidget;
		GizmosDestructionTime.Add((textMesh.gameObject, Time.unscaledTime + duration));
	}

	public void DrawSegment(SegmentObject segmentObject)
	{
		_ = segmentObject.transform.position;
		LineRenderer lineRenderer = CreateLineRenderer();
		lineRenderer.startColor = RandomColor();
		lineRenderer.endColor = lineRenderer.startColor;
		if (segmentObject.IsCurved)
		{
			lineRenderer.positionCount = segmentObject.SegmentPoints.Count;
			for (int i = 0; i < segmentObject.SegmentPoints.Count; i++)
			{
				lineRenderer.SetPosition(i, segmentObject.SegmentPoints[i]);
			}
		}
		else
		{
			lineRenderer.positionCount = 2;
			lineRenderer.SetPosition(0, segmentObject.NodeA.transform.position);
			lineRenderer.SetPosition(1, segmentObject.NodeB.transform.position);
		}
	}

	public LineRenderer DrawPoints(ICollection<Vector3> points, Color color = default(Color), bool loop = false, float width = 0.1f)
	{
		LineRenderer lineRenderer = CreateLineRenderer();
		lineRenderer.startColor = ((color == default(Color)) ? RandomColor() : color);
		lineRenderer.endColor = lineRenderer.startColor;
		lineRenderer.loop = loop;
		lineRenderer.startWidth = width;
		lineRenderer.endWidth = width;
		lineRenderer.positionCount = points.Count;
		lineRenderer.SetPositions(points.ToArray());
		return lineRenderer;
	}

	public void DrawPoints(ICollection<Vector3> points, float duration, Color color = default(Color), float width = 0.1f, bool loop = false)
	{
		LineRenderer lineRenderer = CreateLineRenderer();
		lineRenderer.startColor = ((color == default(Color)) ? RandomColor() : color);
		lineRenderer.endColor = lineRenderer.startColor;
		lineRenderer.startWidth = width;
		lineRenderer.endWidth = width;
		lineRenderer.loop = loop;
		lineRenderer.positionCount = points.Count;
		lineRenderer.SetPositions(points.ToArray());
		GizmosDestructionTime.Add((lineRenderer.gameObject, Time.unscaledTime + duration));
	}

	public void DrawLine(Vector3 start, Vector3 end, float duration = 0.05f, Color color = default(Color), float width = 0.05f)
	{
		LineRenderer lineRenderer = CreateLineRenderer();
		lineRenderer.startColor = ((color == default(Color)) ? RandomColor() : color);
		lineRenderer.endColor = lineRenderer.startColor;
		lineRenderer.startWidth = width;
		lineRenderer.endWidth = width;
		lineRenderer.positionCount = 2;
		Vector3[] positions = new Vector3[2] { start, end };
		lineRenderer.SetPositions(positions);
		GizmosDestructionTime.Add((lineRenderer.gameObject, Time.unscaledTime + duration));
	}

	public LineRenderer DrawLineAndReturn(Vector3 start, Vector3 end, Color color = default(Color), float width = 0.05f)
	{
		LineRenderer lineRenderer = CreateLineRenderer();
		lineRenderer.startColor = ((color == default(Color)) ? RandomColor() : color);
		lineRenderer.endColor = lineRenderer.startColor;
		lineRenderer.startWidth = width;
		lineRenderer.endWidth = width;
		lineRenderer.positionCount = 2;
		Vector3[] positions = new Vector3[2] { start, end };
		lineRenderer.SetPositions(positions);
		return lineRenderer;
	}

	public void DrawCircle(Vector3 position, float radius, float duration = 0.05f, Color color = default(Color), float width = 0.05f)
	{
		LineRenderer lineRenderer = CreateLineRenderer();
		lineRenderer.startColor = ((color == default(Color)) ? RandomColor() : color);
		lineRenderer.endColor = lineRenderer.startColor;
		lineRenderer.startWidth = width;
		lineRenderer.endWidth = width;
		int num = 8 + Mathf.CeilToInt(radius * 2f);
		lineRenderer.positionCount = num + 1;
		Vector3[] array = new Vector3[num + 1];
		for (int i = 0; i <= num; i++)
		{
			float f = (float)(i * 2) * (float)Math.PI / (float)num;
			float x = Mathf.Cos(f) * radius;
			float z = Mathf.Sin(f) * radius;
			array[i] = position + new Vector3(x, 0f, z);
		}
		lineRenderer.SetPositions(array);
		GizmosDestructionTime.Add((lineRenderer.gameObject, Time.unscaledTime + duration));
	}

	public void DrawNavmeshLink(NavMeshLink navMeshLink, float duration = 0.05f, Color color = default(Color), float width = 0.05f)
	{
		Vector3 vector = navMeshLink.transform.rotation * navMeshLink.startPoint + navMeshLink.transform.position;
		Vector3 vector2 = navMeshLink.transform.rotation * navMeshLink.endPoint + navMeshLink.transform.position;
		DrawLine(vector, vector2, duration, color, width);
		DrawLine(vector, vector + Vector3.up * 0.5f, duration, color, width);
		DrawLine(vector2, vector2 + Vector3.up * 0.5f, duration, color, width);
	}

	public void DrawRay(Ray ray, float distance, float duration = 0.05f, Color color = default(Color), float width = 0.05f)
	{
		DrawRay(ray.origin, ray.direction, distance, duration, color, width);
	}

	public void DrawRay(Vector3 origin, Vector3 direction, float distance, float duration = 0.05f, Color color = default(Color), float width = 0.05f)
	{
		LineRenderer lineRenderer = CreateLineRenderer();
		lineRenderer.startColor = ((color == default(Color)) ? RandomColor() : color);
		lineRenderer.endColor = lineRenderer.startColor;
		lineRenderer.startWidth = width;
		lineRenderer.endWidth = width;
		lineRenderer.positionCount = 2;
		Vector3 vector = origin + direction * distance;
		Vector3[] positions = new Vector3[2] { origin, vector };
		lineRenderer.SetPositions(positions);
		GizmosDestructionTime.Add((lineRenderer.gameObject, Time.unscaledTime + duration));
	}

	public void DrawBoxCast(Vector3 center, Vector3 halfExtents, Quaternion orientation, float distance, float duration = 0.05f, Color color = default(Color), float width = 0.05f)
	{
		Color a = ((color == default(Color)) ? RandomColor() : color);
		float magnitude = (orientation * halfExtents).magnitude;
		for (float num = 0f; num < distance; num += magnitude)
		{
			Color color2 = Color.Lerp(a, Color.clear, num / distance);
			DrawWiredBox(center + orientation * new Vector3(0f, 0f, num), halfExtents, orientation, duration, color2, width);
		}
	}

	public void DrawWiredBox(Vector3 center, Vector3 halfExtents, Quaternion orientation, float duration = 0.05f, Color color = default(Color), float width = 0.05f)
	{
		Color color2 = ((color == default(Color)) ? RandomColor() : color);
		Vector3[] array = new Vector3[10]
		{
			center + orientation * new Vector3(0f - halfExtents.x, 0f - halfExtents.y, halfExtents.z),
			center + orientation * new Vector3(halfExtents.x, 0f - halfExtents.y, halfExtents.z),
			center + orientation * new Vector3(halfExtents.x, 0f - halfExtents.y, 0f - halfExtents.z),
			center + orientation * new Vector3(0f - halfExtents.x, 0f - halfExtents.y, 0f - halfExtents.z),
			center + orientation * new Vector3(0f - halfExtents.x, 0f - halfExtents.y, halfExtents.z),
			center + orientation * new Vector3(0f - halfExtents.x, halfExtents.y, halfExtents.z),
			center + orientation * new Vector3(halfExtents.x, halfExtents.y, halfExtents.z),
			center + orientation * new Vector3(halfExtents.x, halfExtents.y, 0f - halfExtents.z),
			center + orientation * new Vector3(0f - halfExtents.x, halfExtents.y, 0f - halfExtents.z),
			center + orientation * new Vector3(0f - halfExtents.x, halfExtents.y, halfExtents.z)
		};
		DrawPoints(array, duration, color2, width);
		DrawLine(array[1], array[6], duration, color2, width);
		DrawLine(array[2], array[7], duration, color2, width);
		DrawLine(array[3], array[8], duration, color2, width);
	}

	public void DrawLineFromPointToVectorUp(Vector3 position, float duration, Color color = default(Color), float width = 0.1f)
	{
		DrawPoints(new List<Vector3>
		{
			position,
			position + Vector3.up
		}, duration, color, width);
	}

	public LineRenderer DrawLineFromPointToVectorUp(Vector3 position, Color color = default(Color), float width = 0.1f)
	{
		return DrawPoints(new List<Vector3>
		{
			position,
			position + Vector3.up
		}, color, loop: false, width);
	}

	public void DrawText(Vector3 position, float duration, string text, Color color = default(Color))
	{
		TextMesh textMesh = new GameObject("TextGizmos").AddComponent<TextMesh>();
		textMesh.transform.parent = base.transform;
		textMesh.transform.position = position;
		textMesh.transform.localScale = new Vector3(0.025f, 0.025f, 0.025f);
		textMesh.text = text;
		textMesh.characterSize = 1f;
		textMesh.color = ((color == default(Color)) ? RandomColor() : color);
		textMesh.fontSize = 64;
		textMesh.anchor = TextAnchor.MiddleCenter;
		textMesh.alignment = TextAlignment.Center;
		textMesh.gameObject.layer = HybridReferences.Instance.LayerResizeWidget;
		GizmosDestructionTime.Add((textMesh.gameObject, Time.unscaledTime + duration));
	}

	public void DrawWireSphere(Vector3 position, float radius, float duration, Color color)
	{
		LineRenderer lineRenderer = CreateLineRenderer();
		lineRenderer.startColor = ((color == default(Color)) ? RandomColor() : color);
		lineRenderer.endColor = lineRenderer.startColor;
		lineRenderer.startWidth = 0.1f;
		lineRenderer.endWidth = 0.1f;
		int num = 12 + Mathf.CeilToInt(radius * 2f);
		lineRenderer.positionCount = (num + 1) * 3;
		Vector3[] array = new Vector3[(num + 1) * 3];
		for (int i = 0; i <= num; i++)
		{
			float f = (float)(i * 2) * (float)Math.PI / (float)num;
			float num2 = Mathf.Cos(f) * radius;
			float num3 = Mathf.Sin(f) * radius;
			array[i] = position + new Vector3(num2, 0f, num3);
			array[i + num + 1] = position + new Vector3(num2, num3, 0f);
			array[i + (num + 1) * 2] = position + new Vector3(0f, num2, num3);
		}
		lineRenderer.SetPositions(array);
		GizmosDestructionTime.Add((lineRenderer.gameObject, Time.unscaledTime + duration));
	}

	private LineRenderer CreateLineRenderer()
	{
		LineRenderer lineRenderer = new GameObject("LineRenderer").AddComponent<LineRenderer>();
		lineRenderer.transform.parent = base.transform;
		lineRenderer.startWidth = 0.1f;
		lineRenderer.endWidth = 0.1f;
		lineRenderer.loop = true;
		lineRenderer.startColor = Color.green;
		lineRenderer.endColor = Color.green;
		lineRenderer.material = TransparentOverEverythingMaterial;
		lineRenderer.gameObject.layer = HybridReferences.Instance.LayerResizeWidget;
		return lineRenderer;
	}

	public Color RandomColor()
	{
		return Color.HSVToRGB(UnityEngine.Random.value, 1f, 1f);
	}

	public void ClearAllDebugGizmos()
	{
		foreach (var item2 in GizmosDestructionTime)
		{
			GameObject item = item2.Item1;
			if (item != null)
			{
				UnityEngine.Object.Destroy(item);
			}
		}
		GizmosDestructionTime.Clear();
	}
}
