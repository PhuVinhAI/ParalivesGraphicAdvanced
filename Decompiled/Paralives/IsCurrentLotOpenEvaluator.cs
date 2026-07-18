using Setting;

public class IsCurrentLotOpenEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return true;
		}
		ulong lotForCharacter = CharacterManager.Instance.GetLotForCharacter(characterByGUID);
		if (lotForCharacter == 0L)
		{
			return true;
		}
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(lotForCharacter);
		if (lotByGUID == null)
		{
			return true;
		}
		ulong lotTypeGUID = lotByGUID.Data.LotTypeGUID;
		return Settings.Get<LotTypes>().GetLotTypeByGUID(lotTypeGUID)?.IsOpen() ?? true;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Character is at a lot in opening hours";
	}
}
