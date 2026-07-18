using System;
using Paralives.UIAnimations;
using Setting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIInteractionQueueItem : UIListItemBase, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	[Header("References")]
	public RectTransform RectTransform;

	public TooltipOpenerSimple TooltipInteractionName;

	public Image ImageInteractionIcon;

	public Image ImageInDrag;

	public Paralives.UIAnimations.AnimationUnit AnimationAppear;

	public RectTransform CancelingIcon;

	private bool _wasAppearAnimationPlayed;

	private bool _startedCanceling;

	public UIInteractionQueue UIInteractionQueue { get; private set; }

	public AssetCharacterDataInteraction InteractionSaveData { get; private set; }

	public void UpdateVisual(UIInteractionQueue uiInteractionQueue, AssetCharacterDataInteraction interactionSaveData)
	{
		UIInteractionQueue = uiInteractionQueue;
		InteractionSaveData = interactionSaveData;
		_startedCanceling = false;
		CancelingIcon.gameObject.SetActive(value: false);
		base.gameObject.SetActive(value: true);
		bool flag = InteractionSaveData.GUID == UIInteractionQueue.CurrentInteractionBeingDragged;
		ImageInDrag.gameObject.SetActive(flag);
		InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(InteractionSaveData.InteractionSettingGUID);
		if (interactionByGUID == null)
		{
			return;
		}
		string text = TranslationManager.Get(interactionByGUID.TranslationKey);
		if (InteractionSaveData.MultitaskingCompatibilityReport != null && InteractionManager.Instance.ShowMultitaskingDebugToolTipInInteractionQueue)
		{
			text = text + Environment.NewLine + Environment.NewLine + InteractionSaveData.MultitaskingCompatibilityReport;
		}
		TooltipInteractionName.TextToShow = text;
		ulong iconOfInteractionData = UIInteractionQueue.GetIconOfInteractionData(InteractionSaveData.InteractionSettingGUID);
		bool flag2 = iconOfInteractionData != 0 && !flag;
		ImageInteractionIcon.gameObject.SetActive(flag2);
		if (flag2)
		{
			ImageInteractionIcon.sprite = AssetManager.Instance.GetSprite(iconOfInteractionData);
		}
		base.IsOn = interactionSaveData.State == AssetCharacterDataInteractionState.Running;
		if (!_wasAppearAnimationPlayed)
		{
			if (interactionSaveData.CreatedFrameCount == (float)Time.frameCount)
			{
				AnimationAppear.Play();
			}
			_wasAppearAnimationPlayed = true;
		}
		if (!_startedCanceling && interactionSaveData.State != AssetCharacterDataInteractionState.ToBeDeleted && (interactionSaveData.IsCancelling || interactionSaveData.State == AssetCharacterDataInteractionState.Cancelling))
		{
			_startedCanceling = true;
			CancelingIcon.gameObject.SetActive(value: true);
		}
	}

	protected override void OnListItemClicked()
	{
		if (!PlayerManager.Instance.Players[0].IsInIntro)
		{
			base.OnListItemClicked();
			DeleteInteraction();
		}
	}

	protected override void OnRightClick()
	{
		if (!PlayerManager.Instance.Players[0].IsInIntro)
		{
			base.OnRightClick();
			DeleteInteraction();
		}
	}

	public void DeleteInteraction()
	{
		foreach (ulong item in PlayerManager.Instance.Players[UIInteractionQueue.PlayerOwnerIndex].SelectedCharactersGUID)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item);
			if (characterByGUID.Data.CurrentOccupationIndex != -1 && characterByGUID.IsVisualLoaded)
			{
				UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("UIPrompt_CantDoInteractionsBecauseWorking"));
				return;
			}
		}
		InteractionManager.Instance.CancelInteraction(InteractionSaveData);
		Settings.Get<Audio>().LiveMode.AudioCancelInteractionQueue.Play();
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (InteractionManager.Instance.IsCurrentInteractionIsRunning(InteractionSaveData.SocialGroupGUID, InteractionSaveData.GUID))
		{
			Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(eventData.pressEventCamera, RectTransform.position) + new Vector2(0f, 10f);
			UI.Get<UIFloatingText>().ShowAtScreenPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("UIProfileError_InteractionAlreadyInProgress"), screenPosition);
			return;
		}
		UIInteractionQueue.CurrentInteractionBeingDragged = InteractionSaveData.GUID;
		UIInteractionQueue.InteractionSettingGUIDBeingDragged = InteractionSaveData.InteractionSettingGUID;
		UIInteractionQueue.SocialGroupOfInteractionBeingDragged = InteractionSaveData.SocialGroupGUID;
		UIInteractionQueue.InteractionBeingDraggedIsSolo = InteractionSaveData.SocialGroupIsSolo;
		base.IsClickCanceled = true;
		Settings.Get<Audio>().LiveMode.AudioStartDragInInteractionQueue.Play();
	}

	public void OnDrag(PointerEventData eventData)
	{
	}

	public void OnEndDrag(PointerEventData eventData)
	{
	}

	public override void OnDeactivateForPool()
	{
		base.OnDeactivateForPool();
		_wasAppearAnimationPlayed = false;
		_startedCanceling = false;
		CancelingIcon.gameObject.SetActive(value: false);
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateRequest(InteractionSaveData.InteractionSettingGUID, "Interaction");
	}
}
