using Setting;

public class NumberOfOfferedWantsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		Wants wants = Settings.Get<Wants>();
		int num = 0;
		foreach (AssetCharacterOfferedWant offeredWant in character.Data.OfferedWants)
		{
			bool flag = false;
			foreach (AssetCharacterWantData want in character.Data.Wants)
			{
				if (want.WantGUID == offeredWant.WantGUID)
				{
					flag = true;
					break;
				}
			}
			if (!flag && wants.GetWantByGUID(offeredWant.WantGUID).WantType == WantTypes.Want)
			{
				num++;
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Character has {requirement.Rule} {requirement.Value} wants that can be offered";
	}
}
