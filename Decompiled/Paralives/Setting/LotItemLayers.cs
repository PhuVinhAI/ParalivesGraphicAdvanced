using System.Collections.Generic;
using UnityEngine;

namespace Setting;

public class LotItemLayers : SettingBase
{
	public LotItemLayer[] AllLotItemLayers;

	[SettingItemReference(typeof(LotItemLayers), "AllLotItemLayers", true)]
	[Tooltip("Set an item layer here so all the items you place after are in this layer. Set to none when you are done and do not commit this field.")]
	public ulong CurrentLotItemLayer;

	[Header("Debug")]
	[Tooltip("If set, all items will be visible even if the requirements of their lot layers isnt met")]
	public bool AlwaysViewAllLotLayerItems;

	[Tooltip("If set, a pen icon will be visible in UISelected for items and allow you to change the layer directly")]
	public bool ItemShowsEditLotLayerItem;

	public LotItemLayer GetLotItemLayerByGUID(ulong GUID)
	{
		LotItemLayer[] allLotItemLayers = AllLotItemLayers;
		foreach (LotItemLayer lotItemLayer in allLotItemLayers)
		{
			if (lotItemLayer.GUID == GUID)
			{
				return lotItemLayer;
			}
		}
		return null;
	}

	public List<ulong> GetValidLotItemLayers()
	{
		ContextData data = default(ContextData);
		if (AllLotItemLayers == null)
		{
			return new List<ulong>();
		}
		List<ulong> list = new List<ulong>();
		LotItemLayer[] allLotItemLayers = AllLotItemLayers;
		foreach (LotItemLayer lotItemLayer in allLotItemLayers)
		{
			if (ContextEvaluationManager.Instance.Evaluate(lotItemLayer.VisibilityRequirements, data))
			{
				list.Add(lotItemLayer.GUID);
			}
		}
		return list;
	}
}
