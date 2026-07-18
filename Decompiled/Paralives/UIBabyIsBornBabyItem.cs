using Setting;
using TMPro;
using UnityEngine;

public class UIBabyIsBornBabyItem : UIListItemBase
{
	[Header("References")]
	public TranslatedText GenderHeader;

	[Header("Baby")]
	public TMP_InputField InputFieldBabyFirstName;

	public CharacterThumbnail BabyThumbnail;

	[Header("Pregnant parent")]
	public ParaToggle UsePregnantParentLastName;

	public TextMeshProUGUI PregnantParentLastName;

	public CharacterThumbnail PregnantParentThumbnail;

	[Header("Other parent")]
	public ParaToggle UseOtherParentLastName;

	public TextMeshProUGUI OtherParentLastName;

	public CharacterThumbnail OtherParentThumbnail;

	[Header("Different last name")]
	public ParaToggle UseDifferentLastName;

	public TMP_InputField DifferentLastName;

	private int _lastNameUsage;

	private AssetCharacter _baby;

	private bool _refreshedCharacterThumbnail;

	public void Refresh(AssetCharacter characterAsset, AssetCharacter pregnantCharacter, ulong otherParent)
	{
		_baby = characterAsset;
		InputFieldBabyFirstName.text = characterAsset.Data.FirstName;
		Gender genderByGUID = Settings.Get<Genders>().GetGenderByGUID(characterAsset.Data.Gender);
		GenderHeader.Key = "UIBabyIsBorn_" + genderByGUID.DisplayName;
		UsePregnantParentLastName.SetIsOnNoCallback(value: true);
		if (pregnantCharacter.Data.LastName == "")
		{
			UseDifferentLastName.SetIsOnNoCallback(value: true);
			UsePregnantParentLastName.gameObject.SetActive(value: false);
		}
		else
		{
			UsePregnantParentLastName.gameObject.SetActive(value: true);
			PregnantParentLastName.text = pregnantCharacter.Data.LastName;
			PregnantParentThumbnail.InitCharacter(pregnantCharacter);
		}
		if (otherParent != 0L && otherParent != pregnantCharacter.GUID)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(otherParent);
			if (character.Data.LastName == "")
			{
				UseOtherParentLastName.gameObject.SetActive(value: false);
			}
			else
			{
				UseOtherParentLastName.gameObject.SetActive(value: true);
				OtherParentThumbnail.InitCharacter(character);
				OtherParentLastName.text = character.Data.LastName;
			}
		}
		else
		{
			UseOtherParentLastName.gameObject.SetActive(value: false);
		}
		_refreshedCharacterThumbnail = false;
		if (characterAsset.Data.FirstName == "")
		{
			RandomizeFirstName();
		}
	}

	public void UpdateBabyThumbnailAndName()
	{
		if (!_refreshedCharacterThumbnail && _baby.Visual.Data.MeshStatus == CharacterVisualComponentUpdateStatus.Idle && !_baby.Visual.Data.IsMeshCompositionDirty)
		{
			_refreshedCharacterThumbnail = true;
			CharacterThumbnailManager.Instance.CreateRequest(_baby.GUID, 0uL, 0uL, 0uL, OnThumbnailCreated, null, 0uL, 0uL, 0uL, writeOnDisk: true, null, 0uL, 0uL);
		}
		if (UsePregnantParentLastName.IsOn)
		{
			_lastNameUsage = 0;
		}
		if (UseOtherParentLastName.IsOn)
		{
			_lastNameUsage = 1;
		}
		if (UseDifferentLastName.IsOn)
		{
			_lastNameUsage = 2;
		}
		DifferentLastName.interactable = _lastNameUsage == 2;
	}

	private void OnThumbnailCreated(ulong characterAssetGUID, ulong equipmentGUID, ulong presetGUID, Color[] colors, Texture2D texture)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(characterAssetGUID);
		characterByGUID.ResetThumbnail();
		characterByGUID.SaveThumbnailTexture(texture);
		characterByGUID.IsSaveDirty = true;
		BabyThumbnail.InitCharacter(characterByGUID);
		BabyThumbnail.ChangeBackgroundColor = false;
		BabyThumbnail.BackgroundImage.color = Settings.Get<Genders>().GetGenderByGUID(_baby.Data.Gender).NewBabyColor;
	}

	public void Confirm()
	{
		_baby.Data.FirstName = InputFieldBabyFirstName.text;
		if (_lastNameUsage == 0)
		{
			_baby.Data.LastName = PregnantParentLastName.text;
		}
		if (_lastNameUsage == 1)
		{
			_baby.Data.LastName = OtherParentLastName.text;
		}
		if (_lastNameUsage == 2)
		{
			_baby.Data.LastName = DifferentLastName.text;
		}
	}

	public bool IsNameValid()
	{
		if (InputFieldBabyFirstName.text.Length > 0)
		{
			if (_lastNameUsage >= 2)
			{
				return DifferentLastName.text.Length > 0;
			}
			return true;
		}
		return false;
	}

	public void RandomizeFirstName()
	{
		CharacterName randomCharacterName = CharacterManager.Instance.GetRandomCharacterName(_baby, useGender: true, canUseCopyrighted: true);
		InputFieldBabyFirstName.text = randomCharacterName.FirstName;
	}

	public void RandomizeLastName()
	{
		CharacterName randomCharacterName = CharacterManager.Instance.GetRandomCharacterName(_baby, useGender: false, canUseCopyrighted: true);
		DifferentLastName.text = randomCharacterName.LastName;
	}

	public void OnChangeLastNameType(int usage)
	{
		_lastNameUsage = usage;
	}
}
