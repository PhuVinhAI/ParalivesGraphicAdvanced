using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateItemsOnFire : ParaSystemBase
{
	public override void Update()
	{
		ItemManager instance = ItemManager.Instance;
		FireManager instance2 = FireManager.Instance;
		if (ParaTime.IsPaused || instance.ItemInEdition != null || instance2.ItemsOnFirePerLot.Count == 0)
		{
			return;
		}
		Fire fire = Settings.Get<Fire>();
		ItemStates itemStates = Settings.Get<ItemStates>();
		foreach (ulong key in instance2.ItemsOnFirePerLot.Keys)
		{
			if (!(AssetManager.Instance.GetAsset(key) is AssetLot assetLot) || instance2.ItemsOnFirePerLot[key].Count == 0)
			{
				continue;
			}
			List<ItemObjectRoot> list = instance2.ItemsOnFirePerLot[key];
			for (int num = list.Count - 1; num >= 0; num--)
			{
				ItemObjectRoot itemObjectRoot = list[num];
				if (!(itemObjectRoot == null))
				{
					if (!itemObjectRoot.gameObject.activeInHierarchy)
					{
						list.Remove(itemObjectRoot);
						assetLot.ItemInstanceOnFire.Remove(itemObjectRoot.InstanceID);
						if (instance2.FireObjects.ContainsKey(key) && instance2.FireObjects[key].Contains(itemObjectRoot.InstanceID))
						{
							instance2.FireObjects[key].Remove(itemObjectRoot.InstanceID);
						}
					}
					else if (!assetLot.ItemInstanceOnFire.ContainsKey(itemObjectRoot.InstanceID))
					{
						List<ParticleEffectInstance> value = instance2.SpawnFireParticleOnItem(itemObjectRoot);
						if (!itemObjectRoot.StateValues.ContainsKey(itemStates.ItemStateOnFire))
						{
							instance.ProcessStateEffectRule(itemObjectRoot, new ItemEffects
							{
								Duration = 0f,
								State = itemStates.ItemStateOnFire,
								StateEffect = StateRuleEffect.AddState,
								Value = 1f
							});
						}
						if (!itemObjectRoot.StateValues.ContainsKey(itemStates.ItemStateBurnt))
						{
							instance.ProcessStateEffectRule(itemObjectRoot, new ItemEffects
							{
								Duration = 0f,
								State = itemStates.ItemStateBurnt,
								StateEffect = StateRuleEffect.AddState
							});
						}
						assetLot.ItemInstanceOnFire.Add(itemObjectRoot.InstanceID, value);
					}
					else if (!itemObjectRoot.IsBurnt)
					{
						itemObjectRoot.StateValues[itemStates.ItemStateBurnt] += 1f / fire.TimeToBurnInMinutes * ParaTime.DeltaTime;
						if (itemObjectRoot.IsBurnt)
						{
							instance.ProcessStateEffectRule(itemObjectRoot, new ItemEffects
							{
								Duration = 0f,
								State = itemStates.ItemStateBurnt,
								StateEffect = StateRuleEffect.SetValue,
								Value = 1f
							});
							foreach (ItemMeshReference child in itemObjectRoot.GetChildren<ItemMeshReference>())
							{
								instance.DirtyMaterials.AddUnique(child);
							}
							ItemState[] states = Settings.Get<ItemStates>().States;
							foreach (ItemState itemState in states)
							{
								if (fire.StatesToResetOnBurn.Contains(itemState.GUID))
								{
									instance.ProcessStateEffectRule(itemObjectRoot, new ItemEffects
									{
										Duration = 0f,
										State = itemState.GUID,
										StateEffect = StateRuleEffect.SetValue,
										Value = 0f
									});
								}
							}
						}
					}
				}
			}
			if (assetLot.ItemFireTimer >= fire.ItemTimeForSpreadInMinutes && assetLot.ItemInstanceOnFire.Count - (instance2.FireObjects.ContainsKey(assetLot.GUID) ? instance2.FireObjects[assetLot.GUID].Count : 0) < fire.MaximumNumberOfItemsOnFire)
			{
				int index = Random.Range(0, list.Count);
				ItemObjectRoot itemObjectRoot2 = list[index];
				if (itemObjectRoot2 != null)
				{
					ItemObjectRoot itemObjectRoot3 = null;
					ItemObjectRoot[] itemRootsInRadius = instance.GetItemRootsInRadius(itemObjectRoot2, fire.RadiusOfSpread);
					foreach (ItemObjectRoot itemObjectRoot4 in itemRootsInRadius)
					{
						if (!list.Contains(itemObjectRoot4) && !itemObjectRoot4.IsBurnt && itemObjectRoot4.LotPlacedOnGUID == itemObjectRoot2.LotPlacedOnGUID && !itemObjectRoot4.IsWallItem && !itemObjectRoot4.IsCeilingItem && !(instance.GetFloorestItem(itemObjectRoot4).FloorPlacedOn != instance.GetFloorestItem(itemObjectRoot2).FloorPlacedOn) && InteractionManager.Instance.GetItemInteractionGroup(itemObjectRoot4) != null)
						{
							itemObjectRoot3 = itemObjectRoot4;
							break;
						}
					}
					if (itemObjectRoot3 != null)
					{
						list.Add(itemObjectRoot3);
					}
					else
					{
						FireManager.Instance.SpawnFireItem(itemObjectRoot2);
					}
				}
			}
			if (assetLot.ItemFireTimer >= fire.ItemTimeForSpreadInMinutes)
			{
				assetLot.ItemFireTimer = 0f;
			}
			assetLot.ItemFireTimer += ParaTime.DeltaTime;
		}
	}
}
