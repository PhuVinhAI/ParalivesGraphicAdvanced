public class CharacterIsUsingOrTargetingItemEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
		{
			if (item.TargetItem.IsSome(out var value))
			{
				data.LogStringBuilder?.AppendLine(StaticLoggerUtils.GetUrledMsg($"CharacterIsUsingOrTargetingItemEvaluator: Checking item {value.ItemInstanceID} against {data.ItemInstanceID} : {value.ItemInstanceID == data.ItemInstanceID}", 11876, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
				if (value.ItemInstanceID == data.ItemInstanceID)
				{
					return true;
				}
			}
			if (item.UsedItem.IsSome(out value))
			{
				data.LogStringBuilder?.AppendLine(StaticLoggerUtils.GetUrledMsg($"CharacterIsUsingOrTargetingItemEvaluator: Checking used item {value.ItemInstanceID} against {data.ItemInstanceID} : {value.ItemInstanceID == data.ItemInstanceID}", 11882, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
				if (value.ItemInstanceID == data.ItemInstanceID)
				{
					return true;
				}
			}
		}
		data.LogStringBuilder?.AppendLine(StaticLoggerUtils.GetUrledMsg($"CharacterIsUsingOrTargetingItemEvaluator: No item found in interactions against {data.ItemInstanceID}", 11887, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\ContextEvaluationManager.cs"));
		return false;
	}
}
