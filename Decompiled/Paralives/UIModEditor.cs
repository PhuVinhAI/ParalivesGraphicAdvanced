using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIModEditor : UIWindow
{
	[Header("References")]
	public UIGenericSectionMenu UIGenericSectionMenu;

	public TextMeshProUGUI LabelCurrentSectionName;

	[Header("Panel displaying the mod being edited")]
	public TextMeshProUGUI LabelCurrentModName;

	public RectTransform ContentSizeFitterPanelCurrentMod;

	public RectTransform ContentSizeFitterLabelCurrentModName;

	public GameObject ButtonStopEditingMod;

	public Image BackgroundImage;

	public Color BackgroundColorWhenEditing;

	public Color BackgroundColorWhenNotEditing;

	private ulong _lastModGUID;

	private UIModEditorSection _currentSection;

	private UIModEditorSection _lastSection;

	private const UIModEditorSection _defaultSection = UIModEditorSection.MyMods;

	protected override void OnShow()
	{
		if (_currentSection == UIModEditorSection.None)
		{
			OpenSection(UIModEditorSection.MyMods);
		}
		List<UIGenericSectionMenuData> list = new List<UIGenericSectionMenuData>();
		for (int i = 1; i < 6; i++)
		{
			UIModEditorSection section = (UIModEditorSection)i;
			if (section != UIModEditorSection.Assets)
			{
				list.Add(new UIGenericSectionMenuData
				{
					DisplayName = GetSectionDisplayName(section),
					Action = delegate
					{
						OpenSection(section);
					},
					IsOn = (section == _currentSection)
				});
			}
		}
		UIGenericSectionMenu.SetSections(list.ToArray());
		_lastModGUID = 0uL;
		UpdateCurrentModNameLabel();
	}

	private void OpenSection(UIModEditorSection section)
	{
		_currentSection = section;
	}

	private void Update()
	{
		for (int i = 1; i < 6; i++)
		{
			UIModEditorSection uIModEditorSection = (UIModEditorSection)i;
			bool flag = _currentSection == uIModEditorSection && base.IsVisible;
			UIContainer uIContainer = null;
			switch (uIModEditorSection)
			{
			case UIModEditorSection.ControlPanel:
				uIContainer = UI.GetOrNull<UIControlPanel>(base.PlayerOwnerIndex, flag);
				break;
			case UIModEditorSection.Assets:
				uIContainer = UI.GetOrNull<UIAssetExplorer>(base.PlayerOwnerIndex, flag);
				break;
			case UIModEditorSection.MyMods:
				uIContainer = UI.GetOrNull<UIMods>(base.PlayerOwnerIndex, flag);
				break;
			case UIModEditorSection.Houses:
				uIContainer = UI.GetOrNull<UIModHouses>(base.PlayerOwnerIndex, flag);
				break;
			case UIModEditorSection.Households:
				uIContainer = UI.GetOrNull<UIModHouseholds>(base.PlayerOwnerIndex, flag);
				break;
			}
			if (uIContainer != null)
			{
				uIContainer.IsVisible = flag;
			}
		}
		if (!base.IsVisible)
		{
			return;
		}
		if (_currentSection != _lastSection)
		{
			_lastSection = _currentSection;
			LabelCurrentSectionName.text = GetSectionDisplayName(_currentSection);
			if (_currentSection == UIModEditorSection.Houses)
			{
				UI.Get<UIModHouses>(base.PlayerOwnerIndex).UIPremadeLotSelection.Init();
			}
			if (_currentSection == UIModEditorSection.Households)
			{
				UI.Get<UIModHouseholds>(base.PlayerOwnerIndex).UIPremadeHouseholdSelection.Init();
			}
		}
		if (_lastModGUID != ModManager.Instance.ModBeingEdited)
		{
			_lastModGUID = ModManager.Instance.ModBeingEdited;
			UpdateCurrentModNameLabel();
		}
	}

	private void UpdateCurrentModNameLabel()
	{
		bool flag = _lastModGUID != 0;
		ButtonStopEditingMod.SetActive(flag);
		BackgroundImage.color = (flag ? BackgroundColorWhenEditing : BackgroundColorWhenNotEditing);
		if (flag)
		{
			AssetData asset = AssetManager.Instance.GetAsset(_lastModGUID);
			if (asset == null)
			{
				ModManager.Instance.SetEditedMod(0uL);
				_lastModGUID = 0uL;
			}
			else if (asset is AssetMod)
			{
				LabelCurrentModName.text = TranslationManager.Get("UIMods_NowEditingMod") + " " + ((AssetMod)AssetManager.Instance.GetAsset(_lastModGUID)).ModName;
				LayoutRebuilder.ForceRebuildLayoutImmediate(ContentSizeFitterLabelCurrentModName);
				LayoutRebuilder.ForceRebuildLayoutImmediate(ContentSizeFitterPanelCurrentMod);
			}
		}
		else
		{
			LabelCurrentModName.text = TranslationManager.Get("UIMods_NotEditingAnyMod");
			LayoutRebuilder.ForceRebuildLayoutImmediate(ContentSizeFitterLabelCurrentModName);
			LayoutRebuilder.ForceRebuildLayoutImmediate(ContentSizeFitterPanelCurrentMod);
		}
	}

	public void StopEditingTheCurrentMod()
	{
		ModManager.Instance.SetEditedMod(0uL);
	}

	private string GetSectionDisplayName(UIModEditorSection section)
	{
		return section switch
		{
			UIModEditorSection.ControlPanel => TranslationManager.Get("UIModEditorSection_ControlPanel"), 
			UIModEditorSection.Assets => TranslationManager.Get("UIModEditorSection_Assets"), 
			UIModEditorSection.MyMods => TranslationManager.Get("UIModEditorSection_MyMods"), 
			UIModEditorSection.Houses => TranslationManager.Get("UIModEditorSection_Houses"), 
			UIModEditorSection.Households => TranslationManager.Get("UIModEditorSection_Households"), 
			_ => "", 
		};
	}

	public override void Back()
	{
		if (_currentSection == UIModEditorSection.ControlPanel)
		{
			UI.Get<UIControlPanel>(base.PlayerOwnerIndex).Back();
		}
		else
		{
			Hide();
		}
	}

	public override void Hide()
	{
		if (!UIManager.FromPrefabEditor)
		{
			base.IsVisible = false;
		}
	}
}
