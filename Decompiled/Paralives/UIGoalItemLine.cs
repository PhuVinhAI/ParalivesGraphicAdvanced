using Paralives.UIAnimations;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIGoalItemLine : UIListItemBase
{
	[Header("References")]
	public TranslatedText LineLabel;

	public Image CompletedBorder;

	public Image CompletedCheck;

	public GameObject ButtonShowOnMap;

	public GameObject ButtonShowHelp;

	public Focusable ButtonShowOnMapFocusable;

	public Focusable ButtonShowHelpFocusable;

	public AudioContainerReference AudioObjectiveCompleted;

	public AnimationPulseScale CompletionAnimation;

	public Color CompletionUncheckedColor;

	public Color CompletionCheckedColor;

	public GameObject ProgressionBar;

	public RectTransform ImageProgressionFilled;

	public float ImageProgressionMinWidth;

	public float ImageProgressionMaxWidth;

	private UIGoalItem _goalItem;

	private GoalObjective _objective;

	private int _playerIndex;

	private AssetCharacter _character;

	private bool _objectiveMetLastFrame;

	public void RefreshGoalLine(AssetCharacter character, int playerIndex, ulong goalGUID, GoalObjective objective, bool isFromUIOfferedRequests, bool animateIfMet = false)
	{
		ButtonShowOnMap.SetActive(!isFromUIOfferedRequests && (objective.LotTypeToZoomIn != 0L || objective.LotCompanyToZoomIn != 0L || objective.LotGUIDToZoomIn != 0));
		ButtonShowHelp.SetActive(!isFromUIOfferedRequests && objective.HelpOutcome != null && objective.HelpOutcome.Type != OutcomeType.None);
		_playerIndex = playerIndex;
		_objective = objective;
		_character = character;
		string translationKey = objective.TranslationKey;
		string[] parameters = new string[0];
		AssetCharacterGoalObjectiveData goalObjectiveData = GoalsManager.Instance.GetGoalObjectiveData(character, goalGUID, objective.GUID);
		float num = (isFromUIOfferedRequests ? 0f : GoalsManager.Instance.GetGoalObjectiveProgress(objective, goalObjectiveData));
		bool flag = num >= 1f;
		if (objective.ObjectiveType == GoalObjectiveType.Want)
		{
			if (!isFromUIOfferedRequests)
			{
				flag = goalObjectiveData.WantData.Status == AssetCharacterWantStatus.Completed;
				if (goalObjectiveData.WantData.CharacterTargetGUID != 0L)
				{
					AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(goalObjectiveData.WantData.CharacterTargetGUID);
					if (characterByGUID != null)
					{
						parameters = new string[2]
						{
							character.Data.FullName,
							characterByGUID.Data.FullName
						};
					}
				}
			}
			LineLabel.SetBaseParameters(objective.DisplayNameParameters);
			LineLabel.Key = translationKey;
			LineLabel.SetParameters(parameters);
		}
		if (objective.ObjectiveType == GoalObjectiveType.Money)
		{
			parameters = new string[1] { objective.MoneyAmount.ToString() };
			LineLabel.Key = translationKey;
			LineLabel.SetBaseParametersOff();
			LineLabel.SetParameters(parameters);
		}
		if (objective.ObjectiveType == GoalObjectiveType.Item || objective.ObjectiveType == GoalObjectiveType.SkinnedItem)
		{
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(objective.ItemGUID);
			string key = ((objective.ItemAmount > 1) ? "UIGoals_ObjectiveIsMultipleItems" : "UIGoals_ObjectiveIsItem");
			string text = (objective.UseObjectiveDisplayNameAsDescription ? TranslationManager.Get(objective.TranslationKey) : TranslationManager.Get(ItemManager.Instance.GetSkinnedDisplayName(itemByGUID, objective.SkinGUID)));
			parameters = new string[2]
			{
				$"{objective.ItemAmount}",
				text
			};
			LineLabel.Key = key;
			LineLabel.SetBaseParametersOff();
			LineLabel.SetParameters(parameters);
		}
		CompletedCheck.gameObject.SetActive(flag && !isFromUIOfferedRequests);
		CompletedBorder.gameObject.SetActive(!isFromUIOfferedRequests);
		CompletedBorder.color = (flag ? CompletionCheckedColor : CompletionUncheckedColor);
		CompletedCheck.color = (flag ? CompletionCheckedColor : CompletionUncheckedColor);
		if (objective.ShowProgressionBar)
		{
			ImageProgressionFilled.sizeDelta = new Vector2(num * (ImageProgressionMaxWidth - ImageProgressionMinWidth) + ImageProgressionMinWidth, ImageProgressionFilled.sizeDelta.y);
		}
		ImageProgressionFilled.gameObject.SetActive(num > 0f);
		ProgressionBar.SetActive(objective.ShowProgressionBar && !isFromUIOfferedRequests);
		if (!isFromUIOfferedRequests && flag && !_objectiveMetLastFrame && animateIfMet)
		{
			AudioObjectiveCompleted.PlayAudioContainer();
			CompletionAnimation.Play();
		}
		_objectiveMetLastFrame = flag;
	}

	public void OnClickHelp()
	{
		OutcomeData data = new OutcomeData
		{
			CharacterGUID = _character.GUID,
			PlayerIndex = _playerIndex
		};
		OutcomeManager.Instance.ProcessOutcome(_objective.HelpOutcome, data);
	}

	public void OnClickShowOnMap()
	{
		AssetLot assetLot = null;
		assetLot = ((_objective.LotTypeToZoomIn != 0L) ? LotManager.Instance.GetFirstLotFromLotType(_objective.LotTypeToZoomIn) : ((_objective.LotCompanyToZoomIn == 0L) ? LotManager.Instance.GetLotByGUID(_objective.LotGUIDToZoomIn) : LotManager.Instance.GetLotFromCompany(_objective.LotCompanyToZoomIn)));
		if (assetLot == null)
		{
			LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(_objective.LotGUIDToZoomIn);
			if (lotPerimeterZoneObjectByGUID != null && lotPerimeterZoneObjectByGUID.IsUsingProxyPremadeLot)
			{
				assetLot = LotManager.Instance.GetLotByGUID(lotPerimeterZoneObjectByGUID.ProxyPremadeLotGUID);
			}
		}
		LotManager.Instance.ZoomToMiddleOfLot(assetLot, _playerIndex);
	}
}
