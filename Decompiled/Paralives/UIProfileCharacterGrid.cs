using Setting;

public class UIProfileCharacterGrid : UIListItemBase
{
	public UIList UIList;

	public void Refresh(AssetCharacter assetCharacter, (ulong characterGUID, ulong labelGUID)[] charactersInRelationshipWith)
	{
		int index = 0;
		RelationshipLabels relationshipLabels = Settings.Get<RelationshipLabels>();
		for (int i = 0; i < charactersInRelationshipWith.Length; i++)
		{
			(ulong, ulong) tuple = charactersInRelationshipWith[i];
			AssetCharacter character = AssetManager.Instance.GetCharacter(tuple.Item1);
			if (character != null)
			{
				RelationshipLabel labelByGUID = relationshipLabels.GetLabelByGUID(tuple.Item2);
				if (labelByGUID != null)
				{
					string displayName = labelByGUID.DisplayName;
					UIList.GetOrReplaceItemAtIndex<UIProfileCharacterGridItem>(index++).Refresh(character, displayName);
				}
			}
		}
		UIList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
	}
}
