using System.Collections.Generic;
using Setting;

public class UpdateActiveItemAuras : ParaSystemBase
{
	public override void Update()
	{
		if (ParaTime.IsPaused)
		{
			return;
		}
		List<AssetLot> lots = LotManager.Instance.Lots;
		Aura[] allAuras = Settings.Get<Auras>().AllAuras;
		Dictionary<ItemObjectRoot, List<ulong>> itemsWithActiveAuras = AuraManager.Instance.ItemsWithActiveAuras;
		foreach (AssetLot item in lots)
		{
			if (item == null)
			{
				continue;
			}
			Aura[] array = allAuras;
			foreach (Aura aura in array)
			{
				if (aura == null || !aura.AutomaticallyAddThisAuraToItems || aura.ItemTags == null || aura.ItemTags.Length == 0)
				{
					continue;
				}
				UlongAndGuid[] itemTags = aura.ItemTags;
				foreach (UlongAndGuid ulongAndGuid in itemTags)
				{
					if (!item.ItemsByTag.ContainsKey(ulongAndGuid))
					{
						continue;
					}
					foreach (ItemObjectRoot item2 in item.ItemsByTag[ulongAndGuid])
					{
						if (item2 == null)
						{
							continue;
						}
						if (aura.MeetsRequirement(item2) && item2.gameObject.activeInHierarchy)
						{
							if (!itemsWithActiveAuras.ContainsKey(item2))
							{
								itemsWithActiveAuras[item2] = new List<ulong> { aura.GUID };
							}
							if (!itemsWithActiveAuras[item2].Contains(aura.GUID))
							{
								itemsWithActiveAuras[item2].Add(aura.GUID);
							}
						}
						else if (itemsWithActiveAuras.ContainsKey(item2) && itemsWithActiveAuras[item2].Contains(aura.GUID))
						{
							itemsWithActiveAuras[item2].Remove(aura.GUID);
						}
						if (itemsWithActiveAuras.ContainsKey(item2) && itemsWithActiveAuras[item2] != null && itemsWithActiveAuras[item2].Count == 0)
						{
							itemsWithActiveAuras.Remove(item2);
						}
					}
				}
			}
		}
	}
}
