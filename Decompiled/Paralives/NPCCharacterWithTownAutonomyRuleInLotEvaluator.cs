using System.Collections.Generic;

public class NPCCharacterWithTownAutonomyRuleInLotEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return false;
		}
		List<ulong> currentPlayerHouseholdLotGUIDs = HouseholdManager.Instance.CurrentPlayerHouseholdLotGUIDs;
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (!character.IsDummy && character.IsLoaded && !character.IsInHousehold && currentPlayerHouseholdLotGUIDs.Contains(character.Data.CurrentTownAutonomyTargetLot) && character.Data.CurrentTownAutonomyRule == requirement.TownAutonomyRule)
			{
				return true;
			}
		}
		return false;
	}
}
