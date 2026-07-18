using Setting;

public class NPCsOnAWalkEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		int num = 0;
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (!character.IsDummy && !character.Data.IsDeadOrTakenAway && !character.IsInHousehold && !character.DoNotLoadVisual && character.Data.TownAutonomyDestinationState == TownAutonomyDestinationState.OnAWalkAroundTown)
			{
				num++;
			}
		}
		float num2 = (float)num / Settings.Get<Autonomy>().NPCsOnAWalkCapacity;
		return ComparaisonService.Compare(requirement.Rule, num2 * 100f, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Lot NPC Capacity is {requirement.Rule} {requirement.Value}%";
	}
}
