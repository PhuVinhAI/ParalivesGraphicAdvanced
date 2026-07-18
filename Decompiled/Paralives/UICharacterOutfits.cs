using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UICharacterOutfits : UIWindow
{
	public UIList OutfitTypeList;

	public UIList OutfitOptionsList;

	public UICharacterCreator UICharacterCreator;

	public GameObject AddButton;

	public Sprite EmptyImage;

	public RectTransform OutfitContainer;

	public RectTransform OutfitOptionsContainer;

	public AssetCharacter CurrentCharacter;

	public Dictionary<ulong, Sprite> ThumbnailReferences = new Dictionary<ulong, Sprite>();

	private int _waitForFrames;

	public ulong CurrentOutfit { get; set; }

	public ulong CurrentOutfitType { get; set; }

	public bool ShowOptions { get; set; }

	public bool InCharacterCreator { get; set; }

	private void Update()
	{
		if (_waitForFrames > 0)
		{
			_waitForFrames--;
		}
	}

	public void Show(ulong characterGUID)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(characterGUID);
		InCharacterCreator = UICharacterCreator != null;
		if (CurrentCharacter == null || CurrentCharacter != characterByGUID)
		{
			DestroyThumbnailReferences();
		}
		CurrentCharacter = characterByGUID;
		base.Show();
		RefreshUI();
	}

	public void ResetUI(AssetCharacter character)
	{
		CurrentCharacter = character;
		DestroyThumbnailReferences();
		RefreshUI();
	}

	private void DestroyThumbnailReferences()
	{
		foreach (KeyValuePair<ulong, Sprite> thumbnailReference in ThumbnailReferences)
		{
			Sprite value = thumbnailReference.Value;
			if (value != null)
			{
				if (value.texture != null)
				{
					Object.Destroy(value.texture);
				}
				Object.Destroy(value);
			}
		}
		ThumbnailReferences.Clear();
		foreach (UICharacterOutfitOptions currentItem in OutfitOptionsList.CurrentItems)
		{
			currentItem.OutfitThumbnail.sprite = EmptyImage;
		}
	}

	public void RefreshUI()
	{
		if (InCharacterCreator)
		{
			OutfitContainer.gameObject.SetActive(ShowOptions);
		}
		AssetCharacter currentCharacter = CurrentCharacter;
		CharacterOutfits characterOutfits = Settings.Get<CharacterOutfits>();
		CharacterRequirements characterRequirements = Settings.Get<CharacterRequirements>();
		SaveDataCharacterOutfit currentOutfit = OutfitManager.Instance.GetCurrentOutfit(currentCharacter);
		CurrentOutfit = currentOutfit.GUID;
		int index = 0;
		if (!InCharacterCreator)
		{
			UICharacterOutfitType itemAtIndex = OutfitTypeList.GetItemAtIndex<UICharacterOutfitType>(index++);
			itemAtIndex.Init(currentCharacter, null, CurrentOutfitType == 0, characterOutfits.AllOutfitsIcon);
			itemAtIndex.OutfitTypeLabelTooltip.TranslationKeyOfTextToShow = "OutfitType_All";
		}
		else
		{
			if (currentOutfit != null)
			{
				CurrentOutfit = currentOutfit.GUID;
				CurrentOutfitType = currentOutfit.OutfitType;
			}
			if (CurrentOutfitType == 0L)
			{
				CurrentOutfitType = characterOutfits.DefaultOutfitType;
			}
		}
		OutfitType[] outfitTypes = characterOutfits.OutfitTypes;
		foreach (OutfitType outfitType in outfitTypes)
		{
			CharacterRequirement characterRequirementByGUID = characterRequirements.GetCharacterRequirementByGUID(outfitType.CharacterRequirement);
			if (outfitType.CharacterRequirement == 0L || (characterRequirementByGUID != null && ContextEvaluationManager.Instance.Evaluate(characterRequirementByGUID.ContextRequirements, new ContextData
			{
				CharacterGUID = currentCharacter.GUID
			})))
			{
				if (CurrentOutfitType == 0L)
				{
					CheckCharacterOutfitTypes(currentCharacter, outfitType.GUID);
				}
				OutfitTypeList.GetItemAtIndex<UICharacterOutfitType>(index++).Init(currentCharacter, outfitType, CurrentOutfitType == outfitType.GUID, outfitType.Icon);
			}
		}
		OutfitTypeList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
	}

	public void SelectedOutfitType(ulong outfitTypeGUID)
	{
		if (InCharacterCreator)
		{
			if (CurrentOutfitType == outfitTypeGUID || _waitForFrames > 0)
			{
				return;
			}
			LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(CurrentCharacter);
			OutfitLifeStage outfitLigeStageByLifeStage = Settings.Get<CharacterOutfits>().GetOutfitLigeStageByLifeStage(currentLifeStageOfCharacter.GUID);
			ulong firstOutfitOfType = OutfitManager.Instance.GetFirstOutfitOfType(CurrentCharacter, outfitLigeStageByLifeStage.GUID, outfitTypeGUID);
			SelectedOutfit(firstOutfitOfType);
		}
		else if (CurrentOutfitType == outfitTypeGUID)
		{
			return;
		}
		CurrentOutfitType = outfitTypeGUID;
		Settings.Get<Audio>().CharacterCreator.AudioOutfitCategory.Play();
		RefreshUI();
	}

	public void SelectedOutfit(ulong outfitGUID)
	{
		if (CurrentOutfit != outfitGUID && _waitForFrames <= 0)
		{
			OutfitManager.Instance.ChangeCurrentOutfit(CurrentCharacter, outfitGUID);
			_waitForFrames = 25;
			if (InCharacterCreator)
			{
				UndoRedoManager.Instance.ClearStack(UICharacterCreator.PlayerOwnerIndex);
			}
			RefreshUI();
			Settings.Get<Audio>().CharacterCreator.AudioOutfitSelect.Play();
		}
	}

	public void OpenLimitedCharacterCreator()
	{
		UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(base.PlayerOwnerIndex);
		PlayerManager.Instance.Players[base.PlayerOwnerIndex].LimitedCharacterCreatorAccess = Settings.Get<CharacterCreatorAccess>().LimitedAccessForOutfits;
		uITransitionFade.ActionFadedIn = delegate
		{
			PlayerSelectionManager.SwitchCharacterInEditon(base.PlayerOwnerIndex, CurrentCharacter.GUID);
		};
		uITransitionFade.Show();
		Hide();
	}

	private void CheckCharacterOutfitTypes(AssetCharacter character, ulong outfitType)
	{
		CharacterOutfits characterOutfits = Settings.Get<CharacterOutfits>();
		SaveDataCharacterModel currentCharacterModel = CurrentCharacter.GetCurrentCharacterModel();
		LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(CurrentCharacter);
		OutfitLifeStage outfitLigeStageByLifeStage = characterOutfits.GetOutfitLigeStageByLifeStage(currentLifeStageOfCharacter.GUID);
		foreach (SaveDataCharacterOutfit outfit in currentCharacterModel.Outfits)
		{
			if (outfit.OutfitType == outfitType)
			{
				return;
			}
		}
		OutfitManager.Instance.GetFirstOutfitOfType(character, outfitLigeStageByLifeStage.GUID, outfitType);
	}

	public void RefreshCurrentOutfitUI()
	{
		foreach (UICharacterOutfitOptions currentItem in OutfitOptionsList.CurrentItems)
		{
			if (currentItem.OutfitGUID == CurrentOutfit)
			{
				currentItem.UpdateThumbnail();
			}
		}
	}

	public void AddOutfit()
	{
		if (_waitForFrames <= 0)
		{
			LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(CurrentCharacter);
			OutfitLifeStage outfitLigeStageByLifeStage = Settings.Get<CharacterOutfits>().GetOutfitLigeStageByLifeStage(currentLifeStageOfCharacter.GUID);
			ulong outfitGUID = OutfitManager.Instance.AddOutfitOfType(CurrentCharacter, outfitLigeStageByLifeStage.GUID, CurrentOutfitType);
			SelectedOutfit(outfitGUID);
		}
	}

	public void RemoveOutfit(UICharacterOutfitOptions option)
	{
		if (_waitForFrames <= 0)
		{
			OutfitOptionsList.DeactivateAndPoolItemAtIndex(option.Index);
			OutfitManager.Instance.RemoveOutfitOfType(CurrentCharacter, option.OutfitGUID);
			if (CurrentOutfit == option.OutfitGUID)
			{
				UICharacterOutfitOptions itemAtIndex = OutfitOptionsList.GetItemAtIndex<UICharacterOutfitOptions>(0);
				SelectedOutfit(itemAtIndex.OutfitGUID);
			}
			Sprite sprite = ThumbnailReferences[option.OutfitGUID];
			ThumbnailReferences.Remove(option.OutfitGUID);
			if (sprite.texture != null)
			{
				Object.Destroy(sprite.texture);
			}
			Object.Destroy(sprite);
			RefreshUI();
		}
	}

	public void RandomizeOutfit()
	{
		SaveDataCharacterOutfit outfit = OutfitManager.Instance.GetOutfit(CurrentCharacter, CurrentOutfit);
		SaveDataCharacterOutfit randomOutfitOfTypeFromPremadeOutfits = OutfitManager.Instance.GetRandomOutfitOfTypeFromPremadeOutfits(CurrentCharacter, outfit.OutfitLifeStage, outfit.OutfitType, outfit.GUID);
		if (randomOutfitOfTypeFromPremadeOutfits != null)
		{
			OutfitManager.Instance.PurgeEquipmentsOfIgnoreByOutfitType(outfit.Equipments, randomOutfitOfTypeFromPremadeOutfits);
			OutfitManager.Instance.ChangeCurrentOutfit(CurrentCharacter, CurrentOutfit);
			RefreshCurrentOutfitUI();
		}
	}

	private void RebuildLayout()
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(OutfitOptionsContainer);
		LayoutRebuilder.ForceRebuildLayoutImmediate(OutfitContainer);
	}
}
