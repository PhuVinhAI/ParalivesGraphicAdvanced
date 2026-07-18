using Setting;

public class ActionCanBePerformedForSkinEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		Skins skins = Settings.Get<Skins>();
		Actions actions = Settings.Get<Actions>();
		Skin skinByGUID = skins.GetSkinByGUID(requirement.InteractionSkin);
		if (skinByGUID == null)
		{
			return false;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		ItemObjectRoot item = GetItem(data, requirement);
		if (item == null)
		{
			return false;
		}
		SkinProperty[] properties = skinByGUID.GetProperties();
		foreach (SkinProperty skinProperty in properties)
		{
			if (skinProperty.Tag != skins.SkinSelectionUIActionStepsPropertyTag)
			{
				continue;
			}
			SkinProperty[] skinnedSteps = skinProperty.SkinnedSteps;
			foreach (SkinProperty skinProperty2 in skinnedSteps)
			{
				ActionUnit actionByGUID = actions.GetActionByGUID(skinProperty2.ActionUnit);
				if (ItemFinderRuleManager.Instance.FindNearestPathableAndFreeItemSlotOfFirstItemFinderActionOnLotPlease(actionByGUID, characterByGUID, skinByGUID.GUID, item.LotPlacedOnGUID).Item1 == ItemFinderRuleManager.NavigateToFirstActionWithItemFinderResult.NoFreeItemFound)
				{
					return false;
				}
			}
		}
		return true;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "not set";
		Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(requirement.InteractionSkin);
		text = ((skinByGUID != null) ? skinByGUID.DisplayName : "null");
		return "Actions for skin [" + text + "] can be performed";
	}
}
