using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UICharacterOutfitType : UIListItemBase
{
	public UICharacterOutfits UICharacterOutfits;

	public GameObject ShowOptionsButton;

	public TooltipOpenerSimple OutfitTypeLabelTooltip;

	public Image Icon;

	public Image IconShadow;

	private OutfitType _outfitType;

	private AssetCharacter _currentCharacter;

	public void Init(AssetCharacter character, OutfitType outfitType, bool isOn, ulong iconGUID)
	{
		_currentCharacter = character;
		_outfitType = outfitType;
		RefreshList();
		base.IsOn = isOn;
		Sprite sprite = AssetManager.Instance.GetSprite(iconGUID);
		Icon.sprite = sprite;
		IconShadow.sprite = sprite;
		if (outfitType != null)
		{
			OutfitTypeLabelTooltip.TranslationKeyOfTextToShow = "OutfitType_" + outfitType.DisplayName;
			if (ShowOptionsButton != null)
			{
				ShowOptionsButton.SetActive(isOn);
			}
		}
	}

	public void RefreshList()
	{
		if ((_outfitType == null && UICharacterOutfits.CurrentOutfitType != 0L) || (_outfitType != null && UICharacterOutfits.CurrentOutfitType != _outfitType.GUID))
		{
			return;
		}
		CharacterOutfits characterOutfits = Settings.Get<CharacterOutfits>();
		SaveDataCharacterModel currentCharacterModel = _currentCharacter.GetCurrentCharacterModel();
		LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(_currentCharacter);
		OutfitLifeStage outfitLigeStageByLifeStage = characterOutfits.GetOutfitLigeStageByLifeStage(currentLifeStageOfCharacter.GUID);
		int num = 0;
		Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>();
		foreach (SaveDataCharacterOutfit outfit in currentCharacterModel.Outfits)
		{
			if (outfitLigeStageByLifeStage.GUID == outfit.OutfitLifeStage && (_outfitType == null || ((outfit.OutfitType != 0L || _outfitType.GUID == characterOutfits.DefaultOutfitType) && (outfit.OutfitType == 0L || outfit.OutfitType == _outfitType.GUID))))
			{
				ulong num2 = outfit.OutfitType;
				if (outfit.OutfitType == 0L)
				{
					num2 = characterOutfits.DefaultOutfitType;
				}
				if (dictionary.ContainsKey(num2))
				{
					dictionary[num2]++;
				}
				else
				{
					dictionary.Add(num2, 1);
				}
				OutfitType outfitTypeByGUID = characterOutfits.GetOutfitTypeByGUID(num2);
				string tooltipText = TranslationManager.Get("OutfitType_" + outfitTypeByGUID.DisplayName) + " " + dictionary[num2];
				UICharacterOutfits.OutfitOptionsList.GetItemAtIndex<UICharacterOutfitOptions>(num++).Init(outfit.GUID, tooltipText, num, outfit.GUID == UICharacterOutfits.CurrentOutfit);
			}
		}
		if (UICharacterOutfits.InCharacterCreator)
		{
			UICharacterOutfits.AddButton.transform.SetAsLastSibling();
			UICharacterOutfitOptions itemAtIndex = UICharacterOutfits.OutfitOptionsList.GetItemAtIndex<UICharacterOutfitOptions>(0);
			itemAtIndex.DeleteButtonAnimation.enabled = num > 1;
			itemAtIndex.DeleteButtonAnimation.Target.SetActive(value: false);
		}
		UICharacterOutfits.OutfitOptionsList.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
	}

	protected override void OnClick()
	{
		UICharacterOutfits.SelectedOutfitType((_outfitType != null) ? _outfitType.GUID : 0);
	}

	public void ToggleShowOptions()
	{
		UICharacterOutfits.ShowOptions = !UICharacterOutfits.ShowOptions;
		UICharacterOutfits.RefreshUI();
		if (UICharacterOutfits.ShowOptions)
		{
			UICharacterOutfits.RefreshCurrentOutfitUI();
		}
	}
}
