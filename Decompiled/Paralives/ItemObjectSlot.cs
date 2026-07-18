using System.Collections.Generic;
using System.Text;
using Setting;

public class ItemObjectSlot : ItemObjectComponent
{
	[AutoGUID]
	public ulong GUID;

	[SettingItemReference(typeof(ItemSlots), "ItemSlotTypes", true)]
	public ulong SlotType;

	public bool IsFlipped;

	public List<ItemObjectLocator> Locators { get; set; } = new List<ItemObjectLocator>();

	private void Start()
	{
		ItemObjectLocator[] componentsInChildren = base.gameObject.GetComponentsInChildren<ItemObjectLocator>();
		foreach (ItemObjectLocator item in componentsInChildren)
		{
			Locators.Add(item);
		}
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectSlot:");
		if (GUID != 0L)
		{
			yaml.AppendLine(" GUID:" + GUID);
		}
		if (SlotType != 0L)
		{
			yaml.AppendLine(" SlotType:" + SlotType);
		}
		if (IsFlipped)
		{
			yaml.AppendLine(" IsFlipped:" + IsFlipped);
		}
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
			if (text == " SlotType")
			{
				Put(ref SlotType);
			}
			if (text == " IsFlipped")
			{
				Put(ref IsFlipped);
			}
		}
	}
}
