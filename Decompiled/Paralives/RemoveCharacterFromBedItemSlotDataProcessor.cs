public class RemoveCharacterFromBedItemSlotDataProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		BedDeformationManager.Instance.StartAnimateRemoveCharacterInBedDeformation(data.CharacterGUID, data.ItemInstanceID);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Remove character from bed slot";
	}
}
