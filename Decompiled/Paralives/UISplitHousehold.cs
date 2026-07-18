using System;
using System.Collections.Generic;
using Setting;
using TMPro;
using UnityEngine;

public class UISplitHousehold : UIWindow
{
	[Header("References")]
	public SmallCharacterThumbnailList LeftHouseholdCharacterList;

	public SmallCharacterThumbnailList RightHouseholdCharacterList;

	public TMP_InputField MoneyInputText;

	public TranslatedText LeftHouseholdName;

	public TranslatedText RightHouseholdName;

	public TextMeshProUGUI LeftHouseholdMoney;

	public TextMeshProUGUI RightHouseholdMoney;

	public GameObject InvalidHousehold;

	public TooltipOpenerSimple InvalidHouseholdTooltip;

	private List<ulong> _leftCharacters = new List<ulong>();

	private List<ulong> _rightCharacters = new List<ulong>();

	private float _leftMoney;

	private float _rightMoney;

	public void Init()
	{
		Show();
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		_leftCharacters = currentHousehold.Data.Characters.Copy();
		_leftMoney = currentHousehold.Data.Money;
		_rightMoney = 0f;
		_rightCharacters.Clear();
		LeftHouseholdCharacterList.UpdateCharacters(_leftCharacters);
		RightHouseholdCharacterList.UpdateCharacters(_rightCharacters);
		MoneyInputText.SetTextWithoutNotify("0");
		LeftHouseholdName.Key = currentHousehold.Data.GetHouseholdName();
		LeftHouseholdMoney.text = FormatService.GetMoney(_leftMoney);
		RightHouseholdName.Key = "UISplitHousehold_TheNewHousehold";
		RightHouseholdMoney.text = FormatService.GetMoney(_rightMoney);
		ValidateHouseholds();
	}

	public void MoveCharactersLeftToRight()
	{
		for (int num = LeftHouseholdCharacterList.CurrentItems.Count - 1; num >= 0; num--)
		{
			if (LeftHouseholdCharacterList.CurrentItems[num].IsOn)
			{
				_rightCharacters.Add(_leftCharacters[num]);
				_leftCharacters.RemoveAt(num);
			}
		}
		LeftHouseholdCharacterList.UpdateCharacters(_leftCharacters);
		LeftHouseholdCharacterList.DeselectAllItems();
		RightHouseholdCharacterList.UpdateCharacters(_rightCharacters);
		UpdateHouseholdNames();
		ValidateHouseholds();
	}

	public void MoveCharacterRightToLeft()
	{
		for (int num = RightHouseholdCharacterList.CurrentItems.Count - 1; num >= 0; num--)
		{
			if (RightHouseholdCharacterList.CurrentItems[num].IsOn)
			{
				_leftCharacters.Add(_rightCharacters[num]);
				_rightCharacters.RemoveAt(num);
			}
		}
		LeftHouseholdCharacterList.UpdateCharacters(_leftCharacters);
		RightHouseholdCharacterList.DeselectAllItems();
		RightHouseholdCharacterList.UpdateCharacters(_rightCharacters);
		UpdateHouseholdNames();
		ValidateHouseholds();
	}

