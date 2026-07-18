using UnityEngine;
using UnityEngine.UI;

public class UIGoals : UIWindow
{
	[Header("References")]
	public UIList GoalList;

	public GameObject LabelEmptyGoalList;

	public ParaToggle ShowCompletedLifeGoalsToggle;

	public RectTransform RectTransformToRefresh;

	[Header("Rewards")]
	public GameObject PanelRewards;

	public RectTransform RectRewards;

	public ParaButton RewardsButton;

	public UIList RewardsList;

	public GameObject RewardsBlocker;

	[Header("Request")]
	public GameObject RequestSection;

	public CharacterThumbnail RequesterThumbnail;

	public TranslatedText TalkToLabel;

	private bool _showCompletedGoals;

	private int _hoverFrames = 60;

	private int _lastNumberOfGoals;

	private bool _shouldRefresh;

	public ulong RequesterGUID { get; set; }

	protected override void OnShow()
	{
		base.OnShow();
		PanelRewards.SetActive(value: false);
		_showCompletedGoals = PlayerPrefs.GetInt("UIGoals_ShowCompletedLifeGoals", 0) == 1;
		ShowCompletedLifeGoalsToggle.IsOn = _showCompletedGoals;
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			GoalList.DeactivateAndPoolAllItems();
			return;
		}
		int num = 0;
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		bool flag = false;
		foreach (AssetCharacterGoalData goalsSaveDatum in character.Data.GoalsSaveData)
		{
			bool num2 = GoalsManager.Instance.AreAllRewardsCollectedFromGoal(character, goalsSaveDatum.GoalGUID);
			if (num2 && character.Data.TrackedGoal == goalsSaveDatum.GoalGUID)
			{
				GoalsManager.Instance.SetTrackedGoal(character, goalsSaveDatum.GoalGUID, track: false);
			}
			if (!num2 || _showCompletedGoals)
			{
				UIGoalItem itemAtIndex = GoalList.GetItemAtIndex<UIGoalItem>(num++);
				itemAtIndex.InitGoal(goalsSaveDatum.GoalGUID, character, this, null, goalsSaveDatum.OfferedBy);
				if (itemAtIndex.IsMouseHovered)
				{
					_hoverFrames = 60;
					itemAtIndex.ShowHover();
					flag = true;
				}
				goalsSaveDatum.HasBeenRead = true;
			}
		}
		GoalList.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
		if (_lastNumberOfGoals != num || _shouldRefresh)
		{
			RefreshLayout();
		}
		LabelEmptyGoalList.SetActive(num == 0);
		if (!flag && !RewardsButton.IsMouseHovered)
		{
			_hoverFrames--;
			if (_hoverFrames <= 0)
			{
				PanelRewards.SetActive(value: false);
			}
		}
		_lastNumberOfGoals = num;
	}

	public void ResetHover()
	{
		_hoverFrames = 0;
		PanelRewards.SetActive(value: false);
	}

	public void ToggleShowLifeGoals()
	{
		_showCompletedGoals = !_showCompletedGoals;
		PlayerPrefs.SetInt("UIGoals_ShowCompletedLifeGoals", _showCompletedGoals ? 1 : 0);
	}

	public void RefreshLayout()
	{
		RectTransform[] componentsInChildren = RectTransformToRefresh.GetComponentsInChildren<RectTransform>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(componentsInChildren[i]);
		}
		_shouldRefresh = false;
	}

	public void SetToRefresh()
	{
		_shouldRefresh = true;
	}

	public override void Back()
	{
		PlayerPrefs.Save();
		Hide();
	}

	public void ShowNPCOnMap()
	{
		HybridCameraFree freeCamera = PlayerManager.Instance.GetHybridPlayer(base.PlayerOwnerIndex).HybridCamera.FreeCamera;
		AssetCharacter character = AssetManager.Instance.GetCharacter(RequesterGUID);
		if (character.IsInImpostorLot)
		{
			UI.Get<UITownMap>(base.PlayerOwnerIndex).AddTemporaryCharacterToDisplay(character.GUID);
			Vector3 position = character.Data.Position + freeCamera.LookTarget.transform.right * -20f;
			freeCamera.ZoomTo(position, 1f);
		}
		else
		{
			Vector3 position2 = character.Data.Position + freeCamera.LookTarget.transform.right * -1f;
			freeCamera.ZoomTo(position2, 0.1f);
		}
	}
}
