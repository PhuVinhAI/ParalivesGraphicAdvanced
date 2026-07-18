using System;
using System.Collections;
using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIOptions : UIWindow
{
	[Header("References")]
	public UIList UIListOptionCategories;

	public UIInspector UIInspector;

	public Image ImagePanelBackground;

	public Color[] CategoryColors;

	private ulong _currentCategoryGUID;

	private ulong _lastCategoryGUID = ulong.MaxValue;

	private List<object> _currentlyInspectedObjects = new List<object>();

	private ulong _lastCharacterTextureQuality;

	private ulong _lastEnvironmentTextureQuality;

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		if (_currentCategoryGUID != _lastCategoryGUID)
		{
			RefreshInspectedObjects();
			_lastCategoryGUID = _currentCategoryGUID;
		}
		foreach (object currentlyInspectedObject in _currentlyInspectedObjects)
		{
			UIInspector.CreateOrUpdateComponentVisualFromObject(currentlyInspectedObject);
		}
		int num = 0;
		SettingItem[] categories = Settings.Get<OptionMenuCategories>().Categories;
		foreach (SettingItem settingItem in categories)
		{
			if (_currentCategoryGUID == 0L)
			{
				_currentCategoryGUID = settingItem.GUID;
			}
			Color color = CategoryColors[num];
			UIOptionsCategoryItem itemAtIndex = UIListOptionCategories.GetItemAtIndex<UIOptionsCategoryItem>(num++);
			itemAtIndex.Init(this, settingItem, color);
			itemAtIndex.IsOn = settingItem.GUID == _currentCategoryGUID;
			if (itemAtIndex.IsOn)
			{
				ImagePanelBackground.color = color;
			}
		}
		UIListOptionCategories.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
		Video video = Settings.Get<Video>();
		if (video.CharacterTextureQuality != _lastCharacterTextureQuality || video.EnvironmentTextureQuality != _lastEnvironmentTextureQuality)
		{
			UI.Get<UIPrompt>().ShowOk("", "UIPrompt_NeedToRestartGameToTakeEffect", null, 0uL);
			_lastCharacterTextureQuality = video.CharacterTextureQuality;
			_lastEnvironmentTextureQuality = video.EnvironmentTextureQuality;
		}
	}

	private void RefreshInspectedObjects()
	{
		UIInspector.ResetInspector();
		OptionMenuCategories optionMenuCategories = Settings.Get<OptionMenuCategories>();
		_currentlyInspectedObjects.Clear();
		SettingItem[] categories = optionMenuCategories.Categories;
		foreach (SettingItem settingItem in categories)
		{
			if (settingItem.GUID != _currentCategoryGUID)
			{
				continue;
			}
			SettingClass[] classesToInclude = settingItem.ClassesToInclude;
			for (int j = 0; j < classesToInclude.Length; j++)
			{
				string text = classesToInclude[j].ClassName;
				if (!text.CustomStartsWith("Setting."))
				{
					text = "Setting." + text;
				}
				_currentlyInspectedObjects.Add(Settings.GetByClassName(text));
			}
		}
	}

	protected override void OnShow()
	{
		UIInspector.OverrideModInWhichToEditSettings = Option<ulong>.Some(ModManager.Instance.MyOptionsMod.GUID);
		_lastCategoryGUID = ulong.MaxValue;
		Video video = Settings.Get<Video>();
		_lastCharacterTextureQuality = video.CharacterTextureQuality;
		_lastEnvironmentTextureQuality = video.EnvironmentTextureQuality;
	}

	public void SetCurrentCategory(ulong itemGUID)
	{
		_currentCategoryGUID = itemGUID;
	}

	public void ResetAllSettingsInCurrentCategory()
	{
		SettingItem[] categories = Settings.Get<OptionMenuCategories>().Categories;
		foreach (SettingItem settingItem in categories)
		{
			if (settingItem.GUID != _currentCategoryGUID)
			{
				continue;
			}
			SettingClass[] classesToInclude = settingItem.ClassesToInclude;
			for (int j = 0; j < classesToInclude.Length; j++)
			{
				string text = classesToInclude[j].ClassName;
				if (!text.CustomStartsWith("Setting."))
				{
					text = "Setting." + text;
				}
				if (text == "Setting.KeyBindings")
				{
					Settings.Get<KeyBindings>().ResetAllKeybindings();
					continue;
				}
				Type type = AssetManager.Instance.DeleteSettingOfTypeInMod(text, ModManager.Instance.MyOptionsMod.GUID);
				if (type != null)
				{
					Settings.Instance.ListOfDirtySettingTypesToCompile.Add(type);
					StartCoroutine(RecompileSettingAndRefreshUIOptions());
				}
			}
		}
	}

	private IEnumerator RecompileSettingAndRefreshUIOptions()
	{
		Settings.Instance.IsSettingsCompilationDirty = true;
		yield return null;
		yield return null;
		_lastCategoryGUID = ulong.MaxValue;
		SettingItem[] categories = Settings.Get<OptionMenuCategories>().Categories;
		foreach (SettingItem settingItem in categories)
		{
			if (settingItem.GUID != _currentCategoryGUID)
			{
				continue;
			}
			SettingClass[] classesToInclude = settingItem.ClassesToInclude;
			for (int j = 0; j < classesToInclude.Length; j++)
			{
				string text = classesToInclude[j].ClassName;
				if (!text.CustomStartsWith("Setting."))
				{
					text = "Setting." + text;
				}
				SettingBase settingBase = (SettingBase)Settings.GetByClassName(text);
				settingBase.UpdateWhenDirty();
				if (settingBase is KeyBindings)
				{
					(settingBase as KeyBindings).ResetAllKeybindings();
				}
			}
		}
	}

	public override void Back()
	{
		Hide();
	}
}
