using System.Collections.Generic;
using System.Linq;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIGenericSkinChoices : UIWindow
{
	[Header("Skin Choice Panel")]
	public UIList SkinChoices;

	public TranslatedText Title;

	[Header("Side Panel")]
	public GameObject SidePanel;

	public Image SelectedImage;

	public TranslatedText SelectedName;

	public UIList ListSkinSelection;

	public GameObject SuccessChanceContainer;

	public Image SuccessChanceContainerBackground;

	public TextMeshProUGUI SuccessChanceLabel;

	public TooltipOpenerNumericBreakdown SuccessChanceBreakdown;

	private UserSelectedSkin _callback;

	private ulong _selectedSkinType;

	private ulong _selectedSkin;

	private List<ulong> _selectedCharactersGUID = new List<ulong>();

	private ulong _selectedGroupSkinGUID;

	private List<AssetCharacter> _selectedCharacters = new List<AssetCharacter>();

	private bool _shouldDestroyTexture;

	public ulong CurrentItemLot { get; set; }

	public void Init(ulong skinType, UserSelectedSkin callback, List<ulong> selectedCharacterGUID, ulong lotGUID)
	{
		CurrentItemLot = lotGUID;
		_selectedGroupSkinGUID = 0uL;
		_selectedCharactersGUID = selectedCharacterGUID;
		_selectedCharacters.Clear();
		foreach (ulong item in selectedCharacterGUID)
		{
			_selectedCharacters.Add(CharacterManager.Instance.GetCharacterByGUID(item));
		}
		_selectedSkinType = skinType;
		_selectedGroupSkinGUID = 0uL;
		_selectedSkin = 0uL;
		SidePanel.SetActive(value: false);
		_callback = callback;
		Skins skins = Settings.Get<Skins>();
		SkinType skinTypeByGUID = skins.GetSkinTypeByGUID(_selectedSkinType);
		UpdateSkinsList(skins, skinTypeByGUID);
		Update();
	}

	private void Update()
	{
		if (base.IsVisible)
		{
			if (base.PlayerOwner.Player.SelectedCharactersGUID.Count != _selectedCharactersGUID.Count || base.PlayerOwner.Player.SelectedCharactersGUID.Except(_selectedCharactersGUID).Count() > 0 || _selectedCharactersGUID.Except(base.PlayerOwner.Player.SelectedCharactersGUID).Count() > 0)
			{
				Back();
				return;
			}
			Skins skins = Settings.Get<Skins>();
			SkinType skinTypeByGUID = skins.GetSkinTypeByGUID(_selectedSkinType);
			UpdateSkinDetails(skins, skinTypeByGUID);
			UpdateGroupPropertyDetails(skins, skinTypeByGUID);
		}
	}

	private void UpdateSkinsList(Skins setting, SkinType skinTypeData)
	{
		Title.Key = TranslationManager.GetKeyOfTranslationItemByGUID(skinTypeData.TitleLabel);
		int num = 0;
		var (list, list2) = GetFilteredSkins(setting);
		SortSkins(setting, skinTypeData, list);
		List<ulong> list3 = new List<ulong>();
		foreach (Skin item in list)
		{
			string label = "";
			ulong thumbnailGUID = 0uL;
			SkinProperty skinProperty = null;
			SkinProperty skinProperty2 = null;
			ulong groupPropertyGUID = 0uL;
			if (skinTypeData.GroupByProperty != 0L)
			{
				SkinProperty property = item.GetProperty(skinTypeData.GroupByProperty);
				if (property == null || list3.Contains(property.SkinReference))
				{
					continue;
				}
				list3.Add(property.SkinReference);
				Skin skinByGUID = setting.GetSkinByGUID(property.SkinReference);
				skinProperty = skinByGUID.GetProperty(setting.SkinSelectionUITitlePropertyTag);
				skinProperty2 = skinByGUID.GetProperty(setting.SkinSelectionUIThumbnailPropertyTag);
				groupPropertyGUID = property.SkinReference;
			}
			else
			{
				if (!item.IsVisibleInSkinSelectionMenu)
				{
					continue;
				}
				skinProperty = item.GetProperty(setting.SkinSelectionUITitlePropertyTag);
				skinProperty2 = item.GetProperty(setting.SkinSelectionUIThumbnailPropertyTag);
			}
			UIGenericSkinChoice itemAtIndex = SkinChoices.GetItemAtIndex<UIGenericSkinChoice>(num);
			if (skinProperty != null)
			{
				label = skinProperty.StringValue;
			}
			if (skinProperty2 != null)
			{
				thumbnailGUID = skinProperty2.TextureReference;
			}
			if (skinTypeData.GroupByProperty != 0L)
			{
				itemAtIndex.InitGroupProperty(this, groupPropertyGUID, label, thumbnailGUID, skinTypeData.OneStepSelect);
			}
			else
			{
				itemAtIndex.Init(this, setting, item, label, thumbnailGUID, skinTypeData.OneStepSelect, _selectedCharacters);
			}
			num++;
		}
		foreach (Skin item2 in list2)
		{
			if (skinTypeData.GroupByProperty != 0L)
			{
				SkinProperty property2 = item2.GetProperty(skinTypeData.GroupByProperty);
				if (property2 == null || list3.Contains(property2.SkinReference))
				{
					continue;
				}
				list3.Add(property2.SkinReference);
			}
			else if (!item2.IsVisibleInSkinSelectionMenu)
			{
				continue;
			}
			SkinChoices.GetItemAtIndex<UIGenericSkinChoice>(num).InitUnknown();
			num++;
		}
		SkinChoices.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
	}

	private void SortSkins(Skins setting, SkinType skinTypeData, List<Skin> knownSkins)
	{
		if (skinTypeData.SortByProperty == 0L)
		{
			return;
		}
		SkinPropertyTag sortPropertyData = setting.GetSkinPropertyTagByGUID(skinTypeData.SortByProperty);
		knownSkins.Sort(delegate(Skin a, Skin b)
		{
			float num = 0f;
			float value = 0f;
			SkinProperty property = a.GetProperty(skinTypeData.SortByProperty);
			SkinProperty property2 = b.GetProperty(skinTypeData.SortByProperty);
			if (property != null)
			{
				if (sortPropertyData.ShowSkillLevelRequirement)
				{
					num = property.SkillLevelRequirement;
				}
				if (sortPropertyData.ShowFloatValue)
				{
					num = property.FloatValue;
				}
			}
			if (property2 != null)
			{
				if (sortPropertyData.ShowSkillLevelRequirement)
				{
					value = property2.SkillLevelRequirement;
				}
				if (sortPropertyData.ShowFloatValue)
				{
					value = property2.FloatValue;
				}
			}
			return num.CompareTo(value);
		});
	}

	private void UpdateGroupPropertyDetails(Skins setting, SkinType skinTypeData)
	{
		if (_selectedGroupSkinGUID == 0L)
		{
			if (_selectedSkin == 0L)
			{
				SidePanel.SetActive(value: false);
			}
			return;
		}
		Skin skinByGUID = setting.GetSkinByGUID(_selectedGroupSkinGUID);
		SkinType skinTypeByGUID = setting.GetSkinTypeByGUID(skinByGUID.SkinType);
		SidePanel.SetActive(value: true);
		if (_shouldDestroyTexture)
		{
			Object.Destroy(SelectedImage.sprite.texture);
			_shouldDestroyTexture = false;
		}
		SelectedImage.sprite = AssetManager.Instance.GetSprite(skinByGUID.GetProperty(setting.SkinSelectionUIThumbnailPropertyTag).TextureReference);
		SelectedName.Key = "Skin_" + skinByGUID.GetProperty(setting.SkinSelectionUITitlePropertyTag).StringValue;
		SuccessChanceContainer.SetActive(value: false);
		int num = 0;
		if (skinTypeByGUID.GroupByProperty != 0L)
		{
			Dictionary<ulong, List<ulong>> dictionary = new Dictionary<ulong, List<ulong>>();
			List<Skin> item = GetFilteredSkins(setting).knownSkins;
			SortSkins(setting, skinTypeData, item);
			foreach (Skin item3 in item)
			{
				SkinProperty property = item3.GetProperty(skinTypeData.GroupByProperty);
				if (property != null && property.SkinReference == _selectedGroupSkinGUID)
				{
					SkinProperty property2 = item3.GetProperty(skinTypeByGUID.GroupByProperty);
					if (property2 != null && !dictionary.ContainsKey(property2.TranslationReference))
					{
						dictionary.Add(property2.TranslationReference, new List<ulong>());
					}
					dictionary[property2.TranslationReference].Add(item3.GUID);
				}
			}
			foreach (KeyValuePair<ulong, List<ulong>> item4 in dictionary)
			{
				UIGenericSkinChoiceButton itemAtIndex = ListSkinSelection.GetItemAtIndex<UIGenericSkinChoiceButton>(num);
				string text = TranslationManager.Get(item4.Key);
				int num2 = 0;
				foreach (Skin item5 in item)
				{
					SkinProperty[] properties = item5.GetProperties();
					foreach (SkinProperty skinProperty in properties)
					{
						if (skinProperty.Price > 0)
						{
							num2 = skinProperty.Price;
							break;
						}
					}
					if (num2 > 0)
					{
						break;
					}
				}
				if (num2 > 0)
				{
					text = $"{text} (<sprite name=\"Money\" tint=1>{num2})";
				}
				itemAtIndex.InitGroup(this, text, num2, item4.Value);
				num++;
			}
		}
		else
		{
			List<Skin> item2 = GetFilteredSkins(setting).knownSkins;
			SortSkins(setting, skinTypeData, item2);
			foreach (Skin item6 in item2)
			{
				SkinProperty property3 = item6.GetProperty(skinTypeData.GroupByProperty);
				if (property3 != null && property3.SkinReference == _selectedGroupSkinGUID)
				{
					var (label, price) = GetLabelAndPriceFromSkin(setting, item6, skinTypeData);
					ListSkinSelection.GetItemAtIndex<UIGenericSkinChoiceButton>(num).Init(this, label, price, item6.GUID);
					num++;
				}
			}
		}
		ListSkinSelection.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
	}

	private (List<Skin> knownSkins, List<Skin> unknownSkins) GetFilteredSkins(Skins setting)
	{
		List<Skin> list = new List<Skin>();
		List<Skin> list2 = new List<Skin>();
		ContextData data = default(ContextData);
		Skin[] allSkins = setting.AllSkins;
		foreach (Skin skin in allSkins)
		{
			if (skin.SkinType != _selectedSkinType)
			{
				continue;
			}
			foreach (ulong item in _selectedCharactersGUID)
			{
				if (!list.Contains(skin))
				{
					data.CharacterGUID = item;
					data.SkinGUID = skin.GUID;
					ContextRequirement[] visibilityRequirements = skin.GetVisibilityRequirements();
					if (visibilityRequirements == null || ContextEvaluationManager.Instance.Evaluate(visibilityRequirements, data))
					{
						list.Add(skin);
					}
				}
			}
			if (!list.Contains(skin) && !list2.Contains(skin))
			{
				list2.Add(skin);
			}
		}
		return (knownSkins: list, unknownSkins: list2);
	}

	private void UpdateSkinDetails(Skins setting, SkinType skinTypeData)
	{
		if (_selectedSkin == 0L)
		{
			if (_selectedGroupSkinGUID == 0L)
			{
				SidePanel.SetActive(value: false);
			}
			return;
		}
		Skin skinByGUID = setting.GetSkinByGUID(_selectedSkin);
		SidePanel.SetActive(value: true);
		if (_shouldDestroyTexture)
		{
			Object.Destroy(SelectedImage.sprite.texture);
			_shouldDestroyTexture = false;
		}
		SkinProperty property = skinByGUID.GetProperty(setting.SkinSelectionUIThumbnailPropertyTag);
		if (property != null)
		{
			SelectedImage.sprite = AssetManager.Instance.GetSprite(property.TextureReference);
		}
		else
		{
			Sprite thumbnailAtPath = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetSkinThumbnailPath(_selectedSkin));
			if (thumbnailAtPath != null)
			{
				SelectedImage.sprite = thumbnailAtPath;
				_shouldDestroyTexture = true;
			}
		}
		SelectedName.Key = "Skin_" + skinByGUID.GetProperty(setting.SkinSelectionUITitlePropertyTag).StringValue;
		List<Skin> allSkinsFromBase = setting.GetAllSkinsFromBase(_selectedSkin);
		int num = 0;
		SkinProperty property2 = skinByGUID.GetProperty(setting.SkinSelectionUISuccessChancePropertyTag);
		SuccessChanceContainer.SetActive(property2 != null);
		SuccessChanceBreakdown.enabled = property2 != null;
		if (property2 != null)
		{
			SuccessRateBases successRateByGUID = Settings.Get<SuccessRates>().GetSuccessRateByGUID(property2.SuccessRate);
			float num2 = 0f;
			float successRate = successRateByGUID.SuccessRate;
			(float, string)[] array = new(float, string)[0];
			List<ulong> list = new List<ulong>();
			if (successRateByGUID.SuccessModifierGroups != null)
			{
				list.AddRange(successRateByGUID.SuccessModifierGroups.GetEnumerable());
			}
			foreach (ulong item in _selectedCharactersGUID)
			{
				SuccessRateData data = new SuccessRateData
				{
					CharacterGUID = item,
					SkinGUID = _selectedSkin
				};
				(float, string)[] effectsAndReasons = SuccessRateManager.Instance.GetEffectsAndReasons(list.ToArray(), data);
				float totalEffect = SuccessRateManager.Instance.GetTotalEffect(successRateByGUID.SuccessRate, successRateByGUID.SuccessModifierGroups.ToUlongArray(), data);
				if (totalEffect > num2)
				{
					num2 = totalEffect;
					array = effectsAndReasons;
				}
			}
			int num3 = 0;
			int num4 = 0;
			SkinProperty[] properties = skinByGUID.GetProperties();
			foreach (SkinProperty skinProperty in properties)
			{
				if (skinProperty.SkillRequirement == 0L || !skinProperty.ShowSkillInUI)
				{
					continue;
				}
				num4 = -1;
				foreach (ulong item2 in _selectedCharactersGUID)
				{
					int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(AssetManager.Instance.GetCharacter(item2), skinProperty.SkillRequirement);
					if (characterSkillLevel > num4)
					{
						num4 = characterSkillLevel;
					}
				}
				num3 = skinProperty.SkillLevelRequirement;
			}
			SuccessChanceContainerBackground.color = setting.GetLevelDifferenceColor(num3 - num4);
			SuccessChanceLabel.text = $"{num2}%";
			if (SuccessChanceBreakdown.IsTooltipVisible)
			{
				UITooltipNumericBreakdown uITooltipNumericBreakdown = SuccessChanceBreakdown.UITooltipNumericBreakdown;
				uITooltipNumericBreakdown.RefreshHeader($"{num2}%", UITooltipNumericBreakdownColorThemeType.Blue);
				uITooltipNumericBreakdown.TranslatedTextTitle.Key = SelectedName.Key;
				uITooltipNumericBreakdown.UIListBreakdownItems.GetItemAtIndex<UITooltipNumericBreakdownItem>(0).Init(uITooltipNumericBreakdown, Mathf.RoundToInt(successRate), "UISuccessChance_Base", UITooltipNumericBreakdownColorThemeType.Neutral);
				int index = 1;
				(float, string)[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					(float, string) tuple = array2[i];
					int num5 = Mathf.RoundToInt(tuple.Item1);
					UITooltipNumericBreakdownColorThemeType amountTheme = UITooltipNumericBreakdownColorThemeType.Neutral;
					if (num5 > 0)
					{
						amountTheme = UITooltipNumericBreakdownColorThemeType.Green;
					}
					if (num5 < 0)
					{
						amountTheme = UITooltipNumericBreakdownColorThemeType.Red;
					}
					uITooltipNumericBreakdown.UIListBreakdownItems.GetItemAtIndex<UITooltipNumericBreakdownItem>(index++).Init(uITooltipNumericBreakdown, num5, tuple.Item2, amountTheme);
				}
				uITooltipNumericBreakdown.UIListBreakdownItems.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
				uITooltipNumericBreakdown.TooltipPlacement.Place(SuccessChanceBreakdown.RectTransform);
			}
		}
		foreach (Skin item3 in allSkinsFromBase)
		{
			UIGenericSkinChoiceButton itemAtIndex = ListSkinSelection.GetItemAtIndex<UIGenericSkinChoiceButton>(num);
			var (label, price) = GetLabelAndPriceFromSkin(setting, item3, skinTypeData);
			itemAtIndex.Init(this, label, price, item3.GUID);
			num++;
		}
		ListSkinSelection.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
	}

	private (string, int) GetLabelAndPriceFromSkin(Skins setting, Skin skin, SkinType skinTypeData)
	{
		UlongAndGuid[] shownProperties = skinTypeData.ShownProperties;
		string text = "";
		int item = 0;
		if (shownProperties == null)
		{
			return ("NO PRICE", 0);
		}
		UlongAndGuid[] array = shownProperties;
		foreach (UlongAndGuid ulongAndGuid in array)
		{
			SkinProperty property = skin.GetProperty(ulongAndGuid);
			if (property != null)
			{
				SkinPropertyTag skinPropertyTagByGUID = setting.GetSkinPropertyTagByGUID(ulongAndGuid);
				if (skinPropertyTagByGUID.ShowStringValue)
				{
					text += TranslationManager.Get(property.StringValue);
				}
				if (skinPropertyTagByGUID.ShowTranslation)
				{
					text += TranslationManager.Get(property.TranslationReference);
				}
				if (skinPropertyTagByGUID.ShowPrice)
				{
					item = property.Price;
					text = text + "(" + FormatService.GetMoney(property.Price) + ")";
				}
				text += " ";
			}
		}
		text = text.Substring(0, text.Length - 1);
		return (text, item);
	}

	public void ShowSkinDetails(ulong skinGUID)
	{
		_selectedSkin = skinGUID;
	}

	public void SelectSkin(ulong skinGUID)
	{
		_callback(skinGUID);
		Hide();
	}

	public void ShowGroupSkinDetails(ulong groupSkinGUID)
	{
		_selectedGroupSkinGUID = groupSkinGUID;
	}

	public void SelectGroupSkin(ulong groupGUID)
	{
		Skins skins = Settings.Get<Skins>();
		SkinType skinTypeByGUID = skins.GetSkinTypeByGUID(_selectedSkinType);
		List<ulong> list = new List<ulong>();
		foreach (Skin item in GetFilteredSkins(skins).knownSkins)
		{
			SkinProperty property = item.GetProperty(skinTypeByGUID.GroupByProperty);
			if (property != null && property.SkinReference == groupGUID)
			{
				list.Add(item.GUID);
			}
		}
		int index = Random.Range(0, list.Count);
		SelectSkin(list[index]);
	}

	public void SelectSubgroupSkin(List<ulong> subgroupSkins)
	{
		int index = Random.Range(0, subgroupSkins.Count);
		SelectSkin(subgroupSkins[index]);
	}

	public override void Back()
	{
		Hide();
	}

	public override void Hide()
	{
		if (_shouldDestroyTexture)
		{
			Object.Destroy(SelectedImage.sprite.texture);
			_shouldDestroyTexture = false;
		}
		_selectedSkin = 0uL;
		_selectedGroupSkinGUID = 0uL;
		foreach (UIGenericSkinChoice currentItem in SkinChoices.CurrentItems)
		{
			currentItem.ResetSkinData();
		}
		SkinChoices.DeactivateAndPoolAllItems();
		base.Hide();
	}
}
