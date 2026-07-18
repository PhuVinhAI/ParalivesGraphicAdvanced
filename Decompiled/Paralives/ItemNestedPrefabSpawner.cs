using System.Collections.Generic;
using System.Text;

public class ItemNestedPrefabSpawner : ItemObjectComponent
{
	[AssetInspector(AssetType.Prefab)]
	public ulong Prefab;

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemNestedPrefabSpawner:");
		yaml.AppendLine(" Prefab:" + Prefab);
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " Prefab")
			{
				Put(ref Prefab);
			}
		}
	}
}
