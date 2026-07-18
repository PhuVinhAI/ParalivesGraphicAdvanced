public class IsAtSameLotEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L || data.OtherCharacterGUID == 0L)
		{
			return false;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		AssetCharacter character2 = AssetManager.Instance.GetCharacter(data.OtherCharacterGUID);
		if (character.Data.CurrentOccupationIndex != -1 || character2.Data.CurrentOccupationIndex != -1)
		{
			return false;
		}
		if (character == null || character2 == null || character.Data.OnLotPerimeterZone == null || character2.Data.OnLotPerimeterZone == null)
		{
			return false;
		}
		return character2.Data.OnLotPerimeterZone.RealLotGUID == character.Data.OnLotPerimeterZone.RealLotGUID;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Is at same lot";
	}
}
