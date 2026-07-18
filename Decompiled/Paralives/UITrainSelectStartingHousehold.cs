using UnityEngine;

public class UITrainSelectStartingHousehold : UIWindow
{
	public UITrainHouseholdInfoPanel UITrainHouseholdInfoPanel;

	public GameObject PanelHeader;

	private void Update()
	{
		if (base.IsVisible)
		{
			BlockPlayerActionWhenShown = UITrainHouseholdInfoPanel.IsVisible;
			PanelHeader.SetActive(!UITrainHouseholdInfoPanel.IsVisible);
		}
	}

	public void RefreshAndShowInfoPanel(AssetHousehold household)
	{
		UITrainHouseholdInfoPanel.Refresh(base.PlayerOwnerIndex, household);
		UITrainHouseholdInfoPanel.Show();
		StopOtherStoryboards();
		if (household.Data.IntroStoryBoard != 0L)
		{
			StoryboardManager.Instance.Play(household.Data.IntroStoryBoard);
		}
	}

	public void OnButtonCreateNewHousehold()
	{
		HouseholdManager.Instance.CreateNewHousehold(base.PlayerOwnerIndex);
		StopOtherStoryboards();
	}

	public bool IsInfoPanelVisible()
	{
		return UITrainHouseholdInfoPanel.IsVisible;
	}

	public void HideInfoPanel()
	{
		if (UITrainHouseholdInfoPanel.IsVisible)
		{
			UITrainHouseholdInfoPanel.Back();
		}
	}

	private void StopOtherStoryboards()
	{
		foreach (AssetHousehold allHousehold in HouseholdManager.Instance.AllHouseholds)
		{
			if (allHousehold.Data.IntroStoryBoard != 0L)
			{
				StoryboardManager.Instance.Stop(allHousehold.Data.IntroStoryBoard);
			}
		}
	}
}
