using System.Collections.Generic;
using Setting;

public class CharactersPerformActionOnItemSelfCreatedEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		List<ulong> list = new List<ulong>();
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (character.GUID == data.CharacterGUID || character.IsDummy || character.Data.IsDeadOrTakenAway || character.DoNotLoadVisual || character.Data.CurrentInteractionsInQueue == null || character.Data.CurrentInteractionsInQueue.Count == 0)
			{
				continue;
			}
			AssetCharacterDataInteraction assetCharacterDataInteraction = character.Data.CurrentInteractionsInQueue[0];
			if (assetCharacterDataInteraction.CurrentActionList != null && assetCharacterDataInteraction.CurrentActionList.Count > assetCharacterDataInteraction.CurrentActionListIndex)
			{
				ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(assetCharacterDataInteraction.ItemInstanceID);
				if (!(itemByInstanceID == null) && itemByInstanceID.CreatorGUID == data.CharacterGUID && assetCharacterDataInteraction.CurrentActionList[assetCharacterDataInteraction.CurrentActionListIndex].ActionSettingGUID == requirement.RecentAction)
				{
					list.AddUnique(character.GUID);
				}
			}
		}
		float item = (float)list.Count / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, list.Count, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(requirement.RecentAction);
		string arg = ((actionByGUID != null) ? actionByGUID.DisplayName : ((requirement.RecentAction == 0L) ? "[ACTION]" : "[NULL]"));
		return $"{requirement.Rule} {requirement.Value} other Characters have performed {arg} on item made by self Character";
	}
}
