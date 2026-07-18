using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

public class TerrainChunk : MonoBehaviour
{
	private const float SizeIncreaseToEnsureMergingBetweenChunks = 0.001f;

	[Header("Terrain Mesh")]
	public MeshRenderer MeshRenderer;

	public MeshFilter MeshFilter;

	public MeshCollider MeshCollider;

	public NavMeshSurface NavMeshSurface;

	private Mesh _currentMesh;

	public int CurrentMeshCreationRequest = -1;

	public int2 IndexCoords;

	public int2 HeightSize;

	public List<NavMeshLink> NavMeshLinksTop { get; set; } = new List<NavMeshLink>();

	public List<NavMeshLink> NavMeshLinksRight { get; set; } = new List<NavMeshLink>();

	public bool HasPendingMeshCreationRequest => CurrentMeshCreationRequest > -1;

	public void Init(int2 indexCoords, int2 heightSize, float pointSpacing, int splatMapPixels)
	{
		IndexCoords = indexCoords;
		HeightSize = heightSize;
		base.transform.position = new Vector3((float)(indexCoords.x * heightSize.x) * pointSpacing, 0f, (float)(indexCoords.y * heightSize.y) * pointSpacing);
		float x = (float)heightSize.x / 2f * pointSpacing;
		float z = (float)heightSize.y / 2f * pointSpacing;
		NavMeshSurface.size = new Vector3((float)heightSize.x * pointSpacing + 0.001f, 150f, (float)heightSize.y * pointSpacing + 0.001f);
		NavMeshSurface.center = new Vector3(x, 25f, z);
		MeshRenderer.sharedMaterial = new Material(MeshRenderer.material);
		float num = 1f / (float)(splatMapPixels + 2);
		float num2 = 1f / (float)(splatMapPixels + 2);
		Vector4 value = new Vector4(num, 1f - num, num2, 1f - num2);
		MeshRenderer.sharedMaterial.SetVector("_SplatMapRemap", value);
		float num3 = 1f / (float)(heightSize.x + 2);
		float num4 = 1f / (float)(heightSize.y + 2);
		Vector4 value2 = new Vector4(num3, 1f - num3, num4, 1f - num4);
		MeshRenderer.sharedMaterial.SetVector("_TerrainHoleMaskRemap", value2);
	}

	public void LoadSplatMapToChunk(int splatMapIndex, Texture2D splatMap)
	{
		MeshRenderer.sharedMaterial.SetTexture($"_TerrainSplatMap{splatMapIndex}", splatMap);
	}

	public void SetMesh(Mesh mesh)
	{
		if (_currentMesh != null)
		{
			Object.Destroy(_currentMesh);
		}
		_currentMesh = mesh;
		MeshFilter.mesh = mesh;
		base.gameObject.name = _currentMesh.name;
		MeshCollider.sharedMesh = mesh;
		PathfindingManager.Instance?.SetTerrainChunkDirty(this);
	}
}
