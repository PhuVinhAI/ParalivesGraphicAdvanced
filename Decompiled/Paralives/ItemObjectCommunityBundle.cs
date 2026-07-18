using System.Collections.Generic;
using System.Text;

public class ItemObjectCommunityBundle : ItemObjectComponent
{
	public override void DeserializeComponentData(List<(string, string)> lines)
	{
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectCommunityBundle:");
	}
}
