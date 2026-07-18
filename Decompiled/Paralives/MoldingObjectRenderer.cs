using UnityEngine;

public class MoldingObjectRenderer : MonoBehaviour
{
	public MoldingObject Molding;

	public MeshRenderer MeshRenderer;

	public MeshFilter MeshFilter;

	public MeshCollider MeshCollider;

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
	}
}
