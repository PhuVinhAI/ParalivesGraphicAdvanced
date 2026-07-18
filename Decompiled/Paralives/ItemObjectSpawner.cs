using System.Collections.Generic;
using System.Text;

public class ItemObjectSpawner : ItemObjectComponent
{
	public ItemObjectRoot SpawnedItem { get; set; }

	private void Start()
	{
		ItemManager.Instance.SpawnerObjects.Add(this);
		ItemManager.Instance.DirtySpawnerObjects.Add(this);
	}

	private void OnDestroy()
	{
		ItemManager.Instance.SpawnerObjects.Remove(this);
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectSpawner:");
	}
}