	private void UpdateHouseholdNames()
	{
		if (string.IsNullOrEmpty(HouseholdManager.Instance.CurrentHousehold.Data.HouseholdName))
		{
			if (_leftCharacters.Count > 0)
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(_leftCharacters[0]);
				LeftHouseholdName.Key = "The " + ((characterByGUID.Data.LastName != "") ? characterByGUID.Data.LastName : characterByGUID.Data.ShortName) + " Household";
			}
			else
			{
				LeftHouseholdName.Key = "UISplitHousehold_EmptyHousehold";
			}
		}
		if (_rightCharacters.Count > 0)
		{
			AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(_rightCharacters[0]);
			RightHouseholdName.Key = "The " + ((characterByGUID2.Data.LastName != "") ? characterByGUID2.Data.LastName : characterByGUID2.Data.ShortName) + " Household";
		}
		else
		{
			RightHouseholdName.Key = "UISplitHousehold_TheNewHousehold";
		}
	}

	private void ValidateHouseholds()
	{
		LifeStages lifeStages = Settings.Get<LifeStages>();
		List<ulong> list = new List<ulong>();
		LifeStage[] allLifeStages = lifeStages.AllLifeStages;
		foreach (LifeStage lifeStage in allLifeStages)
		{
			if (lifeStage.RequiredToExitCharacterCreation)
			{
				list.Add(lifeStage.GUID);
			}
		}
		bool flag = false;
		foreach (ulong leftCharacter in _leftCharacters)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(leftCharacter);
			LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(characterByGUID);
			if (list.Contains(currentLifeStageOfCharacter.GUID))
			{
				flag = true;
				break;
			}
		}
		bool flag2 = false;
		foreach (ulong rightCharacter in _rightCharacters)
		{
			AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(rightCharacter);
			LifeStage currentLifeStageOfCharacter2 = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(characterByGUID2);
			if (list.Contains(currentLifeStageOfCharacter2.GUID))
			{
				flag2 = true;
				break;
			}
		}
		InvalidHousehold.SetActive(!flag || !flag2);
		InvalidHouseholdTooltip.TranslationKeyOfTextToShow = "UISplitHousehold_InvalidHouseholdTooltip";
	}

	public void SettingInputText()
	{
		float.TryParse(MoneyInputText.text, out var result);
		MoneyInputText.text = Mathf.Abs(result).ToString();
	}

	public void TransferMoney(bool ToLeft)
	{
		float.TryParse(MoneyInputText.text, out var result);
		if (result == 0f)
		{
			return;
		}
		Vector3 vector = PlayerManager.Instance.HybridPlayer1.HybridCamera.UICamera.WorldToScreenPoint(MoneyInputText.GetComponent<RectTransform>().position);
		TranslationItem translationItem = TranslationManager.GetTranslationItem("UISplitHousehold_NotEnoughFundsError");
		if (ToLeft)
		{
			if (result > _leftMoney)
			{
				UI.Get<UIFloatingText>(base.PlayerOwnerIndex).ShowAtScreenPosition(Settings.Get<FloatingText>().ProfileError, translationItem.Value, vector);
				return;
			}
			_leftMoney -= result;
			_rightMoney += result;
		}
		else
		{
			if (result > _rightMoney)
			{
				UI.Get<UIFloatingText>(base.PlayerOwnerIndex).ShowAtScreenPosition(Settings.Get<FloatingText>().ProfileError, translationItem.Value, vector);
				return;
			}
			_rightMoney -= result;
			_leftMoney += result;
		}
		Settings.Get<Audio>().General.AudioMoneyObtain.Play();
		Vector3 vector2 = PlayerManager.Instance.HybridPlayer1.HybridCamera.UICamera.WorldToScreenPoint(LeftHouseholdMoney.GetComponent<RectTransform>().position);
		Vector3 vector3 = PlayerManager.Instance.HybridPlayer1.HybridCamera.UICamera.WorldToScreenPoint(RightHouseholdMoney.GetComponent<RectTransform>().position);
		UI.Get<UIFloatingText>(base.PlayerOwnerIndex).ShowAtScreenPosition(Settings.Get<FloatingText>().ProfileGainMoney, FormatService.GetMoney(result, includePlusSign: true), ToLeft ? vector3 : vector2);
		UI.Get<UIFloatingText>(base.PlayerOwnerIndex).ShowAtScreenPosition(Settings.Get<FloatingText>().ProfileLoseMoney, FormatService.GetMoney(0f - result, includePlusSign: true), ToLeft ? vector2 : vector3);
		MoneyInputText.SetTextWithoutNotify("0");
		LeftHouseholdMoney.text = FormatService.GetMoney(_leftMoney);
		RightHouseholdMoney.text = FormatService.GetMoney(_rightMoney);
	}

	public void Confirm()
	{
		HouseholdManager.Instance.SplitHousehold(base.PlayerOwnerIndex, _rightCharacters, Mathf.RoundToInt(_leftMoney), Mathf.RoundToInt(_rightMoney));
		Hide();
	}
}
