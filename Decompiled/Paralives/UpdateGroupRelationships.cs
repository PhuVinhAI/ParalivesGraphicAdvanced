public class UpdateGroupRelationships : ParaSystemBase
{
	public override void Update()
	{
		foreach (SocialGroup socialGroup in SavedGameManager.Instance.CurrentSavedGame.Data.SocialGroupData.SocialGroups)
		{
			if (socialGroup.CreatedRelationships)
			{
				continue;
			}
			for (int i = 0; i < socialGroup.CharactersInGroup.Count - 1; i++)
			{
				for (int j = i + 1; j < socialGroup.CharactersInGroup.Count; j++)
				{
					if (RelationshipManager.Instance.GetRelationshipBetweenCharacters(socialGroup.CharactersInGroup[i], socialGroup.CharactersInGroup[j]) == null)
					{
						RelationshipManager.Instance.CreateNewRelationship(socialGroup.CharactersInGroup[i], socialGroup.CharactersInGroup[j]);
					}
				}
			}
			socialGroup.CreatedRelationships = true;
			socialGroup.TimestampCreated = ParaTime.TotalMinutes;
		}
	}
}
