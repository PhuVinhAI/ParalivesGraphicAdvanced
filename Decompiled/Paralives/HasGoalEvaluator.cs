using System.Collections.Generic;
using Setting;

public class HasGoalEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return false;
		}
		if (requirement.Goal == 0L)
		{
			return false;
		}
		if (!requirement.CheckForAnyCharacterInHousehold && CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID) == null)
		{
			return false;
		}
		List<ulong> list = (requirement.CheckForAnyCharacterInHousehold ? HouseholdManager.Instance.CurrentHousehold.Data.Characters : new List<ulong> { data.CharacterGUID });
		foreach (ulong item in list)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item);
			if (list == null)
			{
				continue;
			}
			foreach (AssetCharacterGoalData goalsSaveDatum in characterByGUID.Data.GoalsSaveData)
			{
				if (goalsSaveDatum.GoalGUID == requirement.Goal && !GoalsManager.Instance.IsGoalCompleted(characterByGUID, requirement.Goal))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		Goal goalByGUID = Settings.Get<Goals>().GetGoalByGUID(requirement.Goal);
		string text = ((requirement.Goal == 0L) ? "[GOAL]" : ((goalByGUID != null) ? goalByGUID.DisplayName : "[NULL]"));
		return "Character has goal " + text;
	}
}
