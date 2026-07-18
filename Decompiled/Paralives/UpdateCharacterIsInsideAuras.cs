using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateCharacterIsInsideAuras : ParaSystemBase
{
	public override void Update()
	{
		if (ParaTime.IsPaused)
		{
			return;
		}
		List<AssetCharacter> characters = CharacterManager.Instance.Characters;
		Auras auras = Settings.Get<Auras>();
		AuraManager instance = AuraManager.Instance;
		ContextData data = default(ContextData);
		foreach (AssetCharacter item in characters)
		{
			if (!item.IsLoaded || !item.IsVisibleInWorld || item.Data == null || item.Data.IsDeadOrTakenAway)
			{
				continue;
			}
			ZoneWallPlatformObject onZoneWallPlatformObject = item.Data.OnZoneWallPlatformObject;
			int num = ((onZoneWallPlatformObject != null) ? onZoneWallPlatformObject.WallZone.Layer : 0);
			foreach (AssetCharacter key in instance.CharactersWithActiveAuras.Keys)
			{
				data.CharacterGUID = key.GUID;
				foreach (ulong item2 in instance.CharactersWithActiveAuras[key])
				{
					Aura auraByGUID = auras.GetAuraByGUID(item2);
					bool flag = auraByGUID.AuraAffectsEmittingCharacter;
					if (auraByGUID.AffectsCharactersMeetingRequirements != 0L && !CharacterManager.Instance.CharacterHasCharacterRequirement(item.GUID, auraByGUID.AffectsCharactersMeetingRequirements))
					{
						continue;
					}
					if (auraByGUID.AuraAffectsEmittingCharacterIfRequirementsAreMet && item == key && auraByGUID.AuraAffectsEmittingCharacterRequirements != null)
					{
						flag = true;
						ContextRequirement[] auraAffectsEmittingCharacterRequirements = auraByGUID.AuraAffectsEmittingCharacterRequirements;
						foreach (ContextRequirement requirement in auraAffectsEmittingCharacterRequirements)
						{
							if (!ContextEvaluationManager.Instance.Evaluate(requirement, data))
							{
								flag = false;
								break;
							}
						}
					}
					if (!flag && item == key)
					{
						continue;
					}
					ZoneWallPlatformObject onZoneWallPlatformObject2 = key.Data.OnZoneWallPlatformObject;
					int num2 = ((onZoneWallPlatformObject2 != null) ? onZoneWallPlatformObject2.WallZone.Layer : 0);
					if ((!auraByGUID.NeedsToBeOnSameHouseLayer || num == num2) && (!auraByGUID.NeedsToBeOnSameWallZone || !(onZoneWallPlatformObject != onZoneWallPlatformObject2)) && (item == key || Vector3.Distance(item.Data.Position, key.Data.Position) < auraByGUID.EffectRadius))
					{
						MemoryManager.Instance.WriteMemory(item, MemoryLogType.InAura, new MemoryData
						{
							AuraGUID = item2,
							OtherCharacterGUID = key.GUID
						});
						if (item != key)
						{
							MemoryManager.Instance.WriteMemory(key, MemoryLogType.SomeoneIsInMyAura, new MemoryData
							{
								AuraGUID = item2,
								OtherCharacterGUID = item.GUID
							});
						}
					}
				}
			}
			foreach (ItemObjectRoot key2 in instance.ItemsWithActiveAuras.Keys)
			{
				if (key2 == null || key2.transform == null)
				{
					AuraManager.Instance.ItemsWithActiveAuras.Clear();
					return;
				}
				foreach (ulong item3 in instance.ItemsWithActiveAuras[key2])
				{
					Aura auraByGUID2 = auras.GetAuraByGUID(item3);
					if ((!auraByGUID2.NeedsToBeOnSameHouseLayer || key2.Layer == num) && (!auraByGUID2.NeedsToBeOnSameWallZone || !(key2.FloorPlacedOn != onZoneWallPlatformObject)) && Vector3.Distance(item.Data.Position, key2.transform.position) < auraByGUID2.EffectRadius)
					{
						MemoryManager.Instance.WriteMemory(item, MemoryLogType.InAura, new MemoryData
						{
							AuraGUID = item3,
							ItemInstanceID = key2.InstanceID,
							ItemGUID = key2.CatalogueGUID
						});
					}
				}
			}
		}
	}
}
