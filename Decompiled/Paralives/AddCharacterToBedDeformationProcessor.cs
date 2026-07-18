public class AddCharacterToBedDeformationProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		BedDeformationManager.Instance.StartCharacterGetInBedDeformation(data.CharacterGUID, data.Interaction.UsedItem);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Add character from bed slot";
	}
}
