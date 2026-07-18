using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIInteractionQueue : UIWindow
{
	public class ListItem
	{
		public enum ItemType
		{
			Message,
			SingleAction,
			SocialGroupActions
		}

		public ItemType Type;

		public string Message;

		public ulong SocialGroupGUID;

		public List<AssetCharacterDataInteraction> Interactions;

		public static ListItem CreateMessage(string message)
		{
			return new ListItem
			{
				Type = ItemType.Message,
				Message = message
			};
		}

		public static ListItem CreateSingleAction(AssetCharacterDataInteraction interaction)
		{
			return new ListItem
			{
				Type = ItemType.SingleAction,
				Interactions = new List<AssetCharacterDataInteraction> { interaction }
			};
		}

		public static ListItem CreateSocialGroupActions(ulong socialGroupGuid, List<AssetCharacterDataInteraction> interactions)
		{
			return new ListItem
			{
				Type = ItemType.SocialGroupActions,
				SocialGroupGUID = socialGroupGuid,
				Interactions = interactions
			};
		}
	}

	[Header("References")]
	public UIList UIList;

	public Transform CurrentInteractionSeparator;

	public RectTransform RectTransformPanelInteractionQueue;

	public RectTransform RectTransformInteractionInDrag;

	public Image ImageInteractionInDrag;

	public ulong CurrentInteractionBeingDragged { get; set; }

	public ulong InteractionSettingGUIDBeingDragged { get; set; }

	public ulong SocialGroupOfInteractionBeingDragged { get; set; }

	public bool InteractionBeingDraggedIsSolo { get; set; }

	public bool InDrag => CurrentInteractionBeingDragged != 0;

	private void Update()
	{
		if (!base.IsVisible || GameLoadingManager.State != State.Game)
		{
			return;
		}
		if (PlayerManager.Instance.Players[base.PlayerOwnerIndex].SelectedCharactersGUID.Count == 1)
		{
			ulong selectedCharacterGUID = PlayerManager.Instance.Players[base.PlayerOwnerIndex].GetSelectedCharacterGUID();
			AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
			if (character != null)
			{
				UpdateInteractionItemList(character);
				UpdateInteractionItemDrag();
			}
		}
		else
		{
			UpdateInteractionItemList(PlayerManager.Instance.Players[base.PlayerOwnerIndex].SelectedCharactersGUID);
			UpdateInteractionItemDrag();
		}
	}

	private void UpdateInteractionItemList(List<ulong> selectedCharactersGUID)
	{
		List<AssetCharacter> list = new List<AssetCharacter>();
		List<List<AssetCharacterDataInteraction>> list2 = new List<List<AssetCharacterDataInteraction>>();
		foreach (ulong item in selectedCharactersGUID)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			if (character != null)
			{
				list.Add(character);
				list2.Add(character.Data.CurrentInteractionsInQueue);
			}
		}
		List<ListItem> uIItemsToShow = GetUIItemsToShow(list2);
		for (int i = 0; i < uIItemsToShow.Count; i++)
		{
			ListItem listItem = uIItemsToShow[i];
			if (listItem.Type == ListItem.ItemType.Message)
			{
				UIList.GetOrReplaceItemAtIndex<UIInteractionQueueMessageItem>(i).UpdateVisual(this, 0uL, listItem.Message);
			}
			else if (listItem.Type == ListItem.ItemType.SocialGroupActions)
			{
				UIList.GetOrReplaceItemAtIndex<UIInteractionQueueSocialGroupItem>(i).UpdateVisual(this, listItem.SocialGroupGUID, listItem.Interactions);
			}
		}
		UIList.DeactivateAndPoolAllItemsAtIndexAndAfter(uIItemsToShow.Count);
		CurrentInteractionSeparator.gameObject.SetActive(value: false);
		LayoutRebuilder.ForceRebuildLayoutImmediate(RectTransformPanelInteractionQueue);
	}

	private void UpdateInteractionItemList(AssetCharacter character)
	{
		int index = 0;
		Transform transform = null;
		foreach (var (num, list) in GroupBySocialGroup(character.Data.CurrentInteractionsInQueue))
		{
			if (num != 0)
			{
				UIList.GetOrReplaceItemAtIndex<UIInteractionQueueSocialGroupItem>(index++).UpdateVisual(this, num, list);
				continue;
			}
			UIInteractionQueueItem orReplaceItemAtIndex = UIList.GetOrReplaceItemAtIndex<UIInteractionQueueItem>(index++);
			orReplaceItemAtIndex.UpdateVisual(this, list[0]);
			if (list[0].State == AssetCharacterDataInteractionState.Running)
			{
				transform = orReplaceItemAtIndex.transform;
			}
		}
		UIList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		if (transform != null)
		{
			CurrentInteractionSeparator.SetSiblingIndex(transform.GetSiblingIndex() + 1);
			CurrentInteractionSeparator.gameObject.SetActive(value: true);
		}
		else
		{
			CurrentInteractionSeparator.gameObject.SetActive(value: false);
		}
	}

	public static List<ListItem> GetUIItemsToShow(List<List<AssetCharacterDataInteraction>> interactionQueues)
	{
		List<ListItem> list = new List<ListItem>();
		if (interactionQueues.Count == 0)
		{
			return list;
		}
		List<int> list2 = new List<int>();
		for (int i = 0; i < interactionQueues.Count; i++)
		{
			List<AssetCharacterDataInteraction> list3 = interactionQueues[i];
			ulong num = 0uL;
			bool flag = false;
			ListItem listItem = null;
			foreach (AssetCharacterDataInteraction item in list3)
			{
				if (item.SocialGroupGUID == 0L || item.SocialGroupIsSolo)
				{
					flag = true;
					continue;
				}
				flag = false;
				if (num != 0L && num != item.SocialGroupGUID)
				{
					break;
				}
				if (listItem == null)
				{
					bool flag2 = false;
					foreach (ListItem item2 in list)
					{
						if (item2.SocialGroupGUID == item.SocialGroupGUID)
						{
							flag2 = true;
							listItem = item2;
							break;
						}
					}
					if (flag2)
					{
						break;
					}
					if (!flag2)
					{
						listItem = ListItem.CreateSocialGroupActions(item.SocialGroupGUID, new List<AssetCharacterDataInteraction>());
						list.Add(listItem);
					}
				}
				num = item.SocialGroupGUID;
				listItem.Interactions.Add(item);
			}
			if (flag)
			{
				list2.Add(i);
			}
		}
		if (list2.Count > 0)
		{
			string message = TranslationManager.Get("UIInteractionQueue_DoingVariousInteractions", list2.Count.ToString());
			list.Add(ListItem.CreateMessage(message));
		}
		return list;
	}

	public static List<(ulong SocialGroupGuid, List<AssetCharacterDataInteraction> Interactions)> GroupBySocialGroup(List<AssetCharacterDataInteraction> interactions)
	{
		List<(ulong, List<AssetCharacterDataInteraction>)> list = new List<(ulong, List<AssetCharacterDataInteraction>)>();
		ulong num = 0uL;
		List<AssetCharacterDataInteraction> list2 = new List<AssetCharacterDataInteraction>();
		foreach (AssetCharacterDataInteraction interaction in interactions)
		{
			if (interaction.ParentInteractionGUID != 0)
			{
				continue;
			}
			if (interaction.SocialGroupGUID == 0L || interaction.SocialGroupIsSolo)
			{
				if (list2.Count > 0)
				{
					list.Add((num, list2));
					list2 = new List<AssetCharacterDataInteraction>();
				}
				list.Add((0uL, new List<AssetCharacterDataInteraction> { interaction }));
				continue;
			}
			if (num != interaction.SocialGroupGUID)
			{
				if (list2.Count > 0)
				{
					list.Add((num, list2));
				}
				num = interaction.SocialGroupGUID;
				list2 = new List<AssetCharacterDataInteraction>();
			}
			list2.Add(interaction);
		}
		if (list2.Count > 0)
		{
			list.Add((num, list2));
		}
		return list;
	}

	private void UpdateInteractionItemDrag()
	{
		RectTransformInteractionInDrag.gameObject.SetActive(InDrag);
		if (!InDrag)
		{
			return;
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(RectTransformPanelInteractionQueue, Input.mousePosition, GetComponentInParent<Canvas>().worldCamera, out var localPoint);
		RectTransformInteractionInDrag.localPosition = new Vector3(localPoint.x, 28f);
		ImageInteractionInDrag.sprite = AssetManager.Instance.GetSprite(GetIconOfInteractionData(InteractionSettingGUIDBeingDragged));
		UIInteractionQueueItem uIElementUnderPointer = InputManager.Instance.GetUIElementUnderPointer<UIInteractionQueueItem>(0, checkFirstRaycastHitOnly: false);
		if (CanReorder(uIElementUnderPointer))
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(uIElementUnderPointer.RectTransform, Input.mousePosition, uIElementUnderPointer.GetComponentInParent<Canvas>().worldCamera, out var localPoint2);
			bool moveRight = localPoint2.x >= 0f;
			foreach (ulong item in SocialGroupManager.Instance.GetSocialGroupByGUID(SocialGroupOfInteractionBeingDragged).CharactersInGroup)
			{
				ReorderInteractionQueueList(AssetManager.Instance.GetCharacter(item).Data.CurrentInteractionsInQueue, CurrentInteractionBeingDragged, uIElementUnderPointer.InteractionSaveData.GUID, moveRight);
			}
		}
		if (Input.GetMouseButtonUp(0))
		{
			CurrentInteractionBeingDragged = 0uL;
			Settings.Get<Audio>().LiveMode.AudioEndDragInInteractionQueue.Play();
		}
	}

	private static void ReorderInteractionQueueList(List<AssetCharacterDataInteraction> list, ulong movedGUID, ulong targetGUID, bool moveRight)
	{
		int interactionIndex = InteractionManager.GetInteractionIndex(list, movedGUID);
		int interactionIndex2 = InteractionManager.GetInteractionIndex(list, targetGUID);
		if (interactionIndex != -1 && interactionIndex2 != -1)
		{
			int num = interactionIndex2;
			num = ((interactionIndex2 <= interactionIndex) ? (num + (moveRight ? 1 : 0)) : (num + ((!moveRight) ? (-1) : 0)));
			ReorderInteractionQueueList(list, interactionIndex, num);
		}
	}

	private static void ReorderInteractionQueueList(List<AssetCharacterDataInteraction> list, int arrayIndexOfItemBeingDragged, int newIndex)
	{
		if (newIndex == arrayIndexOfItemBeingDragged)
		{
			return;
		}
		if (newIndex < 0 || newIndex >= list.Count)
		{
			Debug.Log("Invalid index");
		}
		AssetCharacterDataInteraction value = list[arrayIndexOfItemBeingDragged];
		if (newIndex > arrayIndexOfItemBeingDragged)
		{
			for (int i = arrayIndexOfItemBeingDragged; i < newIndex; i++)
			{
				list[i] = list[i + 1];
			}
		}
		else if (newIndex < arrayIndexOfItemBeingDragged)
		{
			for (int num = arrayIndexOfItemBeingDragged; num > newIndex; num--)
			{
				list[num] = list[num - 1];
			}
		}
		list[newIndex] = value;
	}

	private bool CanReorder(UIInteractionQueueItem hoveredUIInteractionQueueItem)
	{
		if (hoveredUIInteractionQueueItem == null)
		{
			return false;
		}
		AssetCharacterDataInteraction interactionSaveData = hoveredUIInteractionQueueItem.InteractionSaveData;
		if (interactionSaveData.GUID == CurrentInteractionBeingDragged || interactionSaveData.State == AssetCharacterDataInteractionState.Running)
		{
			return false;
		}
		if (interactionSaveData.SocialGroupGUID != SocialGroupOfInteractionBeingDragged && (!interactionSaveData.SocialGroupIsSolo || !InteractionBeingDraggedIsSolo))
		{
			return false;
		}
		if (!InteractionBeingDraggedIsSolo)
		{
			if (InteractionManager.Instance.IsCurrentInteractionIsRunning(interactionSaveData.SocialGroupGUID, interactionSaveData.GUID))
			{
				return false;
			}
			if (InteractionManager.Instance.IsCurrentInteractionIsRunning(SocialGroupOfInteractionBeingDragged, CurrentInteractionBeingDragged))
			{
				return false;
			}
		}
		return true;
	}

	public ulong GetIconOfInteractionData(ulong interteractionSettingGUID)
	{
		Interactions interactions = Settings.Get<Interactions>();
		InteractionUnit interactionByGUID = interactions.GetInteractionByGUID(interteractionSettingGUID);
		if (interactionByGUID.InteractionQueueIcon == 0)
		{
			return interactions.DefaultInteractionQueueIcon;
		}
		return interactionByGUID.InteractionQueueIcon;
	}
}
