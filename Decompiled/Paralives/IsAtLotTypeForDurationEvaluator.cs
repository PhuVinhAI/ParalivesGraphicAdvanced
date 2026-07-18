using Setting;

public class IsAtLotTypeForDurationEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character.Data.OnLotPerimeterZone == null)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		float num = 0f;
		if (character.Data.OnLotPerimeterZone.GetLotTypeGUID() == requirement.LotType)
		{
			num = ParaTime.TotalMinutes - data.TimeSince;
		}
		float item = num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.LotType == 0L)
		{
			return $"Is at lot type [LOT TYPE] for {requirement.Rule} {requirement.Value} mins";
		}
		LotType lotTypeByGUID = Settings.Get<LotTypes>().GetLotTypeByGUID(requirement.LotType);
		if (lotTypeByGUID == null)
		{
			return $"Is at lot type [NULL] {requirement.Rule} {requirement.Value} mins";
		}
		return $"Is at lot type {lotTypeByGUID.DisplayName} {requirement.Rule} {requirement.Value} mins";
	}
}
