using System;
using System.Collections.Generic;
using Paralives.UIAnimations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIInteractionQueueSocialGroupMoreInfoPanel : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[Header("References")]
	public UIList PortraiUIList;

	public RectTransform ContentRectTransform;

	public GameObject ParaWillLeaveWarningText;

	[Header("Animation that should be a component appart or sometthing")]
	public AnimationUnit AnimationAppear;

	public float ShowTimeWithoutHover = 0.4f;

	public bool AnimateWithHoverParent = true;

	private bool _wasAppearAnimationPlayed;

	private bool IsMouseHovered;

	private float _showTimer;

	public bool IsParentHovered { get; set; }

	public void OnPointerEnter(PointerEventData pointerEventData)
	{
		IsMouseHovered = true;
	}

	public void OnPointerExit(PointerEventData pointerEventData)
	{
		IsMouseHovered = false;
	}

	private void Awake()
	{
		if (AnimateWithHoverParent)
		{
			ContentRectTransform.gameObject.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (PlayerManager.Instance.Players[0].IsInIntro || !AnimateWithHoverParent)
		{
			return;
		}
		if (!_wasAppearAnimationPlayed && IsParentHovered)
		{
			_wasAppearAnimationPlayed = true;
			AnimationAppear.Play();
			_showTimer = ShowTimeWithoutHover;
			ContentRectTransform.gameObject.SetActive(value: true);
		}
		if (_wasAppearAnimationPlayed)
		{
			if (IsParentHovered || IsMouseHovered)
			{
				_showTimer = ShowTimeWithoutHover;
			}
			else
			{
				_showTimer -= Time.unscaledDeltaTime;
			}
			if (_showTimer <= 0f)
			{
				_wasAppearAnimationPlayed = false;
				ContentRectTransform.gameObject.SetActive(value: false);
			}
		}
	}

	public void UpdateVisualForUIInteraction(SocialGroup socialGroup, Func<AssetCharacter, bool> showXOverlayOnCharacter)
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.Players[0].SelectedCharactersGUID;
		List<ulong> characters = HouseholdManager.Instance.CurrentHousehold.Data.Characters;
		List<ulong> list = new List<ulong>(selectedCharactersGUID);
		List<ulong> list2 = new List<ulong>();
		int index = 0;
		bool flag = false;
		if (socialGroup != null)
		{
			foreach (ulong item in characters)
			{
				if (socialGroup.CharactersInGroup.Contains(item) && !list2.Contains(item))
				{
					list2.Add(item);
					AssetCharacter character = AssetManager.Instance.GetCharacter(item);
					bool isSelectedCharacter = false;
					if (selectedCharactersGUID.Contains(item))
					{
						isSelectedCharacter = true;
						list.Remove(item);
					}
					bool flag2 = showXOverlayOnCharacter(character);
					flag = flag || flag2;
					PortraiUIList.GetItemAtIndex<UIInteractionQueueSocialGroupCharacterCardItem>(index++).UpdateVisual(character, isSelectedCharacter, flag2);
				}
			}
		}
		foreach (ulong item2 in list)
		{
			if (!list2.Contains(item2))
			{
				list2.Add(item2);
				AssetCharacter character2 = AssetManager.Instance.GetCharacter(item2);
				bool flag3 = showXOverlayOnCharacter(character2);
				flag = flag || flag3;
				PortraiUIList.GetItemAtIndex<UIInteractionQueueSocialGroupCharacterCardItem>(index++).UpdateVisual(character2, isSelectedCharacter: true, flag3);
			}
		}
		if (socialGroup != null)
		{
			foreach (ulong item3 in socialGroup.CharactersInGroup)
			{
				if (!characters.Contains(item3) && !list2.Contains(item3))
				{
					list2.Add(item3);
					AssetCharacter character3 = AssetManager.Instance.GetCharacter(item3);
					bool isSelectedCharacter2 = selectedCharactersGUID.Contains(character3.GUID);
					bool flag4 = showXOverlayOnCharacter(character3);
					flag = flag || flag4;
					PortraiUIList.GetItemAtIndex<UIInteractionQueueSocialGroupCharacterCardItem>(index++).UpdateVisual(character3, isSelectedCharacter2, flag4);
				}
			}
		}
		PortraiUIList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		ParaWillLeaveWarningText.SetActive(flag);
		LayoutRebuilder.ForceRebuildLayoutImmediate(ContentRectTransform);
	}

	public void UpdateVisualForUIInteractionQueueSocialGroupItem(ulong socialGroupGuid)
	{
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(socialGroupGuid);
		if (socialGroupByGUID == null)
		{
			return;
		}
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.Players[0].SelectedCharactersGUID;
		List<ulong> characters = HouseholdManager.Instance.CurrentHousehold.Data.Characters;
		int index = 0;
		foreach (ulong item in socialGroupByGUID.CharactersInGroup)
		{
			if (characters.Contains(item))
			{
				AssetCharacter character = AssetManager.Instance.GetCharacter(item);
				bool isSelectedCharacter = selectedCharactersGUID.Contains(item);
				PortraiUIList.GetItemAtIndex<UIInteractionQueueSocialGroupCharacterCardItem>(index++).UpdateVisual(character, isSelectedCharacter);
			}
		}
		foreach (ulong item2 in socialGroupByGUID.CharactersInGroup)
		{
			if (!characters.Contains(item2))
			{
				AssetCharacter character2 = AssetManager.Instance.GetCharacter(item2);
				bool isSelectedCharacter2 = selectedCharactersGUID.Contains(item2);
				PortraiUIList.GetItemAtIndex<UIInteractionQueueSocialGroupCharacterCardItem>(index++).UpdateVisual(character2, isSelectedCharacter2);
			}
		}
		PortraiUIList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		ParaWillLeaveWarningText.SetActive(value: false);
		LayoutRebuilder.ForceRebuildLayoutImmediate(ContentRectTransform);
	}

	public void OnSelectAllButton()
	{
		Player player = PlayerManager.Instance.Players[0];
		SocialGroup characterCurrentSocialGroup = SocialGroupManager.Instance.GetCharacterCurrentSocialGroup(player.SelectedCharactersGUID[0]);
		if (characterCurrentSocialGroup != null)
		{
			player.SelectedCharactersGUID.Clear();
			player.SelectedCharactersGUID.AddRange(characterCurrentSocialGroup.CharactersInGroup);
		}
	}

	public void OnLeaveBouton()
	{
		Player player = PlayerManager.Instance.Players[0];
		SocialGroup characterCurrentSocialGroup = SocialGroupManager.Instance.GetCharacterCurrentSocialGroup(player.SelectedCharactersGUID[0]);
		if (characterCurrentSocialGroup == null)
		{
			return;
		}
		foreach (ulong item in player.SelectedCharactersGUID)
		{
			InteractionManager.Instance.CancelInteractionsOfSocialGroup(item, characterCurrentSocialGroup.GUID);
		}
	}
}
