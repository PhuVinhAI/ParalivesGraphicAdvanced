using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class ItemFinderRules : SettingBase
{
	[Header("Item Finder Rules")]
	public ItemFinderRule[] Rules;

	public SittingItemFinderRule[] SittingRules;

	[Header("Generic Context Requirements")]
	[Tooltip("List of context requirements that must be met for all items found with their ItemFinderRules")]
	public ContextRequirement[] GenericRequirements;

	public ItemFinderRule GetItemRuleByGUID(ulong GUID)
	{
		ItemFinderRule[] rules = Rules;
		foreach (ItemFinderRule itemFinderRule in rules)
		{
			if (itemFinderRule.GUID == GUID)
			{
				return itemFinderRule;
			}
		}
		return null;
	}

	public SittingItemFinderRule GetSittingRuleByGUID(ulong GUID)
	{
		SittingItemFinderRule[] sittingRules = SittingRules;
		foreach (SittingItemFinderRule sittingItemFinderRule in sittingRules)
		{
			if (sittingItemFinderRule.GUID == GUID)
			{
				return sittingItemFinderRule;
			}
		}
		return null;
	}

	public string GetRuleDisplayName(ulong GUID)
	{
		ItemFinderRule itemRuleByGUID = GetItemRuleByGUID(GUID);
		if (itemRuleByGUID == null)
		{
			return "Rule not found";
		}
		return itemRuleByGUID.DisplayName;
	}

	public override void Start()
	{
		SetCallbacks();
	}

	public override void UpdateWhenDirty()
	{
		SetCallbacks();
	}

	private void SetCallbacks()
	{
		ItemFinderRule[] rules = Rules;
		foreach (ItemFinderRule itemFinderRule in rules)
		{
			itemFinderRule.DrawLinesOnAllItemsMatching = delegate
			{
				ItemFinderRule itemFinderRule2 = itemFinderRule;
				DrawLinesOnAllItemsMatching(itemFinderRule2);
			};
			itemFinderRule.PrintFoundObjects = delegate
			{
				_ = itemFinderRule;
				List<int> itemsMatchingItemFinderRule = ItemFinderRuleManager.Instance.GetItemsMatchingItemFinderRule(itemFinderRule.GUID, LotManager.Instance.Lots.Select((AssetLot x) => x.GUID));
				if (itemsMatchingItemFinderRule != null)
				{
					List<string> values = itemsMatchingItemFinderRule.Select((int x) => ItemManager.Instance.GetItemByInstanceID(x).name).ToList();
					string arg = string.Join(", ", values);
					Debug.Log($"Items found : {itemsMatchingItemFinderRule.Count}\n{arg}");
				}
			};
		}
		if (SittingRules == null)
		{
			return;
		}
		SittingItemFinderRule[] sittingRules = SittingRules;
		foreach (SittingItemFinderRule sittingItemFinderRule in sittingRules)
		{
			sittingItemFinderRule.DrawLinesOnAllItemsMatching = delegate
			{
				SittingItemFinderRule rule = sittingItemFinderRule;
				DrawLinesOnAllSittingItemsMatching(rule);
			};
		}
	}

	private void DrawLinesOnAllSittingItemsMatching(SittingItemFinderRule rule)
	{
	}

	private void DrawLinesOnAllItemsMatching(ItemFinderRule itemFinderRule)
	{
		List<int> itemsMatchingItemFinderRule = ItemFinderRuleManager.Instance.GetItemsMatchingItemFinderRule(itemFinderRule.GUID, LotManager.Instance.Lots.Select((AssetLot x) => x.GUID));
		foreach (int item in itemsMatchingItemFinderRule)
		{
			ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(item);
			GizmosManager.Instance.DrawLineFromPointToVectorUp(itemByInstanceID.transform.position, 5f, Color.green);
		}
		Debug.Log($"Found {itemsMatchingItemFinderRule.Count} items matching rule {itemFinderRule.DisplayName}");
	}
}
