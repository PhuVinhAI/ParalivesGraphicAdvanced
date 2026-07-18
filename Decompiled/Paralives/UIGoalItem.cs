using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UIGoalItem : UIListItemBase
{
	[Header("References")]
	public UIGoalItemHeader Header;

	public UIGoalOfferedLine GoalOffered;

	public UIList GoalItemLines;

	public GameObject UIGoalSharedBy;

	public SmallCharacterThumbnailList GoalSharedByCharactersList;

	public GameObject ButtonCancel;

	private UIGoals _ui;

	private ulong _requesterGUID;

	private AssetCharacter _character;

	private ulong _lastGoalGUID;

	private ulong _lastCharacterGUID;

	private List<ulong> _alreadyChecked = new List<ulong>();

	private bool _wasUnfoldedLastFrame = true;

	public bool IsUnfolded { get; set; } = true;

	public bool HasJustToggled { get; set; }

	public bool ShouldForceRefresh { get; set; }

	public ulong GoalGUID { get; private set; }

	public ulong RequestGUID { get; private set; }

	public void InitGoal(ulong goalGUID, AssetCharacter character, UIGoals ui, UISkillsInProgressAndUpcomingEvents uiSkillsInProgress, ulong requesterGUID)
	{
		GoalGUID = goalGUID;
		_character = character;
		bool flag = false;
		if (GoalGUID != _lastGoalGUID || _character.GUID != _lastCharacterGUID)
		{
			ShouldForceRefresh = true;
			_alreadyChecked.Clear();
			flag = true;
			_lastGoalGUID = goalGUID;
			_lastCharacterGUID = _character.GUID;
		}
		_ui = ui;
		RequestGUID = 0uL;
		_requesterGUID = requesterGUID;
		GoalOffered.gameObject.SetActive(value: false);
		Goal goalByGUID = Settings.Get<Goals>().GetGoalByGUID(GoalGUID);
		if (goalByGUID == null || _character == null)
		{
			return;
		}
		bool allRewardsCollected = GoalsManager.Instance.AreAllRewardsCollectedFromGoal(_character, GoalGUID);
		bool flag2 = GoalsManager.Instance.IsGoalCompleted(_character, GoalGUID);
		bool showClaimRewards = uiSkillsInProgress == null;
		AssetCharacterGoalData goalDataFromGoalGUID = GoalsManager.Instance.GetGoalDataFromGoalGUID(character, GoalGUID);
		Header.RefreshGoalHeader("Goal_" + goalByGUID.DisplayName, allRewardsCollected, flag2, IsUnfolded, this, showClaimRewards, isFromOfferedRequest: true, _character.Data.TrackedGoal == goalGUID, goalDataFromGoalGUID.TargetCharacter);
		bool flag3 = goalByGUID.GoalType != GoalType.LifeGoal || !GoalsManager.Instance.IsGoalCompleted(_character, GoalGUID);
		ButtonCancel.SetActive(base.IsMouseHovered && flag3 && uiSkillsInProgress == null && !flag2);
		int index = 0;
		if (IsUnfolded)
		{
			GoalObjective[] objectives = goalByGUID.Objectives;
			foreach (GoalObjective goalObjective in objectives)
			{
				AssetCharacterGoalObjectiveData goalObjectiveData = GoalsManager.Instance.GetGoalObjectiveData(character, goalGUID, goalObjective.GUID);
				bool flag4 = GoalsManager.Instance.GetGoalObjectiveProgress(goalObjective, goalObjectiveData) >= 1f;
				bool animateIfMet = true;
				if (flag && flag4)
				{
					_alreadyChecked.Add(goalGUID);
				}
				foreach (ulong item in _alreadyChecked)
				{
					if (item == goalGUID)
					{
						animateIfMet = false;
					}
				}
				if (_wasUnfoldedLastFrame != IsUnfolded || uiSkillsInProgress == null)
				{
					animateIfMet = false;
				}
				GoalItemLines.GetItemAtIndex<UIGoalItemLine>(index++).RefreshGoalLine(playerIndex: (uiSkillsInProgress == null) ? _ui.PlayerOwnerIndex : uiSkillsInProgress.PlayerOwnerIndex, character: _character, goalGUID: GoalGUID, objective: goalObjective, isFromUIOfferedRequests: false, animateIfMet: animateIfMet);
			}
		}
		_wasUnfoldedLastFrame = IsUnfolded;
		GoalItemLines.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		if (goalByGUID.IsHouseholdGoal)
		{
			List<AssetCharacter> householdCharactersSharingThisGoal = GetHouseholdCharactersSharingThisGoal(_character, GoalGUID);
			GoalSharedByCharactersList.UpdateCharacters(householdCharactersSharingThisGoal);
			UIGoalSharedBy.SetActive(householdCharactersSharingThisGoal.Count > 1 && IsUnfolded);
		}
		else
		{
			UIGoalSharedBy.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (_ui == null || !_ui.IsVisible)
		{
			return;
		}
		foreach (UIGoalItemLine currentItem in GoalItemLines.CurrentItems)
		{
			if (currentItem.ButtonShowHelpFocusable.IsMouseHovered || currentItem.ButtonShowOnMapFocusable.IsMouseHovered)
			{
				_ui.ResetHover();
			}
		}
	}

	public void InitOfferedRequest(ulong requestGUID, ulong requesterGUID, AssetCharacter character)
	{
		RequestGUID = requestGUID;
		_requesterGUID = requesterGUID;
		_character = character;
		GoalGUID = 0uL;
		UIGoalSharedBy.SetActive(value: false);
		Goal goalByGUID = Settings.Get<Goals>().GetGoalByGUID(RequestGUID);
		if (goalByGUID == null || _character == null)
		{
			return;
		}
		Header.RefreshGoalHeader("Goal_" + goalByGUID.DisplayName, allRewardsCollected: false, goalCompleted: false, IsUnfolded, this, showClaimRewards: false, isFromOfferedRequest: false, isTracked: false, 0uL);
		int index = 0;
		if (IsUnfolded)
		{
			GoalObjective[] objectives = goalByGUID.Objectives;
			foreach (GoalObjective objective in objectives)
			{
				GoalItemLines.GetItemAtIndex<UIGoalItemLine>(index++).RefreshGoalLine(_character, -1, GoalGUID, objective, isFromUIOfferedRequests: true);
			}
		}
		GoalItemLines.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		GoalOffered.gameObject.SetActive(IsUnfolded);
		if (IsUnfolded)
		{
			GoalOffered.RefreshOfferedLine(_requesterGUID, "GoalDescription_" + goalByGUID.Description);
			GoalOffered.transform.SetAsLastSibling();
		}
	}

	public void ShowHover()
	{
		if (RequestGUID != 0L)
		{
			return;
		}
		Goals goals = Settings.Get<Goals>();
		Wants wants = Settings.Get<Wants>();
		Goal goalByGUID = goals.GetGoalByGUID(GoalGUID);
		if (goalByGUID == null || _character == null)
		{
			_ui.PanelRewards.SetActive(value: false);
			return;
		}
		List<GoalReward> rewards = goalByGUID.GetRewards();
		if (rewards.Count == 0)
		{
			_ui.PanelRewards.SetActive(value: false);
			return;
		}
		bool flag = GoalsManager.Instance.IsGoalCompleted(_character, GoalGUID);
		_ui.RewardsBlocker.SetActive(!flag || goalByGUID.GoalType == GoalType.Request);
		_ui.PanelRewards.SetActive(value: true);
		_ui.PanelRewards.transform.SetParent(base.transform);
		_ui.RectRewards.anchoredPosition = new Vector2(720f, 0f);
		_ui.PanelRewards.transform.SetParent(_ui.Content.transform);
		_ui.PanelRewards.transform.SetAsFirstSibling();
		int index = 0;
		foreach (GoalReward item in rewards)
		{
			UIGiftItem itemAtIndex = _ui.RewardsList.GetItemAtIndex<UIGiftItem>(index++);
			itemAtIndex.ClearDelegate();
			itemAtIndex.OnUIGiftItemOpened += OnClaimReward;
			bool isOpened = GoalsManager.Instance.IsGoalRewardClaimed(_character, GoalGUID, item.GUID);
			if (item.RewardType == GoalRewardType.Experience)
			{
				int wantPersonalityTierByGUID = wants.GetWantPersonalityTierByGUID(item.ExperienceReward);
				itemAtIndex.InitExperience(wantPersonalityTierByGUID, isOpened, item.GUID, letOtherScriptGiveReward: true);
			}
			if (item.RewardType == GoalRewardType.Item)
			{
				itemAtIndex.InitItem(item.ItemRewarded, isOpened, item.GUID, letOtherScriptGiveReward: true);
			}
			if (item.RewardType == GoalRewardType.Money)
			{
				itemAtIndex.InitMoney(item.MoneyAmountRewarded, isOpened, item.GUID, letOtherScriptGiveReward: true);
			}
			if (item.RewardType == GoalRewardType.RelationshipLabelLevel)
			{
				itemAtIndex.InitRelationshipLabel(item.RelationshipLabel, isOpened, item.GUID, letOtherScriptGiveReward: true);
			}
		}
		_ui.RewardsList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		_ui.RequestSection.SetActive(flag && goalByGUID.GoalType == GoalType.Request);
		if (flag && goalByGUID.GoalType == GoalType.Request)
		{
			_ui.RequesterGUID = _requesterGUID;
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(_requesterGUID);
			_ui.RequesterThumbnail.InitCharacter(characterByGUID);
			string text = ((characterByGUID == null) ? "Unknown requester" : characterByGUID.Data.FullName);
			_ui.TalkToLabel.SetParameters(text);
		}
	}

	public void OnClickPin()
	{
		List<AssetCharacter> householdCharactersSharingThisGoal = GetHouseholdCharactersSharingThisGoal(_character, GoalGUID);
		bool flag = _character.Data.TrackedGoal != GoalGUID;
		foreach (AssetCharacter item in householdCharactersSharingThisGoal)
		{
			GoalsManager.Instance.SetTrackedGoal(item, GoalGUID, flag);
		}
		if (flag)
		{
			Settings.Get<Audio>().LiveMode.AudioWantPin.Play();
		}
		else
		{
			Settings.Get<Audio>().LiveMode.AudioWantUnpin.Play();
		}
	}

	public void OnClickClaimRewards()
	{
		bool flag = GoalsManager.Instance.IsGoalCompleted(_character, GoalGUID);
		bool flag2 = true;
		Goal goalByGUID = Settings.Get<Goals>().GetGoalByGUID(GoalGUID);
		if (goalByGUID == null)
		{
			return;
		}
		foreach (GoalReward reward in goalByGUID.GetRewards())
		{
			if (!GoalsManager.Instance.IsGoalRewardClaimed(_character, GoalGUID, reward.GUID))
			{
				flag2 = false;
			}
		}
		if (!flag || flag2)
		{
			return;
		}
		List<GoalReward> rewards = goalByGUID.GetRewards();
		if (rewards == null)
		{
			return;
		}
		foreach (GoalReward item in rewards)
		{
			if (!GoalsManager.Instance.IsGoalRewardClaimed(_character, GoalGUID, item.GUID))
			{
				OnClaimReward(item.GUID);
			}
		}
	}

	private void OnClaimReward(ulong rewardGUID)
	{
		GoalReward goalReward = null;
		foreach (GoalReward reward in Settings.Get<Goals>().GetGoalByGUID(GoalGUID).GetRewards())
		{
			if (reward.GUID == rewardGUID)
			{
				goalReward = reward;
			}
		}
		if (goalReward == null)
		{
			return;
		}
		Wants wants = Settings.Get<Wants>();
		if (goalReward.RewardType == GoalRewardType.Money)
		{
			MoneyManager.Instance.ChangeMoney(goalReward.MoneyAmountRewarded, 0, "OnClaimReward", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\UI\\Menus\\UIGoalItem.cs", 274);
		}
		if (goalReward.RewardType == GoalRewardType.Item)
		{
			InventoryManager.Instance.AddToInventory(goalReward.ItemRewarded, 0uL);
		}
		foreach (AssetCharacter item in GetHouseholdCharactersSharingThisGoal(_character, GoalGUID))
		{
			if (goalReward.RewardType == GoalRewardType.Experience)
			{
				PersonalityManager.Instance.AddPersonalityExperience(item, wants.GetWantPersonalityTierByGUID(goalReward.ExperienceReward));
			}
			GoalsManager.Instance.ClaimGoalReward(item, GoalGUID, rewardGUID);
			CheckForBuddyLabelReward(item, rewardGUID);
		}
	}

	private void CheckForBuddyLabelReward(AssetCharacter character, ulong rewardGUID)
	{
		Goal goalByGUID = Settings.Get<Goals>().GetGoalByGUID(GoalGUID);
		if (goalByGUID == null || character == null)
		{
			return;
		}
		foreach (GoalReward reward in goalByGUID.GetRewards())
		{
			if (reward.GUID != rewardGUID || reward.RewardType != GoalRewardType.RelationshipLabelLevel || !reward.UsesGoalWantRequirementToGiveLabelToNonRequestNPCs)
			{
				continue;
			}
			List<ulong> list = new List<ulong>();
			GoalObjective[] objectives = goalByGUID.Objectives;
			foreach (GoalObjective goalObjective in objectives)
			{
				if (!goalObjective.UsesThisRequirementToGiveLabels)
				{
					continue;
				}
				AssetCharacterWantData assetCharacterWantData = new AssetCharacterWantData();
				foreach (AssetCharacterGoalData goalsSaveDatum in character.Data.GoalsSaveData)
				{
					if (goalsSaveDatum.GoalGUID != GoalGUID)
					{
						continue;
					}
					foreach (AssetCharacterGoalObjectiveData objective in goalsSaveDatum.Objectives)
					{
						if (objective.GUID == goalObjective.GUID)
						{
							assetCharacterWantData = objective.WantData;
						}
					}
				}
				ContextRequirement[] fulfillmentRequirements = goalObjective.FulfillmentRequirements;
				foreach (ContextRequirement requirement in fulfillmentRequirements)
				{
					(bool, List<ulong>, bool) tuple = ContextEvaluationManager.Instance.EvaluateCharacters(requirement, new ContextData
					{
						TimeSince = assetCharacterWantData.Timestamp,
						CharacterGUID = character.GUID,
						OtherCharacterGUID = assetCharacterWantData.CharacterTargetGUID
					});
					if (tuple.Item1)
					{
						list.AddRangeUnique(tuple.Item2);
					}
				}
			}
			foreach (ulong item in list)
			{
				RelationshipManager.Instance.UnlockLabel(character.GUID, item, reward.RelationshipLabel, canAddInverseLabels: true);
			}
		}
	}

	public void OnRequestAccepted()
	{
		if (Settings.Get<Goals>().GetGoalByGUID(RequestGUID).IsHouseholdGoal)
		{
			GoalsManager.Instance.AddGoalToHouseholdCharacters(_character.Household, RequestGUID, _requesterGUID, 0uL);
		}
		else
		{
			GoalsManager.Instance.AddGoalToCharacter(_character, RequestGUID, _requesterGUID, 0uL);
		}
		GoalsManager.Instance.RemoveRequest(RequestGUID, _requesterGUID);
		GoalItemLines.DeactivateAndPoolAllItems();
	}

	public void OnCancel()
	{
		Goal goalByGUID = Settings.Get<Goals>().GetGoalByGUID(GoalGUID);
		string text = TranslationManager.Get("Goal_" + goalByGUID.DisplayName);
		List<AssetCharacter> charactersSharingThisGoal = GetHouseholdCharactersSharingThisGoal(_character, GoalGUID);
		if (charactersSharingThisGoal.Count > 1)
		{
			UI.Get<UIPrompt>(_ui.PlayerOwnerIndex).ShowYesNo(TranslationManager.Get("UIGoalItem_CancelTitle", text), TranslationManager.Get("UIGoalItem_CancelMessageSharedGoal"), delegate
			{
				CancelRequest(charactersSharingThisGoal);
			}, defaultIsYes: true, null, 0uL, 0uL);
		}
		else
		{
			UI.Get<UIPrompt>(_ui.PlayerOwnerIndex).ShowYesNo(TranslationManager.Get("UIGoalItem_CancelTitle", text), TranslationManager.Get("UIGoalItem_CancelMessage"), delegate
			{
				CancelRequest(charactersSharingThisGoal);
			}, defaultIsYes: true, null, 0uL, 0uL);
		}
	}

	private void CancelRequest(List<AssetCharacter> characters)
	{
		foreach (AssetCharacter character in characters)
		{
			GoalsManager.Instance.CancelRequestOrGoal(character, GoalGUID, _requesterGUID);
		}
	}

	private List<AssetCharacter> GetHouseholdCharactersSharingThisGoal(AssetCharacter character, ulong goalGUID)
	{
		Goal goalByGUID = Settings.Get<Goals>().GetGoalByGUID(goalGUID);
		List<AssetCharacter> list = new List<AssetCharacter>();
		list.Add(character);
		if (!goalByGUID.IsHouseholdGoal)
		{
			return list;
		}
		foreach (ulong character2 in character.Household.Data.Characters)
		{
			if (character2 == character.GUID)
			{
				continue;
			}
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(character2);
			foreach (AssetCharacterGoalData goalsSaveDatum in characterByGUID.Data.GoalsSaveData)
			{
				if (goalsSaveDatum.GoalGUID == goalByGUID.GUID)
				{
					list.Add(characterByGUID);
					break;
				}
			}
		}
		return list;
	}
}
