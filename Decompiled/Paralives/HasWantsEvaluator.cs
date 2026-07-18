using Setting;

public class HasWantsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (requirement.Want == 0L)
		{
			return character.Data.Wants.Count > 0;
		}
		foreach (AssetCharacterWantData want in character.Data.Wants)
		{
			if (want.Status == AssetCharacterWantStatus.Active && want.WantGUID == requirement.Want)
			{
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.Want == 0L)
		{
			return "Has any want";
		}
		Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(requirement.Want);
		if (wantByGUID == null)
		{
			return "Has want [null]";
		}
		return "Has want [" + wantByGUID.DisplayName + "]";
	}
}
