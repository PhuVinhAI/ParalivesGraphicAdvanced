public class InteractionRunningIsLastInteractionEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		int num = -1;
		for (int i = 0; i < character.Data.CurrentInteractionsInQueue.Count; i++)
		{
			if (character.Data.CurrentInteractionsInQueue[i].State == AssetCharacterDataInteractionState.Running)
			{
				num = i;
			}
		}
		if (num == -1)
		{
			return true;
		}
		return num == character.Data.CurrentInteractionsInQueue.Count - 1;
	}
}
