using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateFreeCameraRaycast : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (TerrainManager.Instance.Inited)
		{
			HybridCamera hybridCamera = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).HybridCamera;
			if (Time.frameCount % 2 == 0)
			{
				UpdateCameraPositionFromLookTarget(player, hybridCamera.FreeCamera.LookTarget);
			}
			else if (StoryboardManager.Instance.InStoryboardWithActiveCamera)
			{
				UpdateCameraObjectHiding(player, hybridCamera.Camera.transform.position + hybridCamera.Camera.transform.forward, hybridCamera.Camera.transform);
			}
			else if (player.State == GameStates.CharacterCreator)
			{
				UpdateCameraObjectHiding(player, hybridCamera.CharacterCreatorCamera.LookTarget.position, hybridCamera.CharacterCreatorCamera.CameraTransform);
			}
			else if (player.State != GameStates.PrefabEditor)
			{
				UpdateCameraObjectHiding(player, hybridCamera.FreeCamera.LookTarget.position, hybridCamera.FreeCamera.CameraTransform);
			}
		}
	}

	private static void UpdateCameraObjectHiding(Player player, Vector3 targetPosition, Transform cameraTransform)
	{
		FreeCamera freeCamera = Settings.Get<FreeCamera>();
		Items items = Settings.Get<Items>();
		ItemFadingPresets itemFadingPresetsByGuid = freeCamera.GetItemFadingPresetsByGuid(Settings.Get<Accessibility>().ItemFading);
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		if (currentHousehold == null || !itemFadingPresetsByGuid.EnableItemFading)
		{
			return;
		}
		List<ulong> ownedLots = currentHousehold.Data.OwnedLots;
		Vector3 position = cameraTransform.position;
		Vector3 normalized = (targetPosition - position).normalized;
		int layerMask = RaycastSystem.GenerateMask(includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: true, includeResizeWidget: false, includeUnraycastableObjects: true, includeInvisibleWalls: false, includeInvisibleFloors: false);
		Vector3 halfExtents = new Vector3(2f, 2f, 2f);
		Quaternion orientation = Quaternion.LookRotation(normalized);
		Vector3 center = position - normalized * itemFadingPresetsByGuid.DistanceBehindCamera;
		float maxDistance = Mathf.Max(itemFadingPresetsByGuid.DistanceToFadeInOwnedLot, itemFadingPresetsByGuid.DistanceToFadeOutsideOwnedLot) + itemFadingPresetsByGuid.DistanceBehindCamera;
		RaycastHit[] array = Physics.BoxCastAll(center, halfExtents, normalized, orientation, maxDistance, layerMask);
		ItemFadingManager instance = ItemFadingManager.Instance;
		RaycastHit[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			RaycastHit raycastHit = array2[i];
			RaycastTarget component = raycastHit.collider.GetComponent<RaycastTarget>();
			if (component == null || component.ColliderType != ColliderType.Object)
			{
				continue;
			}
			ItemObjectRoot component2 = component.RaycastObject.GetComponent<ItemObjectRoot>();
			if (component2 == null || !component2.gameObject.activeInHierarchy || player.ItemSelected == component2 || (player.ItemHovered == component2 && player.State == GameStates.Bulldozer))
			{
				continue;
			}
			float num = (ownedLots.Contains(component2.LotPlacedOnGUID) ? itemFadingPresetsByGuid.DistanceToFadeInOwnedLot : itemFadingPresetsByGuid.DistanceToFadeOutsideOwnedLot);
			CatalogueItem itemByGUID = items.GetItemByGUID(component2.CatalogueGUID);
			if (itemByGUID == null || itemByGUID.Tag == null)
			{
				continue;
			}
			ItemTagFadingSettings itemTagFadingSettings = freeCamera.GetItemTagFadingSettings(itemByGUID.Tag);
			if (itemTagFadingSettings != null && itemTagFadingSettings.OverrideFadeDistance)
			{
				num = itemTagFadingSettings.FadeDistance;
			}
			if (raycastHit.distance >= num || instance.ItemInstanceIDToIgnore.Contains(component2.InstanceID))
			{
				continue;
			}
			if (itemByGUID.OverrideItemFadingFromCamera)
			{
				if (!itemByGUID.ItemShouldFadeFromCamera)
				{
					continue;
				}
			}
			else if (itemTagFadingSettings == null)
			{
				continue;
			}
			if (itemTagFadingSettings.CanOnlyFadeIfFacingItem && Vector3.Dot(component2.transform.rotation * Vector3.back, normalized) < 0.5f)
			{
				continue;
			}
			bool isNearEndOfFadeDistance = raycastHit.distance >= num - 0.1f;
			instance.UpdateLastFrameHitTime(component2, Time.unscaledTime, isNearEndOfFadeDistance);
			if (component2.IsImpostorForLot == 0L)
			{
				continue;
			}
			foreach (ItemObjectRoot lotItem in ItemManager.Instance.GetLotItems(component2.IsImpostorForLot))
			{
				if (!lotItem.PlacedOnTerrain && lotItem.gameObject.activeInHierarchy)
				{
					instance.UpdateLastFrameHitTime(lotItem, Time.unscaledTime, isNearEndOfFadeDistance);
				}
			}
		}
	}

	private static void UpdateCameraPositionFromLookTarget(Player player, Transform lookTarget)
	{
		(RaycastHit hit, ColliderType type, GameObject gameObject) tuple = RaycastSystem.CastAndGoThroughTerrainHoles(lookTarget.position + new Vector3(0f, 500f, 0f), Vector3.down, 1000f, includeTerrain: true, !player.IsMovingLot, includeWalls: false, includeObjects: false);
		RaycastHit item = tuple.hit;
		ColliderType item2 = tuple.type;
		GameObject item3 = tuple.gameObject;
		player.CameraLookTargetRaycastedYPosition = item.point.y;
		ulong cameraLookingAtLotGUID = player.CameraLookingAtLotGUID;
		player.CameraLookingAtLotGUID = ZoneManager.Instance.GetNodeCursorLotPerimeterOfHousehold(item.point, player.CameraLookingAtLotGUID).Item2;
		if (cameraLookingAtLotGUID != player.CameraLookingAtLotGUID)
		{
			player.BuildModeCatalogueModesDirty = true;
		}
		player.CameraLookTargetRaycastedPlatform = null;
		if (item2 == ColliderType.Floor && item3 != null)
		{
			ZoneWallPlatformRenderer component = item3.GetComponent<ZoneWallPlatformRenderer>();
			if (component != null)
			{
				player.CameraLookTargetRaycastedPlatform = component.WallZonePlatform;
			}
		}
	}
}
