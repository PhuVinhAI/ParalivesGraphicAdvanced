using Setting;

public class UISelectedItemSpawnerGroupSelection : UISelectedElement
{
	private ItemObjectRoot _currentRoot;

	public UISelectedItemSpawnerGroupSelection(ItemObjectRoot currentRoot)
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
		ItemSpawnerGroup[] allItemSpawnerGroups = Settings.Get<ItemSpawnerGroups>().AllItemSpawnerGroups;
		UIContextMenuItemData[] array = new UIContextMenuItemData[allItemSpawnerGroups.Length];
		for (int i = 0; i < array.Length; i++)
		{
			ItemSpawnerGroup spawnerGroup = allItemSpawnerGroups[i];
			array[i] = new UIContextMenuItemData
			{
				ItemName = spawnerGroup.DisplayName,
				IsOn = (_currentRoot.ItemSpawnerGroupGUID == spawnerGroup.GUID),
				ClickAction = delegate
				{
					OnSpawnerGroupChange(spawnerGroup.GUID);
				}
			};
		}
		uIContextMenuWidget.Show(ButtonRect, array);
	}

	private void OnSpawnerGroupChange(ulong spawnerGroup)
	{
		_currentRoot.ItemSpawnerGroupGUID = spawnerGroup;
	}
}
