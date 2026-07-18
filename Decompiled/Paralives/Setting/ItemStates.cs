using UnityEngine;

namespace Setting;

public class ItemStates : SettingBase
{
	public ItemState[] States;

	[Header("Specific item states used elsewhere")]
	[SettingItemReference(typeof(ItemStates), "States", true)]
	public ulong ItemIsOn;

	[SettingItemReference(typeof(ItemStates), "States", true)]
	public ulong ItemStateBroken;

	[SettingItemReference(typeof(ItemStates), "States", true)]
	public ulong ItemStateDirty;

	[SettingItemReference(typeof(ItemStates), "States", true)]
	public ulong ItemStateOnFire;

	[SettingItemReference(typeof(ItemStates), "States", true)]
	public ulong ItemStateBurnt;

	[SettingItemReference(typeof(ItemStates), "States", true)]
	public ulong ItemStateCollectibles;

	[SettingItemReference(typeof(ItemStates), "States", true)]
	public ulong ItemStateForSale;

	public ItemState GetStateByGUID(ulong guid)
	{
		ItemState[] states = States;
		foreach (ItemState itemState in states)
		{
			if (itemState.GUID == guid)
			{
				return itemState;
			}
		}
		return null;
	}
}
