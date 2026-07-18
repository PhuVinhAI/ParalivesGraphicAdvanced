public class ChangeInteractionTargetItemProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null || data.Interaction == null)
		{
			return _errorResult;
		}
		data.Interaction.ItemInstanceID = itemRoot.InstanceID;
		data.Interaction.TargetItem = ItemIDAndSlotOption.None;
		return _normalResult;
	}
}
