using UnityEngine;

namespace TriLibCore.Extensions;

public static class GameObjectExtensions
{
	public static Bounds CalculatePreciseBounds(this GameObject gameObject)
	{
		Bounds result = default(Bounds);
		bool flag = false;
		MeshFilter[] componentsInChildren = gameObject.GetComponentsInChildren<MeshFilter>();
		if (componentsInChildren.Length != 0)
		{
			result = GetMeshBounds(componentsInChildren[0].gameObject, componentsInChildren[0].sharedMesh);
			flag = true;
			for (int i = 1; i < componentsInChildren.Length; i++)
			{
				result.Encapsulate(GetMeshBounds(componentsInChildren[i].gameObject, componentsInChildren[i].sharedMesh));
			}
		}
		SkinnedMeshRenderer[] componentsInChildren2 = gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
		if (componentsInChildren2.Length != 0)
		{
			Mesh mesh = new Mesh();
			if (!flag)
			{
				componentsInChildren2[0].BakeMesh(mesh);
				result = GetMeshBounds(componentsInChildren2[0].gameObject, mesh);
			}
			for (int j = 1; j < componentsInChildren2.Length; j++)
			{
				componentsInChildren2[j].BakeMesh(mesh);
				result = GetMeshBounds(componentsInChildren2[j].gameObject, mesh);
			}
			Object.Destroy(mesh);
		}
		return result;
	}

	private static Bounds GetMeshBounds(GameObject gameObject, Mesh mesh)
	{
		Bounds result = default(Bounds);
		Vector3[] vertices = mesh.vertices;
		if (vertices.Length != 0)
		{
			result = new Bounds(gameObject.transform.TransformPoint(vertices[0]), Vector3.zero);
			for (int i = 1; i < vertices.Length; i++)
			{
				result.Encapsulate(gameObject.transform.TransformPoint(vertices[i]));
			}
		}
		return result;
	}

	public static Bounds CalculateBounds(this GameObject gameObject, bool localSpace = false)
	{
		Vector3 position = gameObject.transform.position;
		Quaternion rotation = gameObject.transform.rotation;
		Vector3 localScale = gameObject.transform.localScale;
		if (localSpace)
		{
			gameObject.transform.position = Vector3.zero;
			gameObject.transform.rotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
		}
		Bounds result = default(Bounds);
		Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>();
		if (componentsInChildren.Length != 0)
		{
			Bounds bounds = componentsInChildren[0].bounds;
			result.center = bounds.center;
			result.extents = bounds.extents;
			for (int i = 1; i < componentsInChildren.Length; i++)
			{
				Bounds bounds2 = componentsInChildren[i].bounds;
				result.Encapsulate(bounds2);
			}
		}
		if (localSpace)
		{
			gameObject.transform.position = position;
			gameObject.transform.rotation = rotation;
			gameObject.transform.localScale = localScale;
		}
		return result;
	}
}
