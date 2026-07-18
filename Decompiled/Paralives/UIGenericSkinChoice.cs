using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIGenericSkinChoice : UIListItemBase
{
	[Header("Known/Unknown")]
	public GameObject KnownSkin;

	public GameObject UnknownSkin;

	[Header("References")]
	public TranslatedText NameLabel;

	public Image Thumbnail;

	public GameObject LevelLabelPanel;

	public Image LevelLabelPanelBackgroundImage;

	public TranslatedText LevelLabel;

	public TooltipOpenerSimple Tooltip;

	public GameObject Disabled;

	private ulong _skinGUID;

	private ulong _groupPropertyGUID;

	private UIGenericSkinChoices _ui;

	private bool _oneStepSelect;

	private Skins _setting;

	private Skin _skin;

	private bool _mustDeleteTexture;

	public void InitGroupProperty(UIGenericSkinChoices ui, ulong groupPropertyGUID, string label, ulong thumbnailGUID, bool oneStepSelect = false)
	{
		if (_groupPropertyGUID != groupPropertyGUID || UnknownSkin.activeInHierarchy)
		{
			ResetSkinData();
			KnownSkin.SetActive(value: true);
			UnknownSkin.SetActive(value: false);
			NameLabel.Key = "Skin_" + label;
			if (thumbnailGUID != 0L)
			{
				Thumbnail.sprite = AssetManager.Instance.GetSprite(thumbnailGUID);
			}
			_groupPropertyGUID = groupPropertyGUID;
			_skinGUID = 0uL;
			_ui = ui;
			_oneStepSelect = oneStepSelect;
			base.Interactable = true;
			Disabled.SetActive(value: false);
			Tooltip.TextToShow = "";
			LevelLabelPanel.SetActive(value: false);
		}
	}

	public void Init(UIGenericSkinChoices ui, Skins skinSetting, Skin skin, string label, ulong thumbnailGUID, bool oneStepSelect, List<AssetCharacter> charactersData)
	{
		if (_skin == skin && !UnknownSkin.activeInHierarchy)
		{
			return;
		}
		KnownSkin.SetActive(value: true);
		UnknownSkin.SetActive(value: false);
		ResetSkinData();
		_mustDeleteTexture = false;
		_skin = skin;
		_setting = skinSetting;
		NameLabel.Key = "Skin_" + label;
		if (thumbnailGUID != 0L)
		{
			Thumbnail.sprite = AssetManager.Instance.GetSprite(thumbnailGUID);
		}
		else
		{
			SkinProperty property = skin.GetProperty(skinSetting.SkinSelectionUIThumbnailCatalogueItemPropertyTag);
			if (property != null && property.CatalogueItem != 0L)
			{
				Sprite thumbnailAtPath = ThumbnailManager.Instance.GetThumbnailAtPath(ThumbnailManager.GetSkinThumbnailPath(skin.GUID));
				Thumbnail.sprite = null;
				if (thumbnailAtPath == null)
				{
					ItemThumbnailManager.Instance.CreateRequest(property.CatalogueItem, skin.GUID, OnThumbnailCreated);
				}
				else
				{
					Thumbnail.sprite = thumbnailAtPath;
				}
				_mustDeleteTexture = true;
			}
			else
			{
				Thumbnail.sprite = null;
			}
		}
		_skinGUID = skin.GUID;
		_groupPropertyGUID = 0uL;
		_ui = ui;
		_oneStepSelect = oneStepSelect;
		LevelLabelPanel.SetActive(value: false);
		Actions actions = Settings.Get<Actions>();
		ItemFinderRules itemFinderRules = Settings.Get<ItemFinderRules>();
		SkinProperty[] properties = skin.GetProperties();
		List<ulong> list = new List<ulong>();
		SkinProperty[] array = properties;
		foreach (SkinProperty skinProperty in array)
		{
			if (skinProperty.SkillRequirement != 0L && skinProperty.ShowSkillInUI)
			{
				int num = -1;
				foreach (AssetCharacter charactersDatum in charactersData)
				{
					int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(charactersDatum, skinProperty.SkillRequirement);
					if (characterSkillLevel > num)
					{
						num = characterSkillLevel;
					}
				}
				LevelLabelPanel.SetActive(value: true);
				LevelLabel.SetParameters(skinProperty.SkillLevelRequirement.ToString());
				LevelLabelPanelBackgroundImage.color = skinSetting.GetLevelDifferenceColor(skinProperty.SkillLevelRequirement - num);
			}
			if (skinProperty.Tag != skinSetting.SkinSelectionUIActionStepsPropertyTag)
			{
				continue;
			}
			SkinProperty[] skinnedSteps = skinProperty.SkinnedSteps;
			foreach (SkinProperty skinProperty2 in skinnedSteps)
			{
				ActionUnit actionByGUID = actions.GetActionByGUID(skinProperty2.ActionUnit);
				if (ItemFinderRuleManager.Instance.FindNearestPathableAndFreeItemSlotOfFirstItemFinderActionOnLotPlease(actionByGUID, charactersData[0], _skinGUID, _ui.CurrentItemLot).Item1 != ItemFinderRuleManager.NavigateToFirstActionWithItemFinderResult.NoFreeItemFound)
				{
					continue;
				}
				ItemFinderRule itemRuleByGUID = itemFinderRules.GetItemRuleByGUID(actionByGUID.ItemFinderRule);
				if (itemRuleByGUID != null)
				{
					ItemFinderSubRule[] itemFinderSubRules = itemRuleByGUID.ItemFinderSubRules;
					foreach (ItemFinderSubRule itemFinderSubRule in itemFinderSubRules)
					{
						list.AddUnique(itemFinderSubRule.MustHaveTag);
					}
				}
			}
		}
		base.Interactable = list.Count == 0;
		Disabled.SetActive(!base.Interactable);
		Tooltip.TextToShow = "";
		if (list.Count <= 0)
		{
			return;
		}
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		Tooltip.TextToShow = TranslationManager.Get("UIGenericSkinChoices_ItemsMissing") + "\n";
		foreach (ulong item in list)
		{
			TooltipOpenerSimple tooltip = Tooltip;
			tooltip.TextToShow = tooltip.TextToShow + "\n" + TranslationManager.Get("ItemTag_" + buildModeCatalogTags.GetTagByGUID(item).DisplayName);
		}
	}

	public void InitUnknown()
	{
		ResetSkinData();
		KnownSkin.SetActive(value: false);
		UnknownSkin.SetActive(value: true);
	}

	public void ResetSkinData()
	{
		if (_mustDeleteTexture)
		{
			Object.Destroy(Thumbnail.sprite.texture);
		}
		_skinGUID = 0uL;
		_groupPropertyGUID = 0uL;
		_skin = null;
		_mustDeleteTexture = false;
	}

	public void OnThumbnailCreated(ulong guid, Texture2D texture, ulong skinguid)
	{
		Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
		Thumbnail.sprite = sprite;
	}

	public void ClickedSelect()
	{
		if (_skinGUID != 0L)
		{
			if (Input.GetKey(KeyCode.LeftControl))
			{
				SkinProperty property = _skin.GetProperty(_setting.SkinSelectionUIThumbnailCatalogueItemPropertyTag);
				ItemThumbnailManager.Instance.CreateRequest(property.CatalogueItem, _skin.GUID, OnThumbnailCreated);
			}
			else if (_oneStepSelect)
			{
				_ui.SelectSkin(_skinGUID);
			}
			else
			{
				_ui.ShowSkinDetails(_skinGUID);
			}
		}
		if (_groupPropertyGUID != 0L)
		{
			if (_oneStepSelect)
			{
				_ui.SelectGroupSkin(_groupPropertyGUID);
			}
			else
			{
				_ui.ShowGroupSkinDetails(_groupPropertyGUID);
			}
		}
	}
}
