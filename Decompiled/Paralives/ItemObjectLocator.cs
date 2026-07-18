using System.Collections.Generic;
using System.Text;
using Setting;

public class ItemObjectLocator : ItemObjectComponent
{
	[AutoGUID]
	public ulong GUID;

	[SettingItemReference(typeof(ItemLocators), "Tags", true)]
	public ulong Tag;

	public bool VaryBasedOnHeight;

	public ulong SlotGUID { get; set; }

	public ulong SlotTypeGUID { get; set; }

	private void Start()
	{
		ItemObjectSlot componentInParent = GetComponentInParent<ItemObjectSlot>();
		if (componentInParent != null)
		{
			SlotTypeGUID = componentInParent.SlotType;
			SlotGUID = componentInParent.GUID;
		}
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectLocator:");
		if (Tag != 0L)
		{
			yaml.AppendLine(" Tag:" + Tag);
		}
		if (VaryBasedOnHeight)
		{
			yaml.AppendLine(" VaryBasedOnHeight:" + VaryBasedOnHeight);
		}
		if (GUID != 0L)
		{
			yaml.AppendLine(" GUID:" + GUID);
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
			if (text == " Tag")
			{
				Put(ref Tag);
			}
			if (text == " VaryBasedOnHeight")
			{
				Put(ref VaryBasedOnHeight);
			}
		}
	}

	public bool IsLocatorValid(ItemObjectRoot root, ulong tagGUID, ulong slotGUID, ulong slotTypeGUID, LocatorData locatorData)
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (tagGUID != 0L && Tag != tagGUID)
		{
			return false;
		}
		if (slotGUID != 0L && SlotGUID != slotGUID)
		{
			return false;
		}
		if (slotTypeGUID != 0L && SlotTypeGUID != slotTypeGUID)
		{
			return false;
		}
		if (!PathfindingManager.Instance.IsItemPathableToPosition(root, locatorData.Position, checkItemOnItem: true))
		{
			return false;
		}
		return true;
	}
}
