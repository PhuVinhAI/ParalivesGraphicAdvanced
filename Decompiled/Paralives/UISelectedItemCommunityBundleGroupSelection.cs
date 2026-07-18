using Setting;

public class UISelectedItemCommunityBundleGroupSelection : UISelectedElement
{
	private ItemObjectRoot _currentRoot;

	public UISelectedItemCommunityBundleGroupSelection(ItemObjectRoot currentRoot)
	{
		_currentRoot = currentRoot;
	}

	public override bool HasDelegate()
	{
		return true;
	}

	public override void ElementInteraction(int playerIndex)
	{
		Settings.Get<Audio>().BuildMode.AudioSelectItem.Play();
		UIContextMenuWidget uIContextMenuWidget = UI.Get<UIContextMenuWidget>(playerIndex);
		CommunityBundleGroup[] communityBundleGroups = Settings.Get<Collectibles>().CommunityBundleGroups;
		UIContextMenuItemData[] array = new UIContextMenuItemData[communityBundleGroups.Length];
		for (int i = 0; i < array.Length; i++)
		{
			CommunityBundleGroup communityBundleGroup = communityBundleGroups[i];
			array[i] = new UIContextMenuItemData
			{
				ItemName = communityBundleGroup.DisplayName,
				IsOn = (_currentRoot.CommunityBundleGroupGUID == communityBundleGroup.GUID),
				ClickAction = delegate
				{
					OnCommunityBundleGroupChange(communityBundleGroup.GUID);
				}
			};
		}
		uIContextMenuWidget.Show(ButtonRect, array);
	}

	private void OnCommunityBundleGroupChange(ulong communityBundleGroup)
	{
		_currentRoot.CommunityBundleGroupGUID = communityBundleGroup;
	}
}
