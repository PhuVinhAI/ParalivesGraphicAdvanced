using System.Collections.Generic;
using System.Text;

public class ItemObjectSpawnableSurface : ItemObjectComponent
{
	public bool BlockSpawning;

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectSpawnableSurface:");
		if (BlockSpawning)
		{
			yaml.AppendLine(" BlockSpawning:" + BlockSpawning);
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " BlockSpawning")
			{
				Put(ref BlockSpawning);
			}
		}
	}
}
