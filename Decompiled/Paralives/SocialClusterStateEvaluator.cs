public class SocialClusterStateEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		SocialGroup.ClusterStatus socialClusterStatus = requirement.SocialClusterStatus;
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID == null)
		{
			return false;
		}
		foreach (SocialGroup.SocialGroupCluster cluster in socialGroupByGUID.Clusters)
		{
			if (cluster.CurrentStatus == socialClusterStatus)
			{
				return true;
			}
		}
		return false;
	}
}
