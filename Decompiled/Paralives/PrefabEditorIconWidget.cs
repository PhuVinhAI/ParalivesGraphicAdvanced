using System;
using Setting;
using UnityEngine;

public class PrefabEditorIconWidget : WidgetVisual
{
	public Transform Parent;

	public Action OnClickCallback;

	public void CreateWidgetVisual(WidgetVisualData visualData, Color color)
	{
		base.gameObject.layer = LayerMask.NameToLayer("ResizeWidget");
		base.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
		Mesh mesh = AssetManager.Instance.GetMesh(visualData.MeshGUID);
		Material material = MaterialBuilder.Init().WithShaderDefiner(visualData.ShaderDefiner).BuildNew();
		material.mainTexture = AssetManager.Instance.GetTexture(visualData.TextureGUID);
		material.color = color;
		MeshRenderer.material = material;
		MeshFilter.mesh = mesh;
	}

	public void OnClick()
	{
		OnClickCallback();
	}
}
