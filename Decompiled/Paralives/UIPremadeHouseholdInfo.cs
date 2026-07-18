using System.Collections.Generic;
using Setting;
using TMPro;
using UnityEngine;

public class UIPremadeHouseholdInfo : UIWindow
{
	[Header("References")]
	public SmallCharacterThumbnailList CharacterList;

	public TMP_InputField HouseholdNameLabel;

	public TMP_InputField BiographyText;

	public TranslatedText ButtonText;

	public string ToSaveTranslationKey;

	public string ToLoadTranslationKey;

	private bool _toSave;

	private AssetHousehold _household;

	public void Init(AssetHousehold household, bool toSave)
	{
		_household = household;
		_toSave = toSave;
		foreach (ulong character in household.Data.Characters)
		{
			CharacterThumbnailManager.Instance.CreateRequest(character, 0uL, 0uL, 0uL, delegate
			{
				CharacterList.UpdateCharacters(household.Data.Characters);
			}, null, 0uL, 0uL, 0uL, writeOnDisk: true, null, 0uL, 0uL);
		}
		HouseholdNameLabel.text = household.Data.GetHouseholdName();
		BiographyText.text = household.Data.Biography;
		HouseholdNameLabel.interactable = _toSave;
		BiographyText.interactable = _toSave;
		if (toSave)
		{
			ButtonText.Key = ToSaveTranslationKey;
		}
		else
		{
			ButtonText.Key = ToLoadTranslationKey;
		}
		Show();
	}

	public void Confirm()
	{
		Hide();
		UI.Get<UIPremadeHouseholdSelection>(base.PlayerOwnerIndex).Hide();
		if (_toSave)
		{
			if ((AssetHousehold)AssetManager.Instance.GetAsset(HouseholdManager.Instance.CurrentHousehold.PremadeGUID) != null)
			{
				UI.Get<UIPrompt>(base.PlayerOwnerIndex).Show("", "UIPrompt_PremadeOverwriteQuestion", new UIPromptData
				{
					ButtonText = "UIPrompt_PremadeOverwrite",
					CallbackAction = delegate
					{
						HouseholdManager.Instance.OverwritePremadeHousehold(BiographyText.text, HouseholdNameLabel.text);
					}
				}, new UIPromptData
				{
					ButtonText = "UIPrompt_PremadeSaveAsNew",
					CallbackAction = SavePremadeHousehold
				}, new UIPromptData
				{
					ButtonText = "UIPrompt_Cancel"
				});
			}
			else
			{
				SavePremadeHousehold();
			}
			return;
		}
		List<UIPromptData> list = new List<UIPromptData>();
		bool flag = HouseholdManager.Instance.GetCharactersInCurrentHousehold().Count + _household.Data.Characters.Count > Settings.Get<Households>().MaxCharactersInHousehold;
		if (!flag)
		{
			list.Add(new UIPromptData
			{
				ButtonText = "UIPrompt_Merge",
				CallbackAction = delegate
				{
					HouseholdManager.Instance.MergeHousehold(_household);
				}
			});
		}
		list.Add(new UIPromptData
		{
			ButtonText = "UIPrompt_Replace",
			CallbackAction = ConfirmingReplace
		});
		list.Add(new UIPromptData
		{
			ButtonText = "UIPrompt_Cancel",
			IsDefaultSelected = true
		});
		UI.Get<UIPrompt>(base.PlayerOwnerIndex).Show("UIPrompt_MergeHousehold", (!flag) ? "UIPrompt_MergeHouseholdMessage" : "UIPrompt_OnlyReplaceHouseholdMessage", list.ToArray());
	}

	private void SavePremadeHousehold()
	{
		AssetHousehold openToHousehold = HouseholdManager.Instance.SaveNewHouseholdAsPremade(HouseholdManager.Instance.GetCharactersInCurrentHousehold(), BiographyText.text, HouseholdNameLabel.text);
		UI.Get<UIPremadeHouseholdSelection>(base.PlayerOwnerIndex).Init(openToHousehold);
	}

	private void ConfirmingReplace()
	{
		UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowOkCancel("", "UIPrompt_ConfirmReplaceHousehold", delegate
		{
			HouseholdManager.Instance.ReplaceHousehold(base.PlayerOwnerIndex, _household);
		}, defaultIsOK: true, null, 0uL, 0uL);
	}
}
