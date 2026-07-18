using System.Linq;

public class UpdateSocialGroupActivity : ParaSystemBase
{
	public override void Update()
	{
		foreach (SocialGroup socialGroup in SavedGameManager.Instance.CurrentSavedGame.Data.SocialGroupData.SocialGroups)
		{
			foreach (SocialGroupInteraction socialGroupInteraction in socialGroup.Interactions)
			{
				if (socialGroupInteraction.CurrentActivity == null)
				{
					continue;
				}
				bool flag = true;
				(ulong, SocialGroupActivity.CharacterState)[] array = socialGroupInteraction.CurrentActivity.CharactersState.ToArray();
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].Item2 != SocialGroupActivity.CharacterState.WaitingAfterActivity)
					{
						flag = false;
					}
				}
				if (!flag)
				{
					continue;
				}
				SocialGroup.SocialGroupCluster socialGroupCluster = socialGroup.Clusters.FirstOrDefault((SocialGroup.SocialGroupCluster x) => x.GUID == socialGroupInteraction.SocialClusterGUID);
				if (socialGroupCluster == null || !socialGroupCluster.CharactersInCluster.All((SocialGroup.SocialGroupCluster.CharacterGuidAndStatus x) => x.Status == SocialGroup.SocialGroupCluster.CharacterStatus.DoingInteraction))
				{
					continue;
				}
				Logger<UpdateSocialGroupActivity>.GetLogger()?.LogSocialGroup(socialGroup, "All characters are waiting after activity, setting characters to done.", "Update", 37, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\CharacterActions\\UpdateSocialGroupActivity.cs");
				foreach (ulong item in socialGroup.CharactersInGroup)
				{
					socialGroupInteraction.CurrentActivity.SetCharacterState(item, SocialGroupActivity.CharacterState.Done);
				}
			}
		}
	}
}
