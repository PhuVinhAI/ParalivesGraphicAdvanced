public class NumberOfCharactersOnLotDoingInteractionEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		ulong lotForCharacter = CharacterManager.Instance.GetLotForCharacter(characterByGUID, canCheckLastFrequentedLot: false);
		if (lotForCharacter == 0L)
		{
			return false;
		}
		int num = 0;
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (!character.IsVisualLoaded || character.Data.IsDead || character.IsDummy || character.DoNotLoadVisual || character.GUID == data.CharacterGUID || CharacterManager.Instance.GetLotForCharacter(character, canCheckLastFrequentedLot: false) != lotForCharacter)
			{
				continue;
			}
			foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
			{
				if (item.State == AssetCharacterDataInteractionState.Running && item.InteractionSettingGUID == requirement.Interaction)
				{
					num++;
					break;
				}
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}
}
