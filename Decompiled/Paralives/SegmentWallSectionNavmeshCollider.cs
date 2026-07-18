using UnityEngine;
using UnityEngine.AI;

public class SegmentWallSectionNavmeshCollider : MonoBehaviour
{
	public WallVerticalSectionPartSides WallSide;

	public SegmentWallSectionObject WallSection;

	public MeshCollider MeshCollider;

	public NavMeshModifier NavMeshModifier;

	public Mesh MeshWithHoles;

	public Mesh Mesh;

	private void Awake()
	{
		Initialize();
	}

	public void Initialize()
	{
		if (MeshCollider == null)
		{
			MeshCollider = base.gameObject.AddComponent<MeshCollider>();
		}
		if (NavMeshModifier == null)
		{
			NavMeshModifier = base.gameObject.AddComponent<NavMeshModifier>();
		}
		base.transform.localScale = new Vector3(1f, 0.9f, 1f);
		base.gameObject.layer = UnityLayersManager.Instance.GameObjects.NavmeshOnly;
	}

	private void OnDestroy()
	{
		Object.Destroy(MeshWithHoles);
		Object.Destroy(Mesh);
	}
}
