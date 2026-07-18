using Setting;
using UnityEngine;

public class ActionPerformedForDurationSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RecentAction))
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		Items items = Settings.Get<Items>();
		Skins skins = Settings.Get<Skins>();
		float num = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		float a = 0f;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.MemoryLogType != MemoryLogType.Action || assetCharacterMemoryLogSaveData.WasCancelled || assetCharacterMemoryLogSaveData.Data.ActionGUID != requirement.RecentAction)
			{
				continue;
			}
			if (requirement.TargettingSpecificItemTag && assetCharacterMemoryLogSaveData.Data.ItemInstanceID != 0)
			{
				bool flag = false;
				ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(assetCharacterMemoryLogSaveData.Data.ItemInstanceID);
				if (itemByInstanceID == null)
				{
					continue;
				}
				CatalogueItem itemByGUID = items.GetItemByGUID(itemByInstanceID.CatalogueGUID);
				if (itemByGUID != null && itemByGUID.Tag != null && itemByGUID.Tag.Length != 0)
				{
					UlongAndGuid[] tag = itemByGUID.Tag;
					for (int i = 0; i < tag.Length; i++)
					{
						if (tag[i] == requirement.CatalogueItemTag)
						{
							flag = true;
						}
					}
				}
				if (!flag)
				{
					continue;
				}
			}
			if (requirement.TargettingSpecificItemSkin && requirement.ItemSkin != assetCharacterMemoryLogSaveData.Data.ItemSkinGUID)
			{
				continue;
			}
			if (requirement.TargettingSpecificItemSkinProperty)
			{
				Skin skinByGUID = skins.GetSkinByGUID(assetCharacterMemoryLogSaveData.Data.ItemSkinGUID);
				if (skinByGUID == null || skinByGUID.GetProperty(requirement.SkinPropertyTag) == null)
				{
					continue;
				}
			}
			if (assetCharacterMemoryLogSaveData.EndTime > num)
			{
				a = assetCharacterMemoryLogSaveData.EndTime - Mathf.Max(num, assetCharacterMemoryLogSaveData.StartTime);
				break;
			}
		}
		a = Mathf.Min(a, requirement.TimePeriodSinceInMinutes);
		return ComparaisonService.Compare(requirement.Rule, a, requirement.Value);
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RecentAction))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		Items items = Settings.Get<Items>();
		Skins skins = Settings.Get<Skins>();
		float num = 0f;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.MemoryLogType != MemoryLogType.Action || assetCharacterMemoryLogSaveData.Data.ActionGUID != requirement.RecentAction)
			{
				continue;
			}
			if (requirement.TargettingSpecificItemTag && assetCharacterMemoryLogSaveData.Data.ItemInstanceID != 0)
			{
				bool flag = false;
				ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(assetCharacterMemoryLogSaveData.Data.ItemInstanceID);
				if (itemByInstanceID == null)
				{
					continue;
				}
				CatalogueItem itemByGUID = items.GetItemByGUID(itemByInstanceID.CatalogueGUID);
				if (itemByGUID != null && itemByGUID.Tag != null && itemByGUID.Tag.Length != 0)
				{
					UlongAndGuid[] tag = itemByGUID.Tag;
					for (int i = 0; i < tag.Length; i++)
					{
						if (tag[i] == requirement.CatalogueItemTag)
						{
							flag = true;
						}
					}
				}
				if (!flag)
				{
					continue;
				}
			}
			if (requirement.TargettingSpecificItemSkin && requirement.ItemSkin != assetCharacterMemoryLogSaveData.Data.ItemSkinGUID)
			{
				continue;
			}
			if (requirement.TargettingSpecificItemSkinProperty)
			{
				Skin skinByGUID = skins.GetSkinByGUID(assetCharacterMemoryLogSaveData.Data.ItemSkinGUID);
				if (skinByGUID == null || skinByGUID.GetProperty(requirement.SkinPropertyTag) == null)
				{
					continue;
				}
			}
			float num3 = assetCharacterMemoryLogSaveData.EndTime - Mathf.Max(data.TimeSince, assetCharacterMemoryLogSaveData.StartTime);
			if (num3 > 0f)
			{
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				num += num3;
			}
		}
		num = Mathf.Min(num, ParaTime.TotalMinutes - data.TimeSince);
		float item = num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.RecentAction == 0L)
		{
			return $"Action [None Set] has been performed for {requirement.Rule} {requirement.Value} minutes in the last {requirement.TimePeriodSinceInMinutes} minutes";
		}
		ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(requirement.RecentAction);
		if (actionByGUID == null)
		{
			return $"Action [NULL] has been performed for {requirement.Rule} {requirement.Value} minutes in the last {requirement.TimePeriodSinceInMinutes} minutes";
		}
		return $"Action [{actionByGUID.DisplayName}] has been performed for {requirement.Rule} {requirement.Value} minutes in the last {requirement.TimePeriodSinceInMinutes} minutes";
	}
}
