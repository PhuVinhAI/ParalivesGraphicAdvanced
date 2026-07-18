public class IsOnLotWithFireEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		ulong lotForCharacter = CharacterManager.Instance.GetLotForCharacter(characterByGUID);
		if (lotForCharacter == 0L)
		{
			return false;
		}
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(lotForCharacter);
		if (lotByGUID == null)
		{
			return false;
		}
		return lotByGUID.ItemInstanceOnFire.Count > 0;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Character is on lot with fire";
	}
}
