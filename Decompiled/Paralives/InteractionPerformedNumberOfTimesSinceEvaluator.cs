using System.Linq;
using Setting;

public class InteractionPerformedNumberOfTimesSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		MustFlag = false;
		float timeSince = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		data.TimeSince = timeSince;
		return EvaluateSince(requirement, data).evaluatesTrue;
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.Interaction))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		int num = 0;
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType != MemoryLogType.Interaction || assetCharacterMemoryLogSaveData.EndTime >= ParaTime.TotalMinutes || assetCharacterMemoryLogSaveData.WasCancelled || (requirement.LotType != 0L && ((requirement.IsLotTypeForbidden && assetCharacterMemoryLogSaveData.Data.LotTypeGUID == requirement.LotType) || (!requirement.IsLotTypeForbidden && assetCharacterMemoryLogSaveData.Data.LotTypeGUID != requirement.LotType))) || (requirement.Company != 0L && (!(AssetManager.Instance.GetAsset(assetCharacterMemoryLogSaveData.Data.LotGUID) is AssetLot assetLot) || !assetLot.Data.Companies.Contains(requirement.Company))) || assetCharacterMemoryLogSaveData.Data.InteractionGUID != requirement.Interaction || (requirement.InteractionSkin != 0L && requirement.InteractionSkin != assetCharacterMemoryLogSaveData.Data.ItemSkinGUID))
			{
				continue;
			}
			if (requirement.CatalogueItemTag != 0L)
			{
				ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(assetCharacterMemoryLogSaveData.Data.ItemInstanceID);
				if (itemByInstanceID == null)
				{
					continue;
				}
				CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemByInstanceID.CatalogueGUID);
				if (!Settings.Get<BuildModeCatalogTags>().ItemHasAllRequiredTags(itemByGUID.Tag, new ulong[1] { requirement.CatalogueItemTag }))
				{
					continue;
				}
			}
			if (requirement.CatalogueItem == 0L || requirement.CatalogueItem == assetCharacterMemoryLogSaveData.Data.ItemGUID)
			{
				if (MustFlag)
				{
					assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				}
				num++;
			}
		}
		float item = (float)num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}
}
