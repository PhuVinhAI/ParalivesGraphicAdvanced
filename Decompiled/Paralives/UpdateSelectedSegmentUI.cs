using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateSelectedSegmentUI : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		SegmentWallObject selectedSegment = ((!(player.SegmentSelected != null)) ? null : ((player.SegmentSelected.SegmentType == SegmentTypes.Wall) ? (player.SegmentSelected as SegmentWallObject) : null));
		if (selectedSegment == null)
		{
			return;
		}
		SegmentWallSectionObject segmentWallSectionObject = null;
		if (selectedSegment != null)
		{
			if (selectedSegment.WallSections.Count <= player.SegmentSectionSelectedIndex)
			{
				player.SegmentSectionSelectedIndex = selectedSegment.WallSections.Count - 1;
			}
			segmentWallSectionObject = selectedSegment.WallSections[player.SegmentSectionSelectedIndex];
		}
		if (segmentWallSectionObject != null && !segmentWallSectionObject.gameObject.activeInHierarchy)
		{
			player.SegmentSelected = null;
			return;
		}
		bool flag = selectedSegment != null;
		UISelected orNull = UI.GetOrNull<UISelected>(player.PlayerIndex, flag);
		bool flag2 = false;
		if (flag)
		{
			flag2 = selectedSegment.WallSections[player.SegmentSectionSelectedIndex].IsFence;
		}
		if (orNull == null || !flag)
		{
			return;
		}
		if (!player.AlreadySelected)
		{
			Settings.Get<Audio>().BuildMode.AudioWallSelect.Play();
		}
		bool isFence = segmentWallSectionObject.IsFence;
		bool disabledButVisible = segmentWallSectionObject.DisabledButVisible;
		_ = selectedSegment.IsCurved;
		bool segmentHasMultipleSections = selectedSegment.WallSections.Count > 1;
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		list.Add(new UIContextMenuItemData
		{
			ItemName = TranslationManager.Get("UISelected_TurnIntoSeparator"),
			ClickAction = delegate
			{
				OnTurnIntoSeparatorClicked(player.PlayerIndex);
			}
		});
		if (!selectedSegment.IsCurved)
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UISelected_TooltipCreateGridWallAligned"),
				ClickAction = delegate
				{
					OnCreateGridWallAligned(player.PlayerIndex);
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UISelected_TooltipCreateGridWallSized"),
				ClickAction = delegate
				{
					OnCreateGridWallSized(player.PlayerIndex);
				}
			});
		}
		if (Settings.Get<LotImpostors>().ShowManualOverrideEdit)
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UISelected_AlwaysCombinedIntoImpostor"),
				IsOn = selectedSegment.AlwaysMergedWithImpostor,
				ClickAction = delegate
				{
					selectedSegment.AlwaysMergedWithImpostor = !selectedSegment.AlwaysMergedWithImpostor;
				}
			});
		}
		bool flag3 = false;
		if (!isFence)
		{
			Vector3 position = PlayerManager.Instance.GetHybridPlayer(0).MainCameraTransform.transform.position;
			flag3 = Vector3.Dot(segmentWallSectionObject.SideA.Mesh.normals[0], position - (selectedSegment.SegmentPoints[0] + selectedSegment.SegmentPoints[selectedSegment.SegmentPoints.Count - 1]) / 2f) > 0f;
		}
		SwatchThumbnailType swatchThumbnailType = SwatchThumbnailType.OneColor;
		SwatchColorZoneCount colorZoneCount = SwatchColorZoneCount.OneColor;
		ulong num = 0uL;
		string nameForNewSwathGroup = "";
		UlongAndGuid[] source = null;
		ulong defaultSwatch = 0uL;
		Swatch swatch = null;
		if (isFence)
		{
			FenceData fenceByGUID = Settings.Get<Fences>().GetFenceByGUID(segmentWallSectionObject.FenceGUID);
			if (fenceByGUID != null)
			{
				swatch = SwatchManager.Instance.GetSwatchByColor(segmentWallSectionObject.FenceColors, fenceByGUID.SwatchGroup);
				num = fenceByGUID.SwatchGroup;
				swatchThumbnailType = fenceByGUID.SwatchThumbnailType;
				colorZoneCount = fenceByGUID.SwatchColorZoneCount;
				source = fenceByGUID.ColorZoneNames;
				nameForNewSwathGroup = fenceByGUID.DisplayName;
				defaultSwatch = fenceByGUID.DefaultSwatch;
			}
		}
		else
		{
			ulong guid = (flag3 ? segmentWallSectionObject.SurfaceSideAGUID : segmentWallSectionObject.SurfaceSideBGUID);
			Surface surfaceByGUID = Settings.Get<Surfaces>().GetSurfaceByGUID(guid);
			if (surfaceByGUID != null)
			{
				swatch = SwatchManager.Instance.GetSwatchByColor(flag3 ? segmentWallSectionObject.ColorsSideA : segmentWallSectionObject.ColorsSideB, surfaceByGUID.DefaultSwatchGroup);
				swatchThumbnailType = surfaceByGUID.SwatchThumbnailType;
				num = surfaceByGUID.DefaultSwatchGroup;
				colorZoneCount = surfaceByGUID.SwatchColorZoneCount;
				source = surfaceByGUID.ColorZoneNames;
				nameForNewSwathGroup = surfaceByGUID.DisplayName;
				defaultSwatch = surfaceByGUID.DefaultSwatch;
			}
		}
		if (swatch == null)
		{
			swatch = SwatchManager.Instance.BuildTemporarySwatch(num, isFence ? segmentWallSectionObject.FenceColors : (flag3 ? segmentWallSectionObject.ColorsSideA : segmentWallSectionObject.ColorsSideB));
		}
		Color[] colors = swatch.GetColors();
		if (orNull.IsDifferentObject(selectedSegment.gameObject) || orNull.IsDifferentSegmentSection(player.SegmentSectionSelectedIndex) || orNull.IsDifferentDisabledStatus(disabledButVisible) || orNull.IsDifferentFenceStatus(flag2) || orNull.IsDifferentSegmentSide(flag3))
		{
			orNull.SetupSegmentButtons(selectedSegment.gameObject, player.SegmentSectionSelectedIndex, flag3, player.PlayerIndex, OnDeleteSectionClicked, OnDeleteSegmentClicked, OnRaiseSegmentHeightClicked, OnLowerSegmentHeightClicked, OnIncreaseSegmentThicknessClicked, OnDecreaseSegmentThicknessClicked, OnSwatchChanged, OnSwatchPreviewChanged, swatch, defaultSwatch, colors, num, colorZoneCount, swatchThumbnailType, source.ToUlongArray(), nameForNewSwathGroup, OnDefaultSwatchChanged, OnColorZoneNameChanged, OnSwatchGroupChanged, OnSwatchThumbnailChanged, disabledButVisible, OnRestoreSegmentClicked, OnReplaceFenceWithWall, flag2, isFence, segmentHasMultipleSections, list);
		}
		else
		{
			orNull.UpdateWallsButtons(disabledButVisible);
		}
	}

	private SegmentObject GetSegment(int playerIndex)
	{
		return PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.SegmentSelected;
	}

	private int GetSegmentSectionIndex(int playerIndex)
	{
		return PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.SegmentSectionSelectedIndex;
	}

	private SegmentWallSectionObject GetWallSection(int playerIndex)
	{
		return ((SegmentWallObject)GetSegment(playerIndex)).WallSections[GetSegmentSectionIndex(playerIndex)];
	}

	private void OnDeleteSegmentClicked(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageDeleteSegment
		{
			PlayerIndex = playerIndex,
			SegmentToDelete = GetSegment(playerIndex),
			SegmentSectionIndex = -1
		});
	}

	private void OnDeleteSectionClicked(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageDeleteSegment
		{
			PlayerIndex = playerIndex,
			SegmentToDelete = GetSegment(playerIndex),
			SegmentSectionIndex = GetSegmentSectionIndex(playerIndex)
		});
	}

	private void OnRaiseSegmentHeightClicked(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeSegmentHeight
		{
			Difference = 1,
			PlayerIndex = playerIndex,
			SegmentToChange = GetSegment(playerIndex)
		});
	}

	private void OnLowerSegmentHeightClicked(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeSegmentHeight
		{
			Difference = -1,
			PlayerIndex = playerIndex,
			SegmentToChange = GetSegment(playerIndex)
		});
	}

	private void OnIncreaseSegmentThicknessClicked(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeSegmentThickness
		{
			IncreaseThickness = true,
			SegmentToChange = GetSegment(playerIndex),
			PlayerIndex = playerIndex
		});
	}

	private void OnDecreaseSegmentThicknessClicked(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeSegmentThickness
		{
			IncreaseThickness = false,
			SegmentToChange = GetSegment(playerIndex),
			PlayerIndex = playerIndex
		});
	}

	private void OnRestoreSegmentClicked(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageRestoreWallSection
		{
			PlayerIndex = playerIndex,
			SegmentToRestore = GetSegment(playerIndex)
		});
	}

	private void OnReplaceFenceWithWall(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageToggleWallSectionFence
		{
			PlayerIndex = playerIndex,
			WallToToggle = GetSegment(playerIndex),
			IsFence = false
		});
	}

	private void OnCreateGridWallSized(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageUseSegmentToCreateGrid
		{
			PlayerIndex = playerIndex,
			SegmentUsed = GetSegment(playerIndex),
			UseSegmentLength = true
		});
	}

	private void OnCreateGridWallAligned(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageUseSegmentToCreateGrid
		{
			PlayerIndex = playerIndex,
			SegmentUsed = GetSegment(playerIndex),
			UseSegmentLength = false
		});
	}

	private void OnTurnIntoSeparatorClicked(int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageTurnSegmentIntoSeparator
		{
			PlayerIndex = playerIndex,
			Segment = GetSegment(playerIndex)
		});
	}

	private void OnSwatchChanged(Swatch newSwatch, int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeSegmentSwatch
		{
			Swatch = newSwatch,
			PlayerIndex = playerIndex,
			SideA = UI.GetOrNull<UISelected>(playerIndex).SelectedSegmentSideA
		});
	}

	private void OnSwatchPreviewChanged(Swatch previewSwatch, int playerIndex)
	{
		SystemManager.Instance.RegisterMessage(new MessageChangeSegmentSwatchPreview
		{
			PlayerIndex = playerIndex,
			PreviewSwatch = previewSwatch,
			SideA = UI.GetOrNull<UISelected>(playerIndex).SelectedSegmentSideA
		});
	}

	private void OnDefaultSwatchChanged(ulong swatchGUID, int playerIndex)
	{
		SegmentWallSectionObject wallSection = GetWallSection(playerIndex);
		if (!(wallSection == null))
		{
			Swatch swatchByGUID = SwatchManager.SwatchSettings.GetSwatchByGUID(swatchGUID);
			if (wallSection.IsFence)
			{
				(FenceData, int) fenceAndIndexByGUID = Settings.Get<Fences>().GetFenceAndIndexByGUID(wallSection.FenceGUID);
				fenceAndIndexByGUID.Item1.DefaultSwatch = swatchGUID;
				Settings.FencesSetterAPI.AllFences_GetArrayElement(fenceAndIndexByGUID.Item2, wallSection.FenceGUID).SetDefaultSwatch(swatchGUID);
				FenceThumbnailManager.Instance.CreateRequest(fenceAndIndexByGUID.Item1.GUID, swatchByGUID.GetColors());
			}
			else
			{
				bool selectedSegmentSideA = UI.GetOrNull<UISelected>(playerIndex).SelectedSegmentSideA;
				(Surface, int) surfaceAndIndexByGUID = Settings.Get<Surfaces>().GetSurfaceAndIndexByGUID(selectedSegmentSideA ? wallSection.SurfaceSideAGUID : wallSection.SurfaceSideBGUID);
				surfaceAndIndexByGUID.Item1.DefaultSwatch = swatchGUID;
				Settings.SurfacesSetterAPI.AllSurfaces_GetArrayElement(surfaceAndIndexByGUID.Item2, wallSection.FenceGUID).SetDefaultSwatch(swatchGUID);
				SurfaceThumbnailManager.Instance.CreateRequest(surfaceAndIndexByGUID.Item1.GUID, null, swatchByGUID.GetColors());
			}
		}
	}

	private void OnSwatchGroupChanged(ulong groupGUID, int playerIndex)
	{
		SegmentWallSectionObject wallSection = GetWallSection(playerIndex);
		if (!(wallSection == null))
		{
			if (wallSection.IsFence)
			{
				(FenceData, int) fenceAndIndexByGUID = Settings.Get<Fences>().GetFenceAndIndexByGUID(wallSection.FenceGUID);
				fenceAndIndexByGUID.Item1.SwatchGroup = groupGUID;
				Settings.FencesSetterAPI.AllFences_GetArrayElement(fenceAndIndexByGUID.Item2, wallSection.FenceGUID).SetSwatchGroup(groupGUID);
			}
			else
			{
				bool selectedSegmentSideA = UI.GetOrNull<UISelected>(playerIndex).SelectedSegmentSideA;
				(Surface, int) surfaceAndIndexByGUID = Settings.Get<Surfaces>().GetSurfaceAndIndexByGUID(selectedSegmentSideA ? wallSection.SurfaceSideAGUID : wallSection.SurfaceSideBGUID);
				surfaceAndIndexByGUID.Item1.DefaultSwatchGroup = groupGUID;
				Settings.SurfacesSetterAPI.AllSurfaces_GetArrayElement(surfaceAndIndexByGUID.Item2, wallSection.FenceGUID).SetDefaultSwatchGroup(groupGUID);
			}
		}
	}

	private void OnSwatchThumbnailChanged(SwatchThumbnailType thumbnailType, int playerIndex)
	{
		SegmentWallSectionObject wallSection = GetWallSection(playerIndex);
		if (!(wallSection == null))
		{
			if (wallSection.IsFence)
			{
				(FenceData, int) fenceAndIndexByGUID = Settings.Get<Fences>().GetFenceAndIndexByGUID(wallSection.FenceGUID);
				fenceAndIndexByGUID.Item1.SwatchThumbnailType = thumbnailType;
				Settings.FencesSetterAPI.AllFences_GetArrayElement(fenceAndIndexByGUID.Item2, wallSection.FenceGUID).SetSwatchThumbnailType(thumbnailType);
			}
			else
			{
				bool selectedSegmentSideA = UI.GetOrNull<UISelected>(playerIndex).SelectedSegmentSideA;
				(Surface, int) surfaceAndIndexByGUID = Settings.Get<Surfaces>().GetSurfaceAndIndexByGUID(selectedSegmentSideA ? wallSection.SurfaceSideAGUID : wallSection.SurfaceSideBGUID);
				surfaceAndIndexByGUID.Item1.SwatchThumbnailType = thumbnailType;
				Settings.SurfacesSetterAPI.AllSurfaces_GetArrayElement(surfaceAndIndexByGUID.Item2, wallSection.FenceGUID).SetSwatchThumbnailType(thumbnailType);
			}
		}
	}

	private void OnColorZoneNameChanged(ulong newName, int index, int playerIndex)
	{
		SegmentWallSectionObject wallSection = GetWallSection(playerIndex);
		if (wallSection == null)
		{
			return;
		}
		if (wallSection.IsFence)
		{
			(FenceData, int) fenceAndIndexByGUID = Settings.Get<Fences>().GetFenceAndIndexByGUID(wallSection.FenceGUID);
			UlongAndGuid[] array = fenceAndIndexByGUID.Item1.ColorZoneNames;
			int num = (int)(fenceAndIndexByGUID.Item1.SwatchColorZoneCount + 1);
			if (fenceAndIndexByGUID.Item1.ColorZoneNames == null || fenceAndIndexByGUID.Item1.ColorZoneNames.Length != num)
			{
				array = new UlongAndGuid[num];
				if (fenceAndIndexByGUID.Item1.ColorZoneNames != null)
				{
					for (int i = 0; i < fenceAndIndexByGUID.Item1.ColorZoneNames.Length; i++)
					{
						array[i] = fenceAndIndexByGUID.Item1.ColorZoneNames[i];
					}
				}
			}
			array[index] = newName;
			fenceAndIndexByGUID.Item1.ColorZoneNames = array;
			Settings.FencesSetterAPI.AllFences_GetArrayElement(fenceAndIndexByGUID.Item2, wallSection.FenceGUID).ColorZoneNames_SetArraySize(num);
			Settings.FencesSetterAPI.AllFences_GetArrayElement(fenceAndIndexByGUID.Item2, wallSection.FenceGUID).ColorZoneNames_GetArrayElement(index, 0uL).SetValue(newName);
			return;
		}
		bool selectedSegmentSideA = UI.GetOrNull<UISelected>(playerIndex).SelectedSegmentSideA;
		(Surface, int) surfaceAndIndexByGUID = Settings.Get<Surfaces>().GetSurfaceAndIndexByGUID(selectedSegmentSideA ? wallSection.SurfaceSideAGUID : wallSection.SurfaceSideBGUID);
		UlongAndGuid[] array2 = surfaceAndIndexByGUID.Item1.ColorZoneNames;
		int num2 = (int)(surfaceAndIndexByGUID.Item1.SwatchColorZoneCount + 1);
		if (surfaceAndIndexByGUID.Item1.ColorZoneNames == null || surfaceAndIndexByGUID.Item1.ColorZoneNames.Length != num2)
		{
			array2 = new UlongAndGuid[num2];
			if (surfaceAndIndexByGUID.Item1.ColorZoneNames != null)
			{
				for (int j = 0; j < surfaceAndIndexByGUID.Item1.ColorZoneNames.Length; j++)
				{
					array2[j] = surfaceAndIndexByGUID.Item1.ColorZoneNames[j];
				}
			}
		}
		array2[index] = newName;
		surfaceAndIndexByGUID.Item1.ColorZoneNames = array2;
		Settings.SurfacesSetterAPI.AllSurfaces_GetArrayElement(surfaceAndIndexByGUID.Item2, surfaceAndIndexByGUID.Item1.GUID).ColorZoneNames_SetArraySize(num2);
		Settings.SurfacesSetterAPI.AllSurfaces_GetArrayElement(surfaceAndIndexByGUID.Item2, surfaceAndIndexByGUID.Item1.GUID).ColorZoneNames_GetArrayElement(index, 0uL).SetValue(newName);
	}
}
