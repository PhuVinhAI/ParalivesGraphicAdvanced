using Setting;

public class LotNPCCapacityEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.LotGUID == 0L)
		{
			if (data.ItemReference != null)
			{
				data.LotGUID = data.ItemReference.IsImpostorForLot;
			}
			if (data.LotGUID == 0L)
			{
				return false;
			}
		}
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(data.LotGUID);
		if (lotByGUID == null)
		{
			return false;
		}
		LotType lotTypeByGUID = Settings.Get<LotTypes>().GetLotTypeByGUID(lotByGUID.Data.LotTypeGUID);
		if (lotTypeByGUID == null)
		{
			return false;
		}
		int num = 0;
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (!character.IsDummy && !character.Data.IsDeadOrTakenAway && !character.IsInHousehold && !character.DoNotLoadVisual && (character.Data.CurrentTownAutonomyTargetLot == data.LotGUID || (character.Data.OnLotPerimeterZone != null && character.Data.OnLotPerimeterZone.RealLotGUID == data.LotGUID)))
			{
				num++;
			}
		}
		float num2 = (float)num / (float)lotTypeByGUID.MaxAmountOfNPCs;
		return ComparaisonService.Compare(requirement.Rule, num2 * 100f, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Lot NPC Capacity is {requirement.Rule} {requirement.Value}%";
	}
}
