using System.Collections.Generic;
using System.Text;
using Setting;

public class ItemObjectChairSlot : ItemObjectComponent
{
	[AutoGUID]
	public ulong GUID;

	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public List<UlongAndGuid> ChairTags = new List<UlongAndGuid>();

	public int ItemInSlotInstanceID { get; set; } = -1;

	public ulong RepeaterGUID { get; set; }

	private void Start()
	{
		if (base.isActiveAndEnabled)
		{
			base.Item.Root.ItemChairSlots[GUID] = this;
			base.CubeTransform = GetComponent<ItemCubeTransform>();
		}
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectChairSlot:");
		if (GUID != 0L)
		{
			yaml.AppendLine(" GUID:" + GUID);
		}
		AppendPrimitiveList(yaml, ChairTags, "ChairTags:", "Tag:", 1);
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " GUID")
			{
				Put(ref GUID);
			}
			if (text == " ChairTags")
			{
				PutPrimitiveList(lines, ChairTags, ref i, "  Tag");
			}
		}
	}
}
