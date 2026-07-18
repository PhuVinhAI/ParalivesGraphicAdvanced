using System.Collections.Generic;
using System.Threading;
using Setting;

public class SettingSearchManager : RequestManagerBase<SettingSearchRequest>
{
	public static SettingSearchManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public int CreateDirectRequest(ulong GUID, SettingSearchRequest.SearchCompleted onSearchCompleted)
	{
		UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileLoadingFullScreen, TranslationManager.Get("UIPrompt_Searching"));
		SettingSearchRequest settingSearchRequest = CreateRequest();
		settingSearchRequest.SearchGUID = GUID;
		settingSearchRequest.OnSearchCompleted += onSearchCompleted;
		return settingSearchRequest.RequestID;
	}

	public int CreateRequest(ulong GUID, string searchType)
	{
		UISettingSearchReferences uISettingSearchReferences = UI.Get<UISettingSearchReferences>(0);
		uISettingSearchReferences.Init(GUID, searchType);
		SettingSearchRequest settingSearchRequest = CreateRequest();
		settingSearchRequest.SearchGUID = GUID;
		settingSearchRequest.OnSearchCompleted += uISettingSearchReferences.OnSearchCompleted;
		return settingSearchRequest.RequestID;
	}

	protected override void UpdateRequest(SettingSearchRequest request)
	{
		if (request.Phase == SettingSearchRequestPhase.Started)
		{
			request.CurrentThread = new Thread(request.SearchReference);
			request.CurrentThread.Start();
			request.Phase = SettingSearchRequestPhase.Searching;
		}
		if (request.Phase == SettingSearchRequestPhase.Ending)
		{
			request.OnSearchCompletedCallback();
			request.Phase = SettingSearchRequestPhase.Ended;
		}
	}

	protected override bool IsCompleted(SettingSearchRequest request)
	{
		return request.Phase == SettingSearchRequestPhase.Ended;
	}

	public void OpenControlPanel(string searchLine)
	{
		UI.Get<UIModEditor>(0).Show();
		string[] array = searchLine.Split('>');
		UIControlPanel uIControlPanel = UI.Get<UIControlPanel>(0);
		uIControlPanel.Show();
		ControlPanelCategoryItem[] categories = Settings.Get<ControlPanel>().Categories;
		for (int i = 0; i < categories.Length; i++)
		{
			SettingItem[] items = categories[i].Items;
			foreach (SettingItem settingItem in items)
			{
				SettingClass[] classesToInclude = settingItem.ClassesToInclude;
				for (int k = 0; k < classesToInclude.Length; k++)
				{
					string text = classesToInclude[k].ClassName;
					if (!text.CustomStartsWith("Setting."))
					{
						text = "Setting." + text;
					}
					if (text == array[0])
					{
						uIControlPanel.SetCurrentSettingItem(settingItem);
						uIControlPanel.UIInspector.FromSettingSearch = true;
						uIControlPanel.UIInspector.UnfoldSearchStack = new List<string>();
						uIControlPanel.UIInspector.UnfoldSearchStack.AddRange(array);
						uIControlPanel.UIInspector.UnfoldSearchStack.RemoveAt(0);
						return;
					}
				}
			}
		}
		UI.Get<UIFloatingText>().HideAllItems();
	}
}
