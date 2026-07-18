using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class ItemCutoutObject : ItemObjectComponent
{
	public MeshRenderer MeshRenderer { get; set; }

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemCutoutObject:");
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		base.Item.IgnoresMaterialRefreshes = true;
	}

	private void Start()
	{
		MeshRenderer = GetComponent<MeshRenderer>();
		MeshRenderer.material = HybridReferences.Instance.StencilBufferHoleMaterial;
		base.gameObject.GetComponent<MeshCollider>().enabled = false;
	}
}
