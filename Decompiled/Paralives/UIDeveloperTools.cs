using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIDeveloperTools : UIWindow
{
	[Header("References")]
	public TextMeshProUGUI LabelName;

	public RectTransform ButtonChangeCurrentDeveloperTool;

	[Header("Window size adaptation")]
	public RectTransform Panel;

	public UIDeveloperToolWindowSizeData[] UIDeveloperToolWindowSizes;

	[Header("UI Panels")]
	public UICheatCommands UICheatCommands;

	public UISystemExecutionProfiler UISystemExecutionProfiler;

	public UIConsole UIConsole;

	public UIAudioProfiler UIAudioProfiler;

	public UICharactersProfiler UICharactersProfiler;

	private int _lastUIDeveloperToolWindowSize = -1;

	private int _lastDeveloperToolIndex = -1;

	public DeveloperTools CurrentDeveloperTools { get; private set; }

	public UIDeveloperToolWindowSize WindowSize { get; private set; }

	private void Awake()
	{
		if (PlayerPrefs.HasKey("CurrentDeveloperTools"))
		{
			CurrentDeveloperTools = (DeveloperTools)PlayerPrefs.GetInt("CurrentDeveloperTools");
		}
		if (PlayerPrefs.HasKey("CurrentWindowSize"))
		{
			WindowSize = (UIDeveloperToolWindowSize)PlayerPrefs.GetInt("CurrentWindowSize");
		}
	}

	public void UpdateAll()
	{
		UICheatCommands.UpdateScheduledCheatLabel();
		if (base.IsVisible)
		{
			UICheatCommands.IsVisible = CurrentDeveloperTools == DeveloperTools.CheatCommands;
			UISystemExecutionProfiler.IsVisible = CurrentDeveloperTools == DeveloperTools.SystemExecutionProfiler;
			UIConsole.IsVisible = CurrentDeveloperTools == DeveloperTools.Console;
			UIAudioProfiler.IsVisible = CurrentDeveloperTools == DeveloperTools.AudioProfiler;
			UICharactersProfiler.IsVisible = CurrentDeveloperTools == DeveloperTools.CharactersProfiler;
			if (CurrentDeveloperTools != (DeveloperTools)_lastDeveloperToolIndex)
			{
				LabelName.text = TranslationManager.Get("UIDeveloperTools_Header_" + CurrentDeveloperTools);
				_lastDeveloperToolIndex = (int)CurrentDeveloperTools;
			}
			UpdateWindowSize();
		}
	}

	private void UpdateWindowSize()
	{
		if (_lastUIDeveloperToolWindowSize == (int)WindowSize)
		{
			return;
		}
		_lastUIDeveloperToolWindowSize = (int)WindowSize;
		RectTransform rectTransform = null;
		UIDeveloperToolWindowSizeData[] uIDeveloperToolWindowSizes = UIDeveloperToolWindowSizes;
		foreach (UIDeveloperToolWindowSizeData uIDeveloperToolWindowSizeData in uIDeveloperToolWindowSizes)
		{
			if (uIDeveloperToolWindowSizeData.WindowSize == WindowSize)
			{
				rectTransform = uIDeveloperToolWindowSizeData.RectTransformValuesToCopy;
			}
		}
		if (rectTransform != null)
		{
			Panel.anchorMin = rectTransform.anchorMin;
			Panel.anchorMax = rectTransform.anchorMax;
			Panel.anchoredPosition = rectTransform.anchoredPosition;
			Panel.sizeDelta = rectTransform.sizeDelta;
		}
	}

	public void OnButtonChangeCurrentDeveloperTool()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		foreach (DeveloperTools developerTool in Enum.GetValues(typeof(DeveloperTools)))
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIDeveloperTools_Header_" + developerTool),
				ClickAction = delegate
				{
					OnSelectedDeveloperTool(developerTool);
				}
			});
		}
		UI.Get<UIContextMenuWidget>(base.PlayerOwnerIndex).Show(ButtonChangeCurrentDeveloperTool, itemSelectionMode: false, multiSelect: false, showSearchBox: false, string.Empty, placeVerticaly: true, switchDefaultDirection: false, list.ToArray());
	}

	private void OnSelectedDeveloperTool(DeveloperTools developerTools)
	{
		CurrentDeveloperTools = developerTools;
		PlayerPrefs.SetInt("CurrentDeveloperTools", (int)developerTools);
	}

	public void OnButtonToChangeWindowSizePressed()
	{
		int num = Enum.GetNames(typeof(UIDeveloperToolWindowSize)).Length;
		int num2 = (int)(WindowSize + 1);
		if (num2 >= num)
		{
			num2 = 0;
		}
		WindowSize = (UIDeveloperToolWindowSize)num2;
		PlayerPrefs.SetInt("CurrentWindowSize", num2);
	}

	public override void Back()
	{
		Hide();
	}
}
