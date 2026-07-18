using System.Collections.Generic;
using System.Text;

public class ItemObjectMirror : ItemObjectComponent
{
	public bool IsMaterialInitialized { get; set; }

	private void Start()
	{
		ItemManager.Instance.Mirrors.Add(this);
	}

	private void OnDestroy()
	{
		ItemManager.Instance.Mirrors.Remove(this);
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectMirror:");
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		base.Item.IgnoresMaterialRefreshes = true;
	}
}
