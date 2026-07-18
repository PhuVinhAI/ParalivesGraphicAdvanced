public class CharacterIsUsingDoorEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return false;
		}
		if (characterByGUID.Data.PathfindingData == null)
		{
			return false;
		}
		return characterByGUID.Data.PathfindingData.CurrentPathLink.NavMeshLinkType == NavMeshLinkType.Door;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Character is using door";
	}
}
