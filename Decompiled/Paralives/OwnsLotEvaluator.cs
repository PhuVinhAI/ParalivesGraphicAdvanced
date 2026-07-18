public class OwnsLotEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return false;
		}
		ulong num = data.LotGUID;
		if (num == 0L)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
			if (characterByGUID == null)
			{
				return false;
			}
			num = characterByGUID.Data.LastFrequentedLotGUID;
		}
		return HouseholdManager.Instance.GetOwnedLotsOfCharacterHousehold(data.CharacterGUID)?.Contains(num) ?? false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Character owns lot";
	}
}
