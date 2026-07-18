using UnityEngine;

public class ZoneWallPlatformRenderer : MonoBehaviour
{
	public ZoneWallPlatformObject WallZonePlatform;

	public bool IsUnderside;

	public MeshRenderer MeshRenderer;

	public MeshFilter MeshFilter;

	public MeshCollider MeshCollider;

	public Mesh MeshWithHoles;

	public Mesh MeshWithoutHoles;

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
		base.gameObject.layer = UnityLayersManager.Instance.GameObjects.FloorInvisible;
	}
}
