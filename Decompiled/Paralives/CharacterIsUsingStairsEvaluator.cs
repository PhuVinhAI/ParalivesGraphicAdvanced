public class CharacterIsUsingStairsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		if (characterByGUID.Data.PathfindingData == null || characterByGUID.Data.PathfindingData.CurrentPathLink == null)
		{
			return false;
		}
		return characterByGUID.Data.PathfindingData.CurrentPathLink.NavMeshLinkType == NavMeshLinkType.Stairs;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Character is using stairs";
	}
}
