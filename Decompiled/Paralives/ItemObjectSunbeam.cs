using System.Collections.Generic;
using System.Text;

public class ItemObjectSunbeam : ItemObjectComponent
{
	public SunbeamManagerItem Sunbeam { get; set; }

	private void Start()
	{
		ItemManager.Instance.ItemsThatCanHaveASunbeam.Add(this);
	}

	private void OnDestroy()
	{
		ItemManager.Instance.ItemsThatCanHaveASunbeam.Remove(this);
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectSunbeam:");
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
	}
}
