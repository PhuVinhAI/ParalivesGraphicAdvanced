using System.Linq;
using Setting;
using UnityEngine;

public class UICharacterCreatorDecalPositions : UIListItemBase
{
	[Header("References")]
	public RectTransform RectTransform;

	public UIList ListSections;

	public CanvasGroup Canvas;

	private int _playerIndex = -1;

	public ulong SelectedDecalSection { get; private set; }

	public void Init(int playerIndex, ulong characterModelGUID, ulong selectedSection = 0uL)
	{
		SelectedDecalSection = selectedSection;
		_playerIndex = playerIndex;
		EquipmentDecalSections[] decalSections = Settings.Get<Decals>().DecalSections;
		foreach (EquipmentDecalSections decalSection in decalSections)
		{
			if (decalSection.CharacterModelGUID == characterModelGUID)
			{
				UICharacterCreatorDecalPositionsListItem newItem = ListSections.CreateItem<UICharacterCreatorDecalPositionsListItem>();
				newItem.Icon.sprite = AssetManager.Instance.GetSprite(decalSection.CategoryIconGUID);
				newItem.DecalGUID = decalSection.GUID;
				newItem.ButtonClick.AddListener(delegate
				{
					ChangeDecalSection(decalSection.GUID);
					newItem.IsOn = true;
				});
				if (decalSection.GUID == SelectedDecalSection || SelectedDecalSection == 0L)
				{
					SelectedDecalSection = decalSection.GUID;
					SetToggles(SelectedDecalSection);
				}
			}
		}
	}

	public override void OnDeactivateForPool()
	{
		base.OnDeactivateForPool();
		ListSections.DeactivateAndPoolAllItems();
		SelectedDecalSection = 0uL;
	}

	private void SetToggles(ulong currentDecalGUID)
	{
		foreach (UIListItemBase currentItem in ListSections.CurrentItems)
		{
			currentItem.SetIsOnNoCallback(((UICharacterCreatorDecalPositionsListItem)currentItem).DecalGUID == currentDecalGUID);
		}
	}

	private void Update()
	{
		UIDecalPlacement orNull = UI.GetOrNull<UIDecalPlacement>(_playerIndex);
		if (orNull != null && orNull.IsVisible)
		{
			Canvas.alpha = 0f;
		}
		else
		{
			Canvas.alpha = 1f;
		}
	}

	public void ChangeDecalSection(ulong sectionGUID)
	{
		int item = ListSections.CurrentItems.Select((UIListItemBase item2, int index) => (item: item2, index: index)).First(((UIListItemBase item, int index) x) => ((UICharacterCreatorDecalPositionsListItem)x.item).DecalGUID == sectionGUID).index;
		Settings.Get<Audio>().CharacterCreator.AudioDecalZoneSelect.Play(new AudioUserActionData
		{
			Float = (float)item / (float)ListSections.CurrentItems.Count
		});
		SelectedDecalSection = sectionGUID;
		UIDecalPlacement orNull = UI.GetOrNull<UIDecalPlacement>(_playerIndex);
		if (orNull != null && orNull.IsVisible)
		{
			orNull.Hide();
		}
	}
}
