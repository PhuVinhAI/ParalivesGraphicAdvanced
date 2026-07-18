using System.Collections.Generic;
using UnityEngine;

public class MeshPart
{
	public List<Vector3> Vertices = new List<Vector3>();

	public List<int> Triangles = new List<int>();

	public List<Vector2> UVs = new List<Vector2>();

	public bool IsOnSideA = true;

	public void Clear()
	{
		Vertices.Clear();
		Triangles.Clear();
		UVs.Clear();
		IsOnSideA = true;
	}
}
