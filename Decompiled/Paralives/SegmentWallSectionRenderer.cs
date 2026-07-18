using UnityEngine;

public class SegmentWallSectionRenderer : MonoBehaviour
{
	public WallVerticalSectionPartSides WallSide;

	public SegmentWallSectionObject WallSection;

	public MeshRenderer MeshRenderer;

	public MeshFilter MeshFilter;

	public MeshCollider MeshCollider;

	public Mesh MeshWithHoles;

	public Mesh Mesh;

	private void Start()
	{
		Initialize();
	}

	public void Initialize()
	{
		if (MeshRenderer == null)
		{
			MeshRenderer = base.gameObject.AddComponent<MeshRenderer>();
		}
		if (MeshFilter == null)
		{
			MeshFilter = base.gameObject.AddComponent<MeshFilter>();
		}
		if (MeshCollider == null)
		{
			MeshCollider = base.gameObject.AddComponent<MeshCollider>();
		}
		base.gameObject.layer = UnityLayersManager.Instance.GameObjects.Wall;
	}

	private void OnDestroy()
	{
		Object.Destroy(MeshWithHoles);
		Object.Destroy(Mesh);
	}
}
