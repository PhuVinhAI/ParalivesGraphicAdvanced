using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIGoalItemHeader : UIListItemBase
{
	[Header("References")]
	public GameObject ToggleButton;

	public Image ToggleButtonSprite;

	public TranslatedText LineLabel;

	public GameObject CompletedCheck;

	public GameObject BottomLine;

	public Image Background;

	public GameObject ButtonClaimRewards;

	public TooltipOpenerSimple PinGoalTooltip;

	public Image PinGoalImage;

	public Color ColorTracked;

	public Color ColorUntracked;

	public GameObject HorizontalLayoutButtons;

	[Header("Toggle Button")]
	public Sprite Unfolded;

	public Sprite Folded;

	private bool _isGoalName;

	private UIGoalItem _goalItem;

	public void RefreshGoalHeader(string key, bool allRewardsCollected, bool goalCompleted, bool isUnfolded, UIGoalItem goalItem, bool showClaimRewards, bool isFromOfferedRequest, bool isTracked = false, ulong targetCharacter = 0uL)
	{
		LineLabel.Key = key;
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(targetCharacter);
		if (characterByGUID != null)
		{
			LineLabel.SetParameters(characterByGUID.Data.FullName);
		}
		CompletedCheck.SetActive(allRewardsCollected);
		ToggleButton.SetActive(value: true);
		ToggleButtonSprite.sprite = (isUnfolded ? Unfolded : Folded);
		_goalItem = goalItem;
		BottomLine.SetActive(isUnfolded);
		Background.fillAmount = 0f;
		bool flag = (isFromOfferedRequest ? Settings.Get<Goals>().GetGoalByGUID(goalItem.GoalGUID) : Settings.Get<Goals>().GetGoalByGUID(goalItem.RequestGUID)).GoalType == GoalType.Request;
		ButtonClaimRewards.SetActive(showClaimRewards && !allRewardsCollected && goalCompleted && !flag);
		PinGoalTooltip.TranslationKeyOfTextToShow = (isTracked ? "UIGoals_UntrackGoal" : "UIGoals_TrackGoal");
		PinGoalImage.color = (isTracked ? ColorTracked : ColorUntracked);
		PinGoalTooltip.gameObject.SetActive(!(allRewardsCollected && goalCompleted));
		HorizontalLayoutButtons.SetActive(isFromOfferedRequest);
	}

	public void ToggleUnfolding()
	{
		_goalItem.IsUnfolded = !_goalItem.IsUnfolded;
		_goalItem.HasJustToggled = true;
		UI.Get<UIGoals>(0).SetToRefresh();
		if (_goalItem.IsUnfolded)
		{
			Settings.Get<Audio>().LiveMode.AudioMenuTabsOpen.Play();
		}
		else
		{
			Settings.Get<Audio>().LiveMode.AudioMenuTabsClose.Play();
		}
	}
}
