using Setting;

public class InteractionItemStateEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.ItemState))
		{
			return false;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		foreach (AssetCharacterDataInteraction item in characterByGUID.Data.CurrentInteractionsInQueue)
		{
			if (item.State != AssetCharacterDataInteractionState.Running)
			{
				continue;
			}
			foreach (var copiedItemState in item.CopiedItemStates)
			{
				if (copiedItemState.Item1 == requirement.ItemState && ComparaisonService.Compare(requirement.Rule, copiedItemState.Item2, requirement.Value))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.ItemState == 0L)
		{
			return $"Interaction state [not defined] {requirement.Rule} {requirement.Value}";
		}
		ItemState stateByGUID = Settings.Get<ItemStates>().GetStateByGUID(requirement.ItemState);
		if (stateByGUID == null)
		{
			return $"Interaction state [null] {requirement.Rule} {requirement.Value}";
		}
		return $"Interaction state [{stateByGUID.DisplayName}] {requirement.Rule} {requirement.Value}";
	}
}
