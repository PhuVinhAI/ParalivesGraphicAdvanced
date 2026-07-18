using UnityEngine;

public class WidgetVisual : MonoBehaviour
{
	public Transform Transform;

	public MeshRenderer MeshRenderer;

	public MeshFilter MeshFilter;

	public int TextID { get; set; } = -1;

	public virtual void ChangeVisibility(bool show)
	{
		MeshRenderer.enabled = show;
	}

	public void AddCollider()
	{
		base.gameObject.layer = HybridReferences.Instance.LayerResizeWidget;
		base.gameObject.AddComponent<MeshCollider>();
		RaycastTarget raycastTarget = base.gameObject.AddComponent<RaycastTarget>();
		raycastTarget.RaycastObject = base.gameObject;
		raycastTarget.ColliderType = ColliderType.Widget;
	}

	public virtual void OnDestroy()
	{
		if (MeshRenderer != null && MeshRenderer.material != null)
		{
			Object.Destroy(MeshRenderer.material);
		}
		if (MeshFilter != null && MeshFilter.mesh != null)
		{
			Object.Destroy(MeshFilter.mesh);
			Object.Destroy(MeshFilter.sharedMesh);
		}
	}
}
