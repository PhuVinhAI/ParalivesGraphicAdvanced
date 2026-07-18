public class SocialClusterCharacterStateEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		SocialGroup.SocialGroupCluster.CharacterStatus socialClusterCharacterStatus = requirement.SocialClusterCharacterStatus;
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (character == null || socialGroupByGUID == null)
		{
			return false;
		}
		foreach (SocialGroup.SocialGroupCluster cluster in socialGroupByGUID.Clusters)
		{
			if (cluster.TryGetCharacterStatus(data.CharacterGUID, out var status) && status == socialClusterCharacterStatus)
			{
				return true;
			}
		}
		return false;
	}
}
