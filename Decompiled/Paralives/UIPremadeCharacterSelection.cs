using System.Collections.Generic;
using System.Linq;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIPremadeCharacterSelection : UIWindow, IPointerClickHandler, IEventSystemHandler
{
	public delegate void UserSelectedPara(ulong premadeGUID);

	[Header("References")]
	public UIList PremadeList;

	public UIElementHovered PanelToCheckForFocus;

	public TranslatedText ParaInfoLabel;

	public GameObject SelectButton;

	public GameObject DeleteButton;

	[Header("Search")]
	public TMP_InputField SearchTermInputText;

	public RectTransform SearchByTagButton;

	public GameObject ClearTagSearchButton;

	public TextMeshProUGUI SearchByTagText;

	public RectTransform SearchByGenderButton;

	public GameObject ClearGenderSearchButton;

	public TextMeshProUGUI SearchByGenderText;

	public RectTransform SearchByLifeStageButton;

	public GameObject ClearLifeStageSearchButton;

	public TextMeshProUGUI SearchByLifeStageText;

	private ulong _selectedCharacterGUID;

	private bool _showPremades;

	private bool _showNonPremades;

	private List<ulong> _ignoredCharacters;

	private string _search = "";

	private List<ulong> _searchedTags = new List<ulong>();

	private List<ulong> _searchedGenders = new List<ulong>();

	private List<ulong> _searchedLifeStages = new List<ulong>();

	public event UserSelectedPara ActionUserSelectedPara;

	public void Show(UserSelectedPara userSelectedParaCallback, bool showPremades = true, bool showNonPremades = false, List<ulong> ignoredCharacters = null)
	{
		this.ActionUserSelectedPara = userSelectedParaCallback;
		_showPremades = showPremades;
		_showNonPremades = showNonPremades;
		_ignoredCharacters = ignoredCharacters;
		RefreshCharacters();
		base.Show();
	}

	private void RefreshCharacters()
	{
		int num = 0;
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetCharacter>();
		bool flag = false;
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			AssetCharacter assetCharacter = (AssetCharacter)assetsOfType.Item1[i];
			AssetCharacterData data = assetCharacter.Data;
			if ((assetCharacter.PremadeType == PremadeType.PremadeCharacter && !_showPremades) || (assetCharacter.PremadeType != PremadeType.PremadeCharacter && !_showNonPremades) || assetCharacter.IsThumbnailDummy || (_ignoredCharacters != null && _ignoredCharacters.Contains(assetCharacter.GUID)))
			{
				continue;
			}
			bool flag2 = _searchedTags.Count > 0 || _searchedGenders.Count > 0 || _searchedLifeStages.Count > 0;
			if (_search == "" && !flag2)
			{
				continue;
			}
			string text = data.FullName.ToLower();
			bool flag3 = data.FirstName.ToLower().StartsWith(_search) || data.LastName.ToLower().StartsWith(_search) || text.StartsWith(_search) || assetCharacter.PatreonKey.ToLower() == _search || (_search == "$" && assetCharacter.PatreonKey != "");
			if (!(_search != "*") || ((!(_search != "") || flag3) && (!flag2 || (ContainsSearchTerm(_searchedTags, assetCharacter.PremadeTags) && ContainsSearchTerm(_searchedGenders, data.Gender) && ContainsSearchTerm(_searchedLifeStages, LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(assetCharacter).GUID)))))
			{
				UIPremadeCharacterSelectionItem orReplaceItemAtIndex = PremadeList.GetOrReplaceItemAtIndex<UIPremadeCharacterSelectionItem>(num++);
				orReplaceItemAtIndex.Init(this, assetCharacter);
				orReplaceItemAtIndex.IsOn = _selectedCharacterGUID == assetCharacter.GUID;
				if (!flag)
				{
					flag = _selectedCharacterGUID == assetCharacter.GUID;
				}
			}
		}
		if (num == 0)
		{
			_selectedCharacterGUID = 0uL;
		}
		if (_selectedCharacterGUID == 0L || (!flag && _selectedCharacterGUID != 0L))
		{
			ClearLeftPanel();
		}
		PremadeList.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
	}

	private bool ContainsSearchTerm(List<ulong> searchFilters, params ulong[] guids)
	{
		if (searchFilters.Count == 0)
		{
			return true;
		}
		if (guids == null || guids.Length == 0)
		{
			return false;
		}
		foreach (ulong item in guids)
		{
			if (searchFilters.Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	private void ClearLeftPanel()
	{
		ParaInfoLabel.Key = "UIPremadeCharacter_SelectionMessage";
		SelectButton.SetActive(value: false);
		DeleteButton.SetActive(value: false);
	}

	public void OnItemSelected(ulong GUID)
	{
		AssetCharacter assetCharacter = (AssetCharacter)AssetManager.Instance.GetAsset(GUID);
		if (assetCharacter.IsDummy)
		{
			ParaInfoLabel.Key = "THUMBNAIL DUMMY";
		}
		else
		{
			ParaInfoLabel.Key = "UIPremadeCharacter_NameAndAge";
			ParaInfoLabel.SetParameters(assetCharacter.Data.FullName, assetCharacter.Data.Age.ToString());
		}
		SelectButton.SetActive(value: true);
		DeleteButton.SetActive(value: true);
		_selectedCharacterGUID = GUID;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!PanelToCheckForFocus.IsHovered)
		{
			Hide();
		}
	}

	public override void Back()
	{
		this.ActionUserSelectedPara = null;
		Hide();
	}

	public void OnSelectClicked()
	{
		this.ActionUserSelectedPara(_selectedCharacterGUID);
		Hide();
	}

	public void OnDeleteClicked()
	{
		UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowYesNo("UIPrompt_Delete", "UIPrompt_DeletePremadeQuestion", OnDeleteConfirmCallback, defaultIsYes: false, null, Settings.Get<Audio>().CharacterCreator.AudioDeletePara, 0uL);
	}

	public void SearchBar(string search)
	{
		_search = search.ToLower();
		RefreshCharacters();
	}

	public void SearchByTag()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		CharacterPremadeTag[] premadeCharacterTags = Settings.Get<CharacterPremadeTags>().PremadeCharacterTags;
		foreach (CharacterPremadeTag characterPremadeTag in premadeCharacterTags)
		{
			bool isOn = _searchedTags.Contains(characterPremadeTag.GUID);
			list.Add(new UIContextMenuItemData
			{
				ItemGUID = characterPremadeTag.GUID,
				ItemName = TranslationManager.Get("CharacterPremadeTag_" + characterPremadeTag.DisplayName),
				IsOn = isOn
			});
		}
		UIContextMenuWidget uIContextMenuWidget = UI.Get<UIContextMenuWidget>();
		uIContextMenuWidget.ShowInSelectionMode(SearchByTagButton, multiSelect: true, showSearchBox: false, SearchByTagButton.name, list.ToArray());
		uIContextMenuWidget.ActionUserSelectedItems += OnTagsSelected;
	}

	public void ClearTagSearch(bool refresh = true)
	{
		_searchedTags.Clear();
		SearchByTagText.text = TranslationManager.Get("UIPremadeCharacter_SearchByTag");
		ClearTagSearchButton.SetActive(value: false);
		if (refresh)
		{
			RefreshCharacters();
		}
	}

	private void OnTagsSelected(UIContextMenuItemData[] selectedTags)
	{
		_searchedTags.Clear();
		foreach (UIContextMenuItemData uIContextMenuItemData in selectedTags)
		{
			_searchedTags.Add(uIContextMenuItemData.ItemGUID);
		}
		if (selectedTags.Length != 0)
		{
			SearchByTagText.text = string.Join(", ", selectedTags.Select((UIContextMenuItemData tag) => tag.ItemName));
		}
		else
		{
			SearchByTagText.text = TranslationManager.Get("UIPremadeCharacter_SearchByTag");
		}
		ClearTagSearchButton.SetActive(selectedTags.Length != 0);
		RefreshCharacters();
	}

	public void SearchByGender()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		Gender[] allGenders = Settings.Get<Genders>().AllGenders;
		foreach (Gender gender in allGenders)
		{
			bool isOn = _searchedGenders.Contains(gender.GUID);
			list.Add(new UIContextMenuItemData
			{
				ItemGUID = gender.GUID,
				ItemName = TranslationManager.Get("Gender_" + gender.DisplayName),
				IsOn = isOn
			});
		}
		UIContextMenuWidget uIContextMenuWidget = UI.Get<UIContextMenuWidget>();
		uIContextMenuWidget.ShowInSelectionMode(SearchByGenderButton, multiSelect: true, showSearchBox: false, SearchByGenderButton.name, list.ToArray());
		uIContextMenuWidget.ActionUserSelectedItems += OnGenderSelected;
	}

	public void ClearGenderSearch(bool refresh = true)
	{
		_searchedGenders.Clear();
		SearchByGenderText.text = TranslationManager.Get("UIPremadeCharacter_SearchByGender");
		ClearGenderSearchButton.SetActive(value: false);
		if (refresh)
		{
			RefreshCharacters();
		}
	}

	private void OnGenderSelected(UIContextMenuItemData[] selectedGenders)
	{
		_searchedGenders.Clear();
		foreach (UIContextMenuItemData uIContextMenuItemData in selectedGenders)
		{
			_searchedGenders.Add(uIContextMenuItemData.ItemGUID);
		}
		if (selectedGenders.Length != 0)
		{
			SearchByGenderText.text = string.Join(", ", selectedGenders.Select((UIContextMenuItemData tag) => tag.ItemName));
		}
		else
		{
			SearchByGenderText.text = "UIPremadeCharacter_SearchByGender";
		}
		ClearGenderSearchButton.SetActive(selectedGenders.Length != 0);
		RefreshCharacters();
	}

	public void SearchByLifeStage()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		LifeStage[] allLifeStages = Settings.Get<LifeStages>().AllLifeStages;
		foreach (LifeStage lifeStage in allLifeStages)
		{
			bool isOn = _searchedLifeStages.Contains(lifeStage.GUID);
			list.Add(new UIContextMenuItemData
			{
				ItemGUID = lifeStage.GUID,
				ItemName = TranslationManager.Get("LifeStage_" + lifeStage.DisplayName, 0uL),
				IsOn = isOn
			});
		}
		UIContextMenuWidget uIContextMenuWidget = UI.Get<UIContextMenuWidget>();
		uIContextMenuWidget.ShowInSelectionMode(SearchByLifeStageButton, multiSelect: true, showSearchBox: false, SearchByLifeStageButton.name, list.ToArray());
		uIContextMenuWidget.ActionUserSelectedItems += OnLifeStageSelected;
	}

	public void ClearLifeStageSearch(bool refresh = true)
	{
		_searchedLifeStages.Clear();
		SearchByLifeStageText.text = TranslationManager.Get("UIPremadeCharacter_SearchByLifeStage");
		ClearLifeStageSearchButton.SetActive(value: false);
		if (refresh)
		{
			RefreshCharacters();
		}
	}

	private void OnLifeStageSelected(UIContextMenuItemData[] selectedLifeStages)
	{
		_searchedLifeStages.Clear();
		foreach (UIContextMenuItemData uIContextMenuItemData in selectedLifeStages)
		{
			_searchedLifeStages.Add(uIContextMenuItemData.ItemGUID);
		}
		if (selectedLifeStages.Length != 0)
		{
			SearchByLifeStageText.text = string.Join(", ", selectedLifeStages.Select((UIContextMenuItemData tag) => tag.ItemName));
		}
		else
		{
			SearchByLifeStageText.text = TranslationManager.Get("UIPremadeCharacter_SearchByLifeStage");
		}
		ClearLifeStageSearchButton.SetActive(selectedLifeStages.Length != 0);
		RefreshCharacters();
	}

	public void ClearSearch()
	{
		_search = "";
		SearchTermInputText.text = _search;
		ClearTagSearch(refresh: false);
		ClearGenderSearch(refresh: false);
		ClearLifeStageSearch(refresh: false);
		RefreshCharacters();
	}

	private void OnDeleteConfirmCallback()
	{
		AssetManager.Instance.DeleteAsset(_selectedCharacterGUID);
		RefreshCharacters();
	}
}
