using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonSelectCharacter : ParaButton
{
	public GameObject PanelSelectACharacter;

	public Image ImageCharacter;

	private ulong _lastCharacterGUID = 1uL;

	private ulong[] _currentCharacterGUIDsInSelectionMenu;

	public ulong CharacterGUID { get; set; }

	public List<ulong> CharactersToExclude { get; private set; } = new List<ulong>();

	protected override void OnClick()
	{
		base.OnClick();
		UIWindow componentInParent = GetComponentInParent<UIWindow>();
		UIGenericImageSelection uIGenericImageSelection = UI.Get<UIGenericImageSelection>((componentInParent == null) ? (-1) : componentInParent.PlayerOwnerIndex);
		List<ulong> list = new List<ulong>();
		List<UIGenericImageSelectionItemData> list2 = new List<UIGenericImageSelectionItemData>();
		int selectedImageIndex = -1;
		foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(character);
			if (characterByGUID != null && !characterByGUID.Data.IsDead && !characterByGUID.IsDummy && !CharactersToExclude.Contains(character))
			{
				if (character == CharacterGUID)
				{
					selectedImageIndex = list.Count;
				}
				list.Add(character);
				list2.Add(new UIGenericImageSelectionItemData
				{
					Sprite = characterByGUID.ThumbnailSprite,
					Name = characterByGUID.Data.ShortName,
					GUID = characterByGUID.GUID
				});
			}
		}
		_currentCharacterGUIDsInSelectionMenu = list.ToArray();
		uIGenericImageSelection.Show("UIPrompt_ChooseYourCharacter", list2.ToArray(), GetComponent<RectTransform>(), OnUserSelectedCharacter, hideOnSelect: true, selectedImageIndex, useAutoRectTransformPlacement: true, 0uL, 0uL);
	}

	private void OnUserSelectedCharacter(UIGenericImageSelectionItemData item)
	{
		CharacterGUID = item.GUID;
	}

	private void Update()
	{
		if (CharacterGUID != _lastCharacterGUID)
		{
			PanelSelectACharacter.SetActive(CharacterGUID == 0);
			ImageCharacter.gameObject.SetActive(CharacterGUID != 0);
			if (ImageCharacter.gameObject.activeInHierarchy)
			{
				Sprite thumbnailSprite = AssetManager.Instance.GetCharacter(CharacterGUID).ThumbnailSprite;
				ImageCharacter.sprite = thumbnailSprite;
			}
		}
	}

	public void SetCharactersToExclude(params ulong[] characterGUIDs)
	{
		CharactersToExclude.Clear();
		foreach (ulong item in characterGUIDs)
		{
			CharactersToExclude.Add(item);
		}
	}
}
