using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateRightClickShortcut : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		if (hybridPlayer.IsUsingGamePad || hybridPlayer.IsInTownMap() || InputManager.Instance.IsPointerOverUI(player.PlayerIndex) || player.State == GameStates.PrefabEditor || player.State == GameStates.Photo)
		{
			return;
		}
		bool down = hybridPlayer.ButtonRightClick.Down;
		bool pressed = hybridPlayer.ButtonRightClick.Pressed;
		bool up = hybridPlayer.ButtonRightClick.Up;
		if (player.RightClickWasUSedForSelectingNewCharacter && up)
		{
			player.RightClickWasUSedForSelectingNewCharacter = false;
		}
		else
		{
			if (player.SelectedCharactersGUID == null || player.SelectedCharactersGUID.Count == 0 || (player.CurrentRaycastCharacterVisual != null && (player.SelectedCharactersGUID.Count > 1 || player.CurrentRaycastCharacterVisual.CharacterGUID != player.SelectedCharactersGUID[0])))
			{
				return;
			}
			if (down)
			{
				hybridPlayer.CombinedMouseMovementDuringRightClickDrag = Vector2.zero;
			}
			if (pressed)
			{
				FreeCamera freeCamera = Settings.Get<FreeCamera>();
				float f = (0f - hybridPlayer.MouseDelta.x) * freeCamera.MouseRotateSpeed.x;
				float f2 = hybridPlayer.MouseDelta.y * freeCamera.MouseRotateSpeed.y;
				hybridPlayer.CombinedMouseMovementDuringRightClickDrag += new Vector2(Mathf.Abs(f), Mathf.Abs(f2));
			}
			if (!up)
			{
				return;
			}
			float num = 1f;
			if (hybridPlayer.CombinedMouseMovementDuringRightClickDrag.x >= num || hybridPlayer.CombinedMouseMovementDuringRightClickDrag.y >= num)
			{
				return;
			}
			if (player.State != GameStates.LiveMode)
			{
				UI.Get<UIGameBar>(player.PlayerIndex).OnButtonDefaultCursor();
			}
			else
			{
				if (player.State != GameStates.LiveMode || player.GetSelectedCharacterGUID() == 0L)
				{
					return;
				}
				Interactions interactions = Settings.Get<Interactions>();
				ulong rootInteractionGroupGUID = 0uL;
				ItemObjectRoot itemObjectRoot = null;
				ulong num2 = 0uL;
				ulong lotGUID = 0uL;
				Vector3 worldPosition = Vector3.zero;
				if (player.HasRaycastObject && (player.CurrentObjectRaycastMeshColliderType == ColliderType.Floor || player.CurrentObjectRaycastMeshColliderType == ColliderType.Terrain))
				{
					rootInteractionGroupGUID = interactions.FloorInteractions;
					lotGUID = LotManager.Instance.GetLotFromPosition(player.CurrentObjectRaycastWorldPosition);
					worldPosition = player.CurrentObjectRaycastWorldPosition;
				}
				else if (player.HasRaycastObject && player.CurrentObjectRaycastMeshColliderType == ColliderType.Object)
				{
					ItemObjectRoot component = player.RaycastGameObject.GetComponent<ItemObjectRoot>();
					rootInteractionGroupGUID = InteractionManager.Instance.GetItemInteractionGroup(component)?.GUID ?? 0;
					itemObjectRoot = component;
					lotGUID = component.LotPlacedOnGUID;
					worldPosition = player.CurrentObjectRaycastWorldPosition;
				}
				else if (player.CurrentRaycastCharacterVisual != null)
				{
					rootInteractionGroupGUID = ((player.GetSelectedCharacterGUID() == player.CurrentRaycastCharacterVisual.CharacterGUID) ? interactions.SelfCharacterInteractions : interactions.OtherCharacterInteractions);
					num2 = player.CurrentRaycastCharacterVisual.CharacterGUID;
					lotGUID = CharacterManager.Instance.GetCharacterByGUID(num2).Data.OnLotPerimeterZone?.RealLotGUID ?? 0;
					worldPosition = player.CurrentCharacterRaycastWorldPosition;
				}
				ulong pinnedInteraction = InteractionManager.Instance.GetPinnedInteraction(rootInteractionGroupGUID);
				if (CheckIfInteractionCanBeDone(player, pinnedInteraction, itemObjectRoot, num2, lotGUID, interactions))
				{
					int itemInstanceID = -1;
					if (itemObjectRoot != null)
					{
						itemInstanceID = itemObjectRoot.InstanceID;
					}
					InteractionTarget target = new InteractionTarget
					{
						WorldPosition = worldPosition,
						CharacterGUID = num2,
						ItemInstanceID = itemInstanceID,
						ItemSlotsGUID = null
					};
					ItemObjectRoot component2 = player.RaycastGameObject.GetComponent<ItemObjectRoot>();
					if (component2 != null && component2.PathfindingImpact == PathfindingImpact.CanBeWalkedOn)
					{
						target.ItemInstanceID = -1;
					}
					InteractionManager.Instance.AddToInteractionQueueOfSelectedCharactersFromPlayerInput(player.PlayerIndex, pinnedInteraction, target, lotGUID, 0uL);
				}
			}
		}
	}

	private bool CheckIfInteractionCanBeDone(Player player, ulong interactionGUID, ItemObjectRoot item, ulong targetCharacterGUID, ulong lotGUID, Interactions interactionsSettings)
	{
		InteractionUnit interactionByGUID = interactionsSettings.GetInteractionByGUID(interactionGUID);
		if (interactionByGUID == null)
		{
			return false;
		}
		string text = "";
		bool flag = false;
		List<InteractionUsabilityRule> faillingInteractionUsabilityRule = InteractionManager.Instance.GetFaillingInteractionUsabilityRule(interactionByGUID, item, player.PlayerIndex, player.GetSelectedCharacterGUID(), targetCharacterGUID, lotGUID);
		Vector3 worldPosition = ((targetCharacterGUID != 0L) ? player.CurrentCharacterRaycastWorldPosition : player.CurrentObjectRaycastWorldPosition);
		foreach (InteractionUsabilityRule item2 in faillingInteractionUsabilityRule)
		{
			if (item2.DisplayRule == HowToDisplayIfNotMet.Hide)
			{
				UI.Get<UIFloatingText>(0).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileLoseMoney, item2.Requirement.Type.ToString(), worldPosition);
				return false;
			}
			if (flag)
			{
				text += "\n";
			}
			text += TranslationManager.Get("InteractionUsabilityRuleTooltip_" + item2.GreyedOutTooltip);
			flag = true;
		}
		if (flag)
		{
			UI.Get<UIFloatingText>(0).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileLoseMoney, text, worldPosition);
			return false;
		}
		return true;
	}
}
