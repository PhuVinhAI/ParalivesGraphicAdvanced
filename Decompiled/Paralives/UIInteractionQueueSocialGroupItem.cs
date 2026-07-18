using System.Collections.Generic;
using Paralives.UIAnimations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIInteractionQueueSocialGroupItem : UIListItemBase, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[Header("References")]
	public RectTransform RectTransform;

	public TooltipOpenerSimple TooltipInteractionName;

	public AnimationUnit AnimationAppear;

	public UIInteractionQueueSocialGroupMoreInfoPanel MoreInfoPanel;

	public UIList InteractionsUIList;

	public Transform CurrentInteractionSeparator;

	public UIInteractionQueue UIInteractionQueue { get; private set; }

	public ulong SocialGroupGuid { get; private set; }

	private void Update()
	{
		MoreInfoPanel.IsParentHovered = base.IsMouseHovered;
	}

	public void UpdateVisual(UIInteractionQueue uiInteractionQueue, ulong socialGroupGuid, List<AssetCharacterDataInteraction> interactionsInQueue)
	{
		UIInteractionQueue = uiInteractionQueue;
		SocialGroupGuid = socialGroupGuid;
		Transform transform = null;
		for (int i = 0; i < interactionsInQueue.Count; i++)
		{
			UIInteractionQueueItem itemAtIndex = InteractionsUIList.GetItemAtIndex<UIInteractionQueueItem>(i);
			itemAtIndex.UpdateVisual(uiInteractionQueue, interactionsInQueue[i]);
			if (interactionsInQueue[i].State == AssetCharacterDataInteractionState.Running)
			{
				transform = itemAtIndex.RectTransform;
			}
		}
		InteractionsUIList.DeactivateAndPoolAllItemsAtIndexAndAfter(interactionsInQueue.Count);
		if (transform != null && interactionsInQueue.Count > 1)
		{
			CurrentInteractionSeparator.SetSiblingIndex(transform.GetSiblingIndex() + 1);
			CurrentInteractionSeparator.gameObject.SetActive(value: true);
		}
		else
		{
			CurrentInteractionSeparator.gameObject.SetActive(value: false);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(RectTransform);
		MoreInfoPanel.UpdateVisualForUIInteractionQueueSocialGroupItem(socialGroupGuid);
	}

	public void OnStopButton()
	{
		foreach (ulong item in PlayerManager.Instance.Players[0].SelectedCharactersGUID)
		{
			foreach (AssetCharacterDataInteraction item2 in AssetManager.Instance.GetCharacter(item).Data.CurrentInteractionsInQueue)
			{
				InteractionManager.Instance.MarkToBeCancel(item2);
			}
		}
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
	}

	protected override void OnRightClick()
	{
		base.OnRightClick();
	}

	public override void OnDeactivateForPool()
	{
		base.OnDeactivateForPool();
		InteractionsUIList.DeactivateAndPoolAllItems();
	}
}
