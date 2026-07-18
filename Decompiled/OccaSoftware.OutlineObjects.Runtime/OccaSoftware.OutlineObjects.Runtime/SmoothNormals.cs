using UnityEngine;

namespace OccaSoftware.OutlineObjects.Runtime;

[RequireComponent(typeof(MeshFilter))]
[AddComponentMenu("OccaSoftware/Outline Objects/Smooth Normals")]
[ExecuteAlways]
public class SmoothNormals : MonoBehaviour
{
	private MeshFilter meshFilter;

	private Mesh meshSmooth;

	private Mesh meshCached;

	private void OnEnable()
	{
		meshFilter = GetComponent<MeshFilter>();
		GenerateNormals generateNormals = new GenerateNormals();
		meshCached = meshFilter.sharedMesh;
		meshSmooth = Object.Instantiate(meshFilter.sharedMesh);
		meshSmooth.name = meshFilter.sharedMesh.name + "_smoothed";
		generateNormals.GenerateSmoothNormals(meshSmooth);
		meshFilter.sharedMesh = meshSmooth;
	}

	private void OnDisable()
	{
		if (meshSmooth != null)
		{
			if (Application.isPlaying)
			{
				meshFilter.sharedMesh = meshCached;
				Object.Destroy(meshSmooth);
			}
			else
			{
				meshFilter.sharedMesh = meshCached;
				Object.DestroyImmediate(meshSmooth);
			}
		}
	}
}
