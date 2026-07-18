using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateSelectedPlatformUI : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		ZoneWallPlatformObject platformSelected = player.PlatformSelected;
		if (platformSelected == null)
		{
			return;
		}
		Color[] colors = platformSelected.Colors;
		float floorOrientation = platformSelected.FloorOrientation;
		ZoneWallObject wallZone = platformSelected.WallZone;
		bool alreadySelected = player.AlreadySelected;
		UIFloorOrientation orNull = UI.GetOrNull<UIFloorOrientation>(player.PlayerIndex);
		bool flag = orNull != null && orNull.IsVisible;
		bool hasOrientationArrows = platformSelected.HasOrientationArrows;
		Surfaces surfaces = Settings.Get<Surfaces>();
		Surface surfaceByGUID = surfaces.GetSurfaceByGUID(platformSelected.SurfaceGUID);
		Swatch swatch = SwatchManager.Instance.GetSwatchByColor(platformSelected.Colors, surfaceByGUID.DefaultSwatchGroup);
		if (flag && !hasOrientationArrows)
		{
			platformSelected.HasOrientationArrows = true;
			ZoneManager.Instance.DirtyPlatformMaterials.AddUnique(platformSelected);
		}
		else if (!flag && hasOrientationArrows)
		{
			platformSelected.HasOrientationArrows = false;
			ZoneManager.Instance.DirtyPlatformMaterials.AddUnique(platformSelected);
		}
		UISelected orNull2 = UI.GetOrNull<UISelected>(player.PlayerIndex, createIfNotExists: true);
		if (orNull2 == null || !orNull2.IsDifferentObject(platformSelected.gameObject))
		{
			return;
		}
		if (!alreadySelected)
		{
			Settings.Get<Audio>().BuildMode.AudioFloorSelect.Play();
			platformSelected.OriginalFloorOrientation = platformSelected.FloorOrientation;
		}
		float floorRotationSimilaritudeThreshold = Settings.Get<NodeSegment>().FloorRotationSimilaritudeThreshold;
		List<float> list = new List<float>();
		foreach (ZoneSegment segment2 in wallZone.Segments)
		{
			SegmentObject segment = segment2.Segment;
			Vector3 vector = (segment2.FromAToB ? segment.NodeA.Position : segment.NodeB.Position);
			Vector3 vector2 = (segment2.FromAToB ? segment.NodeB.Position : segment.NodeA.Position);
			float num = Vector3.SignedAngle(vector - vector2, Vector3.forward, Vector3.up) + 180f;
			bool flag2 = true;
			foreach (float item in list)
			{
				if (Mathf.Abs(item - num) < floorRotationSimilaritudeThreshold)
				{
					flag2 = false;
				}
			}
			if (flag2)
			{
				list.Add(num);
			}
		}
		list.Sort();
		Surface surfaceByGUID2 = surfaces.GetSurfaceByGUID(surfaces.DefaultFloorSurface);
		if (swatch == null || surfaceByGUID.DefaultSwatchGroup == 0L)
		{
			swatch = SwatchManager.Instance.BuildTemporarySwatch(surfaceByGUID2.DefaultSwatchGroup, colors);
		}
		bool disabledButVisible = platformSelected.DisabledButVisible;
		orNull2.SetupFloorsButtons(platformSelected.gameObject, player.PlayerIndex, swatch, surfaceByGUID.DefaultSwatch, surfaceByGUID.DefaultSwatchGroup, platformSelected.Colors, surfaceByGUID.ColorZoneNames.ToUlongArray(), floorOrientation, list.ToArray(), disabledButVisible, OnDeleteClicked, OnSwatchChanged, OnSwatchPreviewChanged, OnFloorOrientationChanged, OnFloorOrientationChangesFinished, OnDefaultSwatchChanged, OnColorZoneNameChanged, OnSwatchGroupChanged, OnSwatchThumbnailTypeChanged, OnRestorePlatform, OnDuplicatePlatform, OnRaisePlatform, OnLowerPlatform);
	}

	private void OnRaisePlatform(int playerIndex)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(playerIndex).Player;
		ZoneWallPlatformObject platform = GetPlatform(playerIndex);
		ZoneWallObject wallZone = platform.WallZone;
		int wallHeight = WallHeightManager.Instance.GetWallHeight(wallZone.LotPlacedOnGUID, wallZone.Cluster, wallZone.Layer);
		int floorHeight = WallHeightManager.Instance.GetFloorHeight(wallZone.LotPlacedOnGUID, wallZone.Cluster, wallZone.Layer);
		int num = floorHeight + wallHeight;
		int newHeight = platform.Height + 1;
		if (platform.Height + 1 > num)
		{
			UI.Get<UIFloatingText>(player.PlayerIndex).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_CannotRaisePlatform"));
		}
		else if (platform.Height == floorHeight)
		{
			ZoneManager.Instance.ChangePlatformHeightOrCreateNew(player, platform, newHeight, create: true, destroy: false);
		}
		else
		{
			ZoneManager.Instance.ChangePlatformHeightOrCreateNew(player, platform, newHeight, create: false, destroy: false);
		}
	}

	private void OnLowerPlatform(int playerIndex)
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(playerIndex).Player;
		ZoneWallPlatformObject platform = GetPlatform(playerIndex);
		ZoneWallObject wallZone = platform.WallZone;
		int floorHeight = WallHeightManager.Instance.GetFloorHeight(wallZone.LotPlacedOnGUID, wallZone.Cluster, wallZone.Layer);
		int num = platform.Height - 1;
		bool destroy = num <= WallHeightManager.Instance.GetFloorHeight(wallZone.LotPlacedOnGUID, wallZone.Cluster, wallZone.Layer);
		if (platform.Height == floorHeight)
		{
			UI.Get<UIFloatingText>(player.PlayerIndex).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_NoPlatformToLower"));
		}
		else
		{
			ZoneManager.Instance.ChangePlatformHeightOrCreateNew(player, platform, num, create: false, destroy);
		}
	}

	private void OnDuplicatePlatform(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageDuplicateFloor
		{
			Platform = GetPlatform(playerIndex),
			PlayerIndex = playerIndex
		});
	}

	private ZoneWallPlatformObject GetPlatform(int playerIndex)
	{
		return PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.PlatformSelected;
	}

	private void OnFloorOrientationChangesFinished(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageFloorOrientationFinishedChanges
		{
			Platform = GetPlatform(playerIndex),
			PlayerIndex = playerIndex
		});
	}

	private void OnFloorOrientationChanged(float orientation, int playerIndex)
	{
		ZoneWallPlatformObject platform = GetPlatform(playerIndex);
		platform.FloorOrientation = orientation;
		ZoneManager.Instance.DirtyPlatformMaterials.AddUnique(platform);
	}

	private void OnSwatchChanged(Swatch newSwatch, int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeFloorSwatch
		{
			Platform = GetPlatform(playerIndex),
			PlayerIndex = playerIndex,
			Swatch = newSwatch
		});
	}

	private void OnSwatchPreviewChanged(Swatch previewSwatch, int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangePlatformPreview
		{
			PlayerIndex = playerIndex,
			PreviewSwatch = previewSwatch
		});
	}

	private void OnDeleteClicked(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageDeleteFloor
		{
			Platform = GetPlatform(playerIndex),
			PlayerIndex = playerIndex
		});
	}

	private void OnDefaultSwatchChanged(ulong swatchGUID, int playerIndex)
	{
		(Surface, int) surfaceAndIndexByGUID = Settings.Get<Surfaces>().GetSurfaceAndIndexByGUID(GetPlatform(playerIndex).SurfaceGUID);
		surfaceAndIndexByGUID.Item1.DefaultSwatch = swatchGUID;
		Settings.SurfacesSetterAPI.AllSurfaces_GetArrayElement(surfaceAndIndexByGUID.Item2, surfaceAndIndexByGUID.Item1.GUID).SetDefaultSwatch(swatchGUID);
		Swatch swatchByGUID = SwatchManager.SwatchSettings.GetSwatchByGUID(swatchGUID);
		SurfaceThumbnailManager.Instance.CreateRequest(surfaceAndIndexByGUID.Item1.GUID, null, swatchByGUID.GetColors());
	}

	private void OnSwatchGroupChanged(ulong groupGUID, int playerIndex)
	{
		(Surface, int) surfaceAndIndexByGUID = Settings.Get<Surfaces>().GetSurfaceAndIndexByGUID(GetPlatform(playerIndex).SurfaceGUID);
		surfaceAndIndexByGUID.Item1.DefaultSwatchGroup = groupGUID;
		Settings.SurfacesSetterAPI.AllSurfaces_GetArrayElement(surfaceAndIndexByGUID.Item2, surfaceAndIndexByGUID.Item1.GUID).SetDefaultSwatchGroup(groupGUID);
	}

	private void OnSwatchThumbnailTypeChanged(SwatchThumbnailType thumbnailType, int playerIndex)
	{
		(Surface, int) surfaceAndIndexByGUID = Settings.Get<Surfaces>().GetSurfaceAndIndexByGUID(GetPlatform(playerIndex).SurfaceGUID);
		surfaceAndIndexByGUID.Item1.SwatchThumbnailType = thumbnailType;
		Settings.SurfacesSetterAPI.AllSurfaces_GetArrayElement(surfaceAndIndexByGUID.Item2, surfaceAndIndexByGUID.Item1.GUID).SetSwatchThumbnailType(thumbnailType);
	}

	private void OnColorZoneNameChanged(ulong newName, int index, int playerIndex)
	{
		(Surface, int) surfaceAndIndexByGUID = Settings.Get<Surfaces>().GetSurfaceAndIndexByGUID(GetPlatform(playerIndex).SurfaceGUID);
		UlongAndGuid[] array = surfaceAndIndexByGUID.Item1.ColorZoneNames;
		int num = (int)(surfaceAndIndexByGUID.Item1.SwatchColorZoneCount + 1);
		if (surfaceAndIndexByGUID.Item1.ColorZoneNames == null || surfaceAndIndexByGUID.Item1.ColorZoneNames.Length != num)
		{
			array = new UlongAndGuid[num];
			if (surfaceAndIndexByGUID.Item1.ColorZoneNames != null)
			{
				for (int i = 0; i < surfaceAndIndexByGUID.Item1.ColorZoneNames.Length; i++)
				{
					array[i] = surfaceAndIndexByGUID.Item1.ColorZoneNames[i];
				}
			}
		}
		array[index] = newName;
		surfaceAndIndexByGUID.Item1.ColorZoneNames = array;
		Settings.SurfacesSetterAPI.AllSurfaces_GetArrayElement(surfaceAndIndexByGUID.Item2, surfaceAndIndexByGUID.Item1.GUID).ColorZoneNames_SetArraySize(num);
		Settings.SurfacesSetterAPI.AllSurfaces_GetArrayElement(surfaceAndIndexByGUID.Item2, surfaceAndIndexByGUID.Item1.GUID).ColorZoneNames_GetArrayElement(index, 0uL).SetValue(newName);
	}

	private void OnRestorePlatform(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageRestoreFloor
		{
			Platform = GetPlatform(playerIndex),
			PlayerIndex = playerIndex
		});
	}
}
