using Setting;

public class IsAtLotTypeEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null || character.Data == null)
		{
			return false;
		}
		if (!character.IsInHousehold && character.Data.CurrentTownAutonomyTargetLot != 0L)
		{
			AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(character.Data.CurrentTownAutonomyTargetLot);
			if (lotByGUID != null)
			{
				return lotByGUID.Data.LotTypeGUID == requirement.LotType;
			}
		}
		if (character.Data.OnLotPerimeterZone == null)
		{
			return false;
		}
		return character.Data.OnLotPerimeterZone.GetLotTypeGUID() == requirement.LotType;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.LotType == 0L)
		{
			return "Is at lot type [not set]";
		}
		LotType lotTypeByGUID = Settings.Get<LotTypes>().GetLotTypeByGUID(requirement.LotType);
		if (lotTypeByGUID == null)
		{
			return "Is at lot type [null]";
		}
		return "Is at lot type [" + lotTypeByGUID.DisplayName + "]";
	}
}
