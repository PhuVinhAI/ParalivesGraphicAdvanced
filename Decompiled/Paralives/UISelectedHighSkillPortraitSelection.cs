using Setting;

public class UISelectedHighSkillPortraitSelection : UISelectedElement
{
	private ItemObjectRoot _currentRoot;

	public UISelectedHighSkillPortraitSelection(ItemObjectRoot currentRoot)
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
		Skill[] allSkills = Settings.Get<Skills>().AllSkills;
		UIContextMenuItemData[] array = new UIContextMenuItemData[allSkills.Length + 1];
		array[0] = new UIContextMenuItemData
		{
			ItemName = "None",
			IsOn = (_currentRoot.HighestSkillPortrait == 0),
			ClickAction = delegate
			{
				OnHighestSkillPortraitChanged(0uL);
			}
		};
		for (int num = 0; num < allSkills.Length; num++)
		{
			Skill skill = allSkills[num];
			array[num + 1] = new UIContextMenuItemData
			{
				ItemName = skill.DisplayName,
				IsOn = (_currentRoot.HighestSkillPortrait == skill.GUID),
				ClickAction = delegate
				{
					OnHighestSkillPortraitChanged(skill.GUID);
				}
			};
		}
		uIContextMenuWidget.Show(ButtonRect, array);
	}

	private void OnHighestSkillPortraitChanged(ulong skillGUID)
	{
		_currentRoot.HighestSkillPortrait = skillGUID;
		foreach (ItemObjectPicture child in _currentRoot.GetChildren<ItemObjectPicture>())
		{
			ItemManager.Instance.DirtyPictures.Add(child);
		}
	}
}
