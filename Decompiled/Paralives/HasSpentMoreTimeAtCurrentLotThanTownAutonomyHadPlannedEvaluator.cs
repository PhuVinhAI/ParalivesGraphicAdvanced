public class HasSpentMoreTimeAtCurrentLotThanTownAutonomyHadPlannedEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		if (ParaTime.TotalMinutes >= characterByGUID.Data.EndOfCurrentTownAutonomyAction)
		{
			return true;
		}
		return false;
	}
}
