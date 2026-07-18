using System.Collections.Generic;
using System.Text;

public class ItemObjectWithStencilBufferHole : ItemObjectComponent
{
	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectWithStencilBufferHole:");
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
	}

	private void Start()
	{
		base.gameObject.layer = UnityLayersManager.Instance.GameObjects.ObjectWithStencilBufferHole;
	}
}
