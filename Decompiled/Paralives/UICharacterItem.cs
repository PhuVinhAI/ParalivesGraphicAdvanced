using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UICharacterItem : UICharacterListItem
{
	[Header("References")]
	public RectTransform RectTransformSelectedCharacter;

	public RectTransform RectTransformThumbnail;

	public Transform TransformSelectedCharacter;

	public Image ImageSelectedCharacter;

	public GameObject ImageCharacterIsCurrentCameraFollowTarget;

	public RectTransform RectTransformContent;

	public ParaButtonAnimationScale AnimationScale;

	public GameObject GoHomeButton;

	[Header("Together Cards")]
	public UIOfferedTogetherCards OfferedTogetherCards;

	public UIResults TogetherCardResults;

	private bool _wasSelected;

	private float _lastClickTimeForDoubleClick;

	public AssetCharacter Character { get; set; }

	public override bool UpdateItem(AssetCharacter character, UICharacters ui)
	{
		Character = character;
		_ui = ui;
		bool flag = character.GetSelectingPlayer() == base.PlayerIndex;
		Player player = PlayerManager.Instance.Players[base.PlayerIndex];
		GameStates state = player.State;
		bool flag2 = !ui.IsTogetherCardsMode && !ui.IsShowingOutcomes && flag && (state == GameStates.LiveMode || state == GameStates.CharacterCreator);
		AnimationScale.enabled = !ui.IsTogetherCardsMode && !ui.IsShowingOutcomes;
		Thumbnail.InitCharacter(character);
		if (ImageSelectedCharacter != null)
		{
			ImageSelectedCharacter.color = new Color(0.9294118f, 0.9686275f, 1f, flag2 ? 1f : 0f);
		}
		if (flag2)
		{
			Random.InitState((int)character.GUID);
			TransformSelectedCharacter.localEulerAngles = new Vector3(0f, 0f, Random.Range(-4f, 4f));
			Random.InitState(ParaTime.DateTimeNowTicks);
			RectTransformSelectedCharacter.offsetMin = new Vector2(-5f, -25f);
			RectTransformSelectedCharacter.offsetMax = new Vector2(5f, 5f);
			RectTransformThumbnail.offsetMin = new Vector2(5f, 30f);
			RectTransformThumbnail.offsetMax = new Vector2(-5f, -5f);
			RectTransformContent.anchoredPosition = new Vector2(0f, 100f);
		}
		else
		{
			TransformSelectedCharacter.localEulerAngles = new Vector3(0f, 0f, 0f);
			RectTransform rectTransformSelectedCharacter = RectTransformSelectedCharacter;
			Vector2 offsetMin = (RectTransformSelectedCharacter.offsetMax = Vector2.zero);
			rectTransformSelectedCharacter.offsetMin = offsetMin;
			RectTransform rectTransformThumbnail = RectTransformThumbnail;
			offsetMin = (RectTransformThumbnail.offsetMax = Vector2.zero);
			rectTransformThumbnail.offsetMin = offsetMin;
			RectTransformContent.anchoredPosition = new Vector2(0f, 75f);
		}
		base.IsOn = flag2;
		ImageCharacterIsCurrentCameraFollowTarget.SetActive(Character.GUID == player.CameraCurrentCharacterFollowTarget);
		CameraFollowTargetButton.SetActive(base.IsMouseHovered && !_ui.IsInTargetCharacterSelectionMode && Character.GUID != player.CameraCurrentCharacterFollowTarget && PlayerManager.Instance.GetHybridPlayer(base.PlayerIndex).Player.State != GameStates.CharacterCreator);
		Interactions interactions = Settings.Get<Interactions>();
		InteractionUnit interactionByGUID = interactions.GetInteractionByGUID(interactions.GoHomeInteraction);
		bool flag3 = base.IsMouseHovered && !_ui.IsInTargetCharacterSelectionMode && PlayerManager.Instance.GetHybridPlayer(base.PlayerIndex).Player.State == GameStates.LiveMode;
		if (interactionByGUID != null && flag3 && !player.IsInIntro)
		{
			bool flag4 = CharacterManager.Instance.CharacterHasCharacterRequirement(Character.GUID, interactionByGUID.CharacterRequirement);
			bool flag5 = true;
			if (interactionByGUID.InteractionUsabilityRules != null)
			{
				InteractionUsabilityRule[] interactionUsabilityRules = interactionByGUID.InteractionUsabilityRules;
				foreach (InteractionUsabilityRule interactionUsabilityRule in interactionUsabilityRules)
				{
					if (!ContextEvaluationManager.Instance.Evaluate(interactionUsabilityRule.Requirement, new ContextData
					{
						CharacterGUID = Character.GUID
					}))
					{
						flag5 = false;
						break;
					}
				}
			}
			GoHomeButton.SetActive(flag5 && flag4);
		}
		else
		{
			GoHomeButton.SetActive(value: false);
		}
		bool result = _wasSelected != flag;
		_wasSelected = flag;
		return result;
	}

	protected override void OnListItemClicked()
	{
		if (GreyedOut.activeInHierarchy)
		{
			return;
		}
		UICreateCharacterFromGenetics uICreateCharacterFromGenetics = UI.Get<UICreateCharacterFromGenetics>(_ui.PlayerOwnerIndex);
		if (uICreateCharacterFromGenetics.IsVisible)
		{
			uICreateCharacterFromGenetics.OnClickCancel();
		}
		base.OnListItemClicked();
		if (_ui.IsInTargetCharacterSelectionMode)
		{
			_ui.OnCharacterSelection(base.CharacterGUID);
			return;
		}
		PlayerSelectionManager.TrySelect(base.PlayerIndex, base.CharacterGUID, !_ui.IsTogetherCardsMode && !_ui.PlayerOwner.Player.IsInIntro && Application.isEditor);
		Player player = _ui.PlayerOwner.Player;
		if (Time.unscaledTime - _lastClickTimeForDoubleClick < 0.3f && player.State != GameStates.CharacterCreator)
		{
			player.CameraCurrentCharacterFollowTarget = Character.GUID;
		}
		_lastClickTimeForDoubleClick = Time.unscaledTime;
	}

	public void OnHoverStart()
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(base.PlayerIndex).Player;
		if (player.State == GameStates.CharacterCreator && player.LimitedCharacterCreatorAccess == 0L && CharacterManager.Instance.GetNumberOfCharactersInHousehold() > 1 && !UI.Get<UICreateCharacterFromGenetics>(base.PlayerIndex).IsVisible)
		{
			DeleteButton.SetActive(value: true);
		}
	}

	public void OnHoverEnd()
	{
		DeleteButton.SetActive(value: false);
	}

	public void DeleteButtonClick()
	{
		UI.Get<UIPrompt>(base.PlayerIndex).ShowYesNo("UIPrompt_Delete", "UIPrompt_DeleteParaFromExistanceWarning", OnDeleteConfirmCallback, defaultIsYes: false, null, Settings.Get<Audio>().CharacterCreator.AudioDeletePara, 0uL);
	}

	public void OnDeleteConfirmCallback()
	{
		CharacterManager.Instance.DeleteCharacter(base.PlayerIndex, base.CharacterGUID);
	}

	public void OnGoHomeButtonClicked()
	{
		Interactions interactions = Settings.Get<Interactions>();
		InteractionManager.NewInteractionValues newInteractionValues = new InteractionManager.NewInteractionValues
		{
			Characters = new List<ulong> { Character.GUID },
			InteractionSettingGUID = interactions.GoHomeInteraction,
			Target = new InteractionTarget
			{
				ItemInstanceID = -1
			}
		};
		InteractionManager.Instance.AddToInteractionQueueOfCharacter(Character, newInteractionValues, 0uL, 0uL);
	}

	public void OnCameraFollowTargetButtonClicked()
	{
		PlayerManager.Instance.Players[0].CameraCurrentCharacterFollowTarget = Character.GUID;
	}

	public void OnCameraFollowTargetCancelButtonClicked()
	{
		PlayerManager.Instance.Players[0].CameraCurrentCharacterFollowTarget = 0uL;
	}

	protected override void OnMiddleClick()
	{
		base.OnMiddleClick();
		SelectAndCameraFollowCharacter();
	}

	protected override void OnRightClick()
	{
		base.OnRightClick();
		SelectAndCameraFollowCharacter();
	}

	private void SelectAndCameraFollowCharacter()
	{
		if (_ui.IsInTargetCharacterSelectionMode)
		{
			_ui.OnCharacterSelection(base.CharacterGUID);
		}
		else
		{
			PlayerManager.Instance.Players[0].CameraCurrentCharacterFollowTarget = Character.GUID;
		}
	}
}
