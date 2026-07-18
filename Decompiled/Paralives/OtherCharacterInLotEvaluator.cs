public class OtherCharacterInLotEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		ulong lotForCharacter = CharacterManager.Instance.GetLotForCharacter(character, canCheckLastFrequentedLot: false);
		if (lotForCharacter == 0L)
		{
			return false;
		}
		foreach (AssetCharacter character2 in CharacterManager.Instance.Characters)
		{
			if (character2.GUID != character.GUID && !character2.IsDummy && !character2.Data.IsDeadOrTakenAway && !character2.DoNotLoadVisual && CharacterManager.Instance.GetLotForCharacter(character2, canCheckLastFrequentedLot: false) == lotForCharacter && (!requirement.CheckOnlyIdleCharacters || character2.Data.CurrentInteractionsInQueue.Count == 0))
			{
				return true;
			}
		}
		return false;
	}
}
