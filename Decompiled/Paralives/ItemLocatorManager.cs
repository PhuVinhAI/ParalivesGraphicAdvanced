using System.Collections.Generic;
using Setting;
using UnityEngine;

public class ItemLocatorManager
{
	private static ItemLocatorManager _instance;

	public Dictionary<int, ItemObjectRoot> ItemsWithLocators = new Dictionary<int, ItemObjectRoot>();

	public static ItemLocatorManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ItemLocatorManager();
			}
			return _instance;
		}
	}

	public void TryAddItemToLocatorList(ItemObjectRoot root)
	{
		if (root.GetChildren<ItemObjectLocator>().Count != 0 && !ItemsWithLocators.ContainsKey(root.InstanceID))
		{
			ItemsWithLocators.Add(root.InstanceID, root);
		}
	}

	public void TryRemovingItem(ItemObjectRoot root)
	{
		if (ItemsWithLocators.ContainsKey(root.InstanceID))
		{
			ItemsWithLocators.Remove(root.InstanceID);
		}
	}

	public LocatorData GetLastValidLocator(int itemInstanceID, float characterHeight, ulong characterModel, ulong slotGUID = 0uL, ulong slotTypeGUID = 0uL, ulong tagGUID = 0uL)
	{
		if (!ItemsWithLocators.ContainsKey(itemInstanceID))
		{
			return null;
		}
		ItemObjectRoot itemObjectRoot = ItemsWithLocators[itemInstanceID];
		LocatorData result = null;
		foreach (ItemObjectLocator child in itemObjectRoot.GetChildren<ItemObjectLocator>())
		{
			LocatorData locatorData = GetLocatorData(child, characterHeight, characterModel);
			if (child.IsLocatorValid(itemObjectRoot, tagGUID, slotGUID, slotTypeGUID, locatorData))
			{
				result = locatorData;
			}
		}
		return result;
	}

	public LocatorData GetValidLocatorWithPriorityList(int itemInstanceID, UlongAndGuid[] priorityList, float characterHeight, ulong characterModel, ulong slotGUID, ulong slotTypeGUID = 0uL)
	{
		if (priorityList != null && priorityList.Length != 0)
		{
			foreach (UlongAndGuid ulongAndGuid in priorityList)
			{
				LocatorData lastValidLocator = GetLastValidLocator(itemInstanceID, characterHeight, characterModel, slotGUID, slotTypeGUID, ulongAndGuid);
				if (lastValidLocator != null)
				{
					return lastValidLocator;
				}
			}
		}
		return GetLastValidLocator(itemInstanceID, characterHeight, characterModel, slotGUID, slotTypeGUID, 0uL);
	}

	public ItemObjectLocator GetValidLocatorRaw(int itemInstanceID, AssetCharacter character, ulong slotGUID = 0uL, ulong slotTypeGUID = 0uL, ulong tagGUID = 0uL)
	{
		if (ItemsWithLocators.ContainsKey(itemInstanceID))
		{
			return GetValidLocatorRaw(ItemsWithLocators[itemInstanceID], character, slotGUID, slotTypeGUID, tagGUID);
		}
		return null;
	}

	public ItemObjectLocator GetValidLocatorRaw(ItemObjectRoot objectRoot, AssetCharacter character, ulong slotGUID = 0uL, ulong slotTypeGUID = 0uL, ulong tagGUID = 0uL)
	{
		foreach (ItemObjectLocator child in objectRoot.GetChildren<ItemObjectLocator>())
		{
			LocatorData locatorData = GetLocatorData(child, character.Visual.Data.CharacterHeight, character.Data.CurrentCharacterModelGUID);
			if (child.IsLocatorValid(objectRoot, tagGUID, slotGUID, slotTypeGUID, locatorData))
			{
				return child;
			}
		}
		return null;
	}

	public List<LocatorData> GetItemLocatorsByTag(ItemObjectRoot objectRoot, float characterHeight, ulong characterModel, ulong slotTypeGUID = 0uL)
	{
		return GetItemLocatorsByTag(objectRoot, 0uL, characterHeight, characterModel, slotTypeGUID);
	}

	public List<LocatorData> GetItemLocatorsByTag(int itemInstanceID, ulong tagGUID, float characterHeight, ulong characterModel, ulong slotTypeGUID = 0uL)
	{
		if (ItemsWithLocators.ContainsKey(itemInstanceID))
		{
			return GetItemLocatorsByTag(ItemsWithLocators[itemInstanceID], tagGUID, characterHeight, characterModel, slotTypeGUID);
		}
		return null;
	}

	public List<LocatorData> GetItemLocatorsByTag(ItemObjectRoot objectRoot, ulong tagGUID, float characterHeight, ulong characterModel, ulong slotTypeGUID = 0uL)
	{
		List<LocatorData> list = new List<LocatorData>();
		foreach (ItemObjectLocator child in objectRoot.GetChildren<ItemObjectLocator>())
		{
			if (child.gameObject.activeInHierarchy && (tagGUID == 0L || child.Tag == tagGUID) && (slotTypeGUID == 0L || child.SlotTypeGUID == slotTypeGUID))
			{
				LocatorData locatorData = GetLocatorData(child, characterHeight, characterModel);
				list.Add(locatorData);
			}
		}
		return list;
	}

	public List<ItemObjectLocator> GetAllItemObjectLocators(ItemObjectRoot root, ulong locatorTag)
	{
		List<ItemObjectLocator> list = new List<ItemObjectLocator>();
		foreach (ItemObjectLocator child in root.GetChildren<ItemObjectLocator>())
		{
			if (child.gameObject.activeInHierarchy && (locatorTag == 0L || child.Tag == locatorTag))
			{
				list.Add(child);
			}
		}
		return list;
	}

	public List<ItemObjectLocator> GetItemObjectLocatorsWithoutParentSlot(ItemObjectRoot root, ulong locatorTag)
	{
		List<ItemObjectLocator> list = new List<ItemObjectLocator>();
		foreach (ItemObjectLocator child in root.GetChildren<ItemObjectLocator>())
		{
			if (child.gameObject.activeInHierarchy && child.SlotGUID == 0L && (locatorTag == 0L || child.Tag == locatorTag))
			{
				list.Add(child);
			}
		}
		return list;
	}

	public List<ItemObjectLocator> GetItemObjectLocatorsOfItemOn(ItemObjectRoot root, ulong slotType, ulong locatorType)
	{
		if (root.ItemPlacedOn == null)
		{
			return null;
		}
		ItemObjectRoot itemPlacedOn = root.ItemPlacedOn;
		List<ItemObjectLocator> list = new List<ItemObjectLocator>();
		foreach (ItemObjectLocator child in itemPlacedOn.GetChildren<ItemObjectLocator>())
		{
			if (child.gameObject.activeInHierarchy && (slotType == 0L || child.SlotTypeGUID == slotType) && (locatorType == 0L || child.Tag == locatorType))
			{
				list.Add(child);
			}
		}
		return list;
	}

	public List<LocatorData> GetItemLocatorsByGUID(int itemInstanceID, ulong tagGUID, float characterHeight, ulong characterModel, ulong slotGUID = 0uL)
	{
		if (ItemsWithLocators.ContainsKey(itemInstanceID))
		{
			return GetItemLocatorsByGUID(ItemsWithLocators[itemInstanceID], tagGUID, characterHeight, characterModel, slotGUID);
		}
		return new List<LocatorData>();
	}

	public List<LocatorData> GetItemLocatorsByGUID(ItemObjectRoot objectRoot, ulong tagGUID, float characterHeight, ulong characterModel, ulong slotGUID = 0uL)
	{
		float modelMinimumHeight = 0f;
		float modelMaximumHeight = 0f;
		if (characterModel != 0L)
		{
			CharacterModel modelByGUID = Settings.Get<CharacterModels>().GetModelByGUID(characterModel);
			modelMinimumHeight = modelByGUID.MinimumHeight;
			modelMaximumHeight = modelByGUID.MaximumHeight;
		}
		List<LocatorData> list = new List<LocatorData>();
		foreach (ItemObjectLocator child in objectRoot.GetChildren<ItemObjectLocator>())
		{
			if (child.gameObject.activeInHierarchy && (tagGUID == 0L || child.Tag == tagGUID) && (slotGUID == 0L || child.SlotGUID == slotGUID))
			{
				LocatorData locatorData = GetLocatorData(child, characterHeight, characterModel, modelMinimumHeight, modelMaximumHeight);
				list.Add(locatorData);
			}
		}
		return list;
	}

	public static LocatorData GetLocatorData(ItemObjectLocator locator, float characterHeight, ulong characterModel)
	{
		float modelMinimumHeight = 0f;
		float modelMaximumHeight = 0f;
		if (characterModel != 0L)
		{
			CharacterModel modelByGUID = Settings.Get<CharacterModels>().GetModelByGUID(characterModel);
			modelMinimumHeight = modelByGUID.MinimumHeight;
			modelMaximumHeight = modelByGUID.MaximumHeight;
		}
		return GetLocatorData(locator, characterHeight, characterModel, modelMinimumHeight, modelMaximumHeight);
	}

	public static LocatorData GetLocatorData(ItemObjectLocator locator, float characterHeight, ulong characterModel, float modelMinimumHeight, float modelMaximumHeight)
	{
		Transform transform = locator.transform;
		Vector3 vector = transform.position;
		Quaternion rotation = transform.rotation;
		if (locator.VaryBasedOnHeight && transform.childCount > 0 && characterModel != 0L && characterHeight != 0f)
		{
			Transform child = transform.GetChild(0);
			float value = (characterHeight - modelMinimumHeight) / (modelMaximumHeight - modelMinimumHeight);
			value = Mathf.Clamp(value, 0f, 1f);
			vector = Vector3.Lerp(transform.position, child.position, value);
			rotation = Quaternion.Lerp(transform.rotation, child.rotation, value);
			if (Settings.Get<Animations>().DrawLocatorRange)
			{
				GizmosManager.Instance.DrawRay(transform.position, Vector3.up * 0.5f, 0.5f, 0f, Color.red, 0.02f);
				GizmosManager.Instance.DrawRay(child.position, Vector3.up * 0.5f, 0.5f, 0f, Color.red, 0.02f);
				GizmosManager.Instance.DrawRay(vector, Vector3.up * 0.4f, 0.5f, 0f, Color.yellow, 0.03f);
				GizmosManager.Instance.DrawLine(transform.position, child.position, 0f, new Color(1f, 0.3f, 0f, 0.8f), 0.02f);
				GizmosManager.Instance.DrawSceneTextGizmos(locator.name, transform.position + Vector3.up * 0.35f, Color.yellow, 0f);
			}
		}
		else if (Settings.Get<Animations>().DrawLocatorRange)
		{
			GizmosManager.Instance.DrawRay(vector, Vector3.up * 0.5f, 0.5f, 0f, Color.yellow, 0.03f);
			GizmosManager.Instance.DrawSceneTextGizmos(locator.name, transform.position + Vector3.up * 0.35f, Color.yellow, 0f);
		}
		return new LocatorData
		{
			Position = vector,
			Rotation = rotation,
			TagGUID = locator.Tag,
			SlotGUID = locator.SlotGUID
		};
	}
}
