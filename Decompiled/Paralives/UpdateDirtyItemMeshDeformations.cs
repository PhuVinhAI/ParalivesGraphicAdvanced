using System.Linq;
using UnityEngine;

public class UpdateDirtyItemMeshDeformations : ParaSystemBase
{
	public override void Update()
	{
		ItemManager instance = ItemManager.Instance;
		foreach (ItemMeshDeformation dirtyMeshDeformation in instance.DirtyMeshDeformations)
		{
			if (dirtyMeshDeformation == null || dirtyMeshDeformation.MeshFilter == null)
			{
				continue;
			}
			Mesh mesh = dirtyMeshDeformation.MeshFilter.mesh;
			Vector3[] normals = mesh.normals;
			Vector3[] vertices = mesh.vertices;
			Color[] colors = mesh.colors;
			Vector2[] uv = mesh.uv;
			mesh.SetVertexBufferParams(vertices.Length, BedDeformationManager.Instance.Layout);
			dirtyMeshDeformation.MaximumVector = new Vector3(float.MinValue, 0f, float.MinValue);
			dirtyMeshDeformation.MinimumVector = new Vector3(float.MaxValue, 0f, float.MaxValue);
			dirtyMeshDeformation.VerticeData = new VerticeData[vertices.Length];
			for (int i = 0; i < dirtyMeshDeformation.VerticeData.Length; i++)
			{
				Vector3 position = vertices[i];
				dirtyMeshDeformation.VerticeData[i] = new VerticeData
				{
					Position = position,
					Normal = normals[i],
					Color = colors[i],
					TextureCoords = uv[i]
				};
				if (dirtyMeshDeformation.MinimumVector.z > position.z)
				{
					dirtyMeshDeformation.MinimumVector = new Vector3(dirtyMeshDeformation.MinimumVector.x, 0f, position.z);
				}
				if (dirtyMeshDeformation.MaximumVector.z < position.z + 0.03f)
				{
					dirtyMeshDeformation.MaximumVector = new Vector3(dirtyMeshDeformation.MaximumVector.x, 0f, position.z);
				}
				if (dirtyMeshDeformation.MinimumVector.x > position.x - 0.055f)
				{
					dirtyMeshDeformation.MinimumVector = new Vector3(position.x, 0f, dirtyMeshDeformation.MinimumVector.z);
				}
				if (dirtyMeshDeformation.MaximumVector.x < position.x + 0.055f)
				{
					dirtyMeshDeformation.MaximumVector = new Vector3(position.x, 0f, dirtyMeshDeformation.MaximumVector.z);
				}
			}
		}
		instance.DirtyMeshDeformations.Clear();
		foreach (ItemMeshDeformation item in instance.DirtyMeshDeformationsWaitForFrames.Keys.ToList())
		{
			if (instance.DirtyMeshDeformationsWaitForFrames[item]-- == 0)
			{
				instance.DirtyMeshDeformations.Add(item);
				instance.DirtyMeshDeformationsWaitForFrames.Remove(item);
			}
		}
	}
}
