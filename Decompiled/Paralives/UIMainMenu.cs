using System;
using System.Linq;
using System.Reflection;
using Setting;
using TMPro;
using UnityEngine;

public class UIMainMenu : UIWindow
{
	[Header("References")]
	public UIContainer MainPanel;

	public GameObject ButtonContinueGame;

	public GameObject ButtonLoadGame;

	public ParaButton ButtonContinueComponent;

	public TranslatedText LabelCommitsToPull;

	public TranslatedText LabelGameVersion;

	public TextMeshProUGUI LabelDangerousSettingsActive;

	private bool _previousVisibleState;

	private bool _clickedContinue;

	private void Update()
	{
		if (base.IsVisible != _previousVisibleState)
		{
			_previousVisibleState = base.IsVisible;
			if (base.IsVisible)
			{
				bool active = SavedGameManager.Instance.HasAtLeastOneSavedGame();
				ButtonContinueGame.SetActive(active);
				ButtonLoadGame.SetActive(active);
				_clickedContinue = false;
			}
		}
		if (base.IsVisible)
		{
			MainPanel.IsVisible = !PlayerManager.Instance.HybridPlayer1.UIManager.HasVisibleWindowRegisteredForBackButton;
			ButtonContinueComponent.Interactable = !_clickedContinue;
		}
	}

	protected override void OnShow()
	{
		GameVersion gameVersion = Settings.Get<GameVersion>();
		bool flag = Application.isEditor && gameVersion.DisplayNumberOfCommitsToPull && GitService.NumberOfCommitsBehind > 0;
		LabelCommitsToPull.gameObject.SetActive(flag);
		if (flag)
		{
			LabelCommitsToPull.SetParameters(GitService.NumberOfCommitsBehind.ToString());
		}
		LabelGameVersion.SetParameters(AssetManager.GetGameVersionNameAndNumericalPrefix(), AssetManager.GameVersion.ToString(), AssetManager.GameVersionHash);
		if (GitService.VersionIsIncorrect)
		{
			LabelGameVersion.TextColor = Color.red;
			LabelGameVersion.Text.text = "GIT NOT SETUP, VERSION " + GitService.GameVersion;
		}
		LabelDangerousSettingsActive.gameObject.SetActive(Application.isEditor);
		if (Application.isEditor)
		{
			string text = string.Empty;
			foreach (Type item in from type in Assembly.GetAssembly(typeof(SettingBase)).GetTypes()
				where type.IsClass && !type.IsAbstract && type.IsSubclassOf(typeof(SettingBase))
				select type)
			{
				FieldInfo[] fields = item.GetFields();
				foreach (FieldInfo fieldInfo in fields)
				{
					if (!Attribute.IsDefined(fieldInfo, typeof(DangerousAttribute)))
					{
						continue;
					}
					SettingBase obj = Settings.Get(item);
					object value = fieldInfo.GetValue(obj);
					Type fieldType = fieldInfo.FieldType;
					DangerousAttribute dangerousAttribute = Attribute.GetCustomAttribute(fieldInfo, typeof(DangerousAttribute)) as DangerousAttribute;
					if (fieldType == typeof(bool))
					{
						bool flag2 = (bool)value;
						if (dangerousAttribute.DangerousIfTrue && flag2)
						{
							text = text + item.Name + "." + fieldInfo.Name + Environment.NewLine;
						}
						else if (!dangerousAttribute.DangerousIfTrue && !flag2)
						{
							text = text + item.Name + "." + fieldInfo.Name + " should be true " + Environment.NewLine;
						}
					}
					else if (fieldType == typeof(float))
					{
						if ((float)value != dangerousAttribute.DangerousIfNotValue)
						{
							text = text + item.Name + "." + fieldInfo.Name + " should be " + dangerousAttribute.DangerousIfNotValue + Environment.NewLine;
						}
					}
					else if (fieldType == typeof(ulong) && (ulong)value != 0L)
					{
						text = text + item.Name + "." + fieldInfo.Name + " should be empty" + Environment.NewLine;
					}
				}
			}
			if (text != string.Empty)
			{
				text = "<size=150%>DO NOT MAKE A RELEASE BUILD WITH THIS:</size>\n" + text;
			}
			LabelDangerousSettingsActive.text = text;
		}
		if (PlayerPrefs.GetInt("HasSeenEarlyAccessWarningPopup") == 0)
		{
			PlayerPrefs.SetInt("HasSeenEarlyAccessWarningPopup", 1);
			UI.Get<UIEarlyAccessWarning>(base.PlayerOwnerIndex).Show();
		}
	}

	public void ClickedContinue()
	{
		_clickedContinue = true;
	}
}
