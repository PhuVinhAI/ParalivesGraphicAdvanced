using UnityEngine;

public class UpdateItemMirrors : ParaSystemBase
{
	public override void Update()
	{
		foreach (ItemObjectMirror mirror in ItemManager.Instance.Mirrors)
		{
			if (mirror == null || !mirror.isActiveAndEnabled)
			{
				continue;
			}
			ItemMeshReference component = mirror.GetComponent<ItemMeshReference>();
			if (!(component == null) && component.MeshRenderer.enabled)
			{
				Material material = component.MeshRenderer.material;
				if (!mirror.IsMaterialInitialized)
				{
					material = MaterialBuilder.Init().WithShaderType(ShaderType.Mirror).WithColor(Color.white)
						.BuildNew();
					mirror.IsMaterialInitialized = true;
				}
				MirrorManager.Instance.UpdateMirrorRender(mirror.Item.Root.InstanceID, 0, material, mirror.transform.position, mirror.transform.forward);
				component.MeshRenderer.material = material;
			}
		}
	}
}
