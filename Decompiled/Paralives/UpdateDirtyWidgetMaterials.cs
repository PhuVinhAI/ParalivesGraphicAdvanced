using UnityEngine;

public class UpdateDirtyWidgetMaterials : ParaSystemBase
{
	public override void Update()
	{
		foreach (GameObject dirtyWidget in WidgetManager.Instance.DirtyWidgets)
		{
			bool flag = false;
			foreach (Player player in PlayerManager.Instance.Players)
			{
				if (player.WidgetHovered != null && player.WidgetHovered == dirtyWidget)
				{
					flag = true;
				}
			}
			MeshRenderer component = dirtyWidget.GetComponent<MeshRenderer>();
			Material material = component.material;
			material.SetFloat("_SelectionAlpha", flag ? 1f : 0f);
			component.material = material;
		}
		WidgetManager.Instance.DirtyWidgets.Clear();
	}
}
