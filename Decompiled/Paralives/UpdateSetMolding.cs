using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateSetMolding : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (!PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).ButtonConfirm.Down || player.State != GameStates.Molding || InputManager.Instance.IsPointerOverUI(player.PlayerIndex))
		{
			return;
		}
		if (player.MoldingHovered != null)
		{
			PlaceMolding(player.MoldingHovered.Data.IsOnSideA ? player.MoldingHovered.WallSection.SideA : player.MoldingHovered.WallSection.SideB, player, (!InputManager.Shift) ? player.PaintMode : ((player.PaintMode == PaintMode.Segment) ? PaintMode.Room : PaintMode.Segment));
		}
		else if (!(player.RaycastGameObject == null) && player.CurrentObjectRaycastMeshColliderType == ColliderType.Wall)
		{
			SegmentWallSectionRenderer component = player.RaycastGameObject.GetComponent<SegmentWallSectionRenderer>();
			if (!component.WallSection.IsFence)
			{
				PlaceMolding(component, player, (!InputManager.Shift) ? player.PaintMode : ((player.PaintMode == PaintMode.Segment) ? PaintMode.Room : PaintMode.Segment));
			}
		}
	}

	private void PlaceMolding(SegmentWallSectionRenderer wallSectionRenderer, Player player, PaintMode paintMode)
	{
		Moldings moldings = Settings.Get<Moldings>();
		ulong selectedMolding = player.SelectedMolding;
		Color[] selectedColors = player.SelectedColors;
		MoldingElement moldingByGUID = moldings.GetMoldingByGUID(selectedMolding);
		int actionID = UndoRedoManager.Instance.GenerateID(player.PlayerIndex);
		if (wallSectionRenderer.WallSide == WallVerticalSectionPartSides.Top)
		{
			return;
		}
		bool flag = selectedMolding != 0;
		if (flag)
		{
			Settings.Get<Audio>().BuildMode.AudioPlaceMolding.Play();
		}
		else
		{
			Settings.Get<Audio>().BuildMode.AudioPlaceNoneMolding.Play();
		}
		List<SegmentWallSectionRenderer> list = new List<SegmentWallSectionRenderer>();
		if (paintMode == PaintMode.Segment)
		{
			list.Add(wallSectionRenderer);
		}
		else
		{
			list = ZoneManager.Instance.GetRoomFromWallSection(wallSectionRenderer);
		}
		foreach (SegmentWallSectionRenderer item in list)
		{
			List<MoldingData> list2 = new List<MoldingData>();
			List<MoldingData> list3 = new List<MoldingData>();
			List<MoldingData> list4 = new List<MoldingData>();
			List<MoldingObject> list5 = new List<MoldingObject>();
			SegmentWallSectionObject wallSection = item.WallSection;
			foreach (MoldingObject molding in wallSection.Moldings)
			{
				if (flag)
				{
					if (moldingByGUID.Top != MoldingSide.TwoSided && ((molding.Data.IsOnSideA && item.WallSide != WallVerticalSectionPartSides.SideA) || (!molding.Data.IsOnSideA && item.WallSide != WallVerticalSectionPartSides.SideB)))
					{
						continue;
					}
				}
				else if ((molding.Data.IsOnSideA && item.WallSide != WallVerticalSectionPartSides.SideA) || (!molding.Data.IsOnSideA && item.WallSide != WallVerticalSectionPartSides.SideB))
				{
					continue;
				}
				list5.Add(molding);
				list3.Add(molding.Data);
				if (flag)
				{
					bool flag2 = true;
					MoldingElement moldingByGUID2 = moldings.GetMoldingByGUID(molding.Data.MoldingSettingGUID);
					if ((moldingByGUID.Top == MoldingSide.TwoSided && moldingByGUID2.Top != MoldingSide.No) || (moldingByGUID.Top != MoldingSide.No && moldingByGUID2.Top == MoldingSide.TwoSided))
					{
						flag2 = false;
					}
					if ((moldingByGUID.Bottom == MoldingSide.TwoSided && moldingByGUID2.Bottom != MoldingSide.No) || (moldingByGUID.Bottom != MoldingSide.No && moldingByGUID2.Bottom == MoldingSide.TwoSided))
					{
						flag2 = false;
					}
					if (molding.Data.IsOnSideA == (item.WallSide == WallVerticalSectionPartSides.SideA) && ((moldingByGUID.Top == MoldingSide.OneSided && moldingByGUID2.Top == MoldingSide.OneSided) || (moldingByGUID.Bottom == MoldingSide.OneSided && moldingByGUID2.Bottom == MoldingSide.OneSided)))
					{
						flag2 = false;
					}
					MoldingManager.Instance.DestroyMolding(molding);
					if (flag2)
					{
						list2.Add(molding.Data);
					}
				}
				else
				{
					MoldingManager.Instance.DestroyMolding(molding);
				}
			}
			foreach (MoldingObject item2 in list5)
			{
				MoldingManager.Instance.DestroyMolding(item2);
				wallSection.Moldings.Remove(item2);
			}
			if (flag)
			{
				list2.Add(new MoldingData
				{
					IsOnSideA = (item.WallSide == WallVerticalSectionPartSides.SideA),
					MoldingSettingGUID = selectedMolding,
					Colors = selectedColors
				});
				foreach (MoldingData item3 in list2)
				{
					MoldingManager.Instance.CreateMolding(wallSection, item3);
					list4.Add(item3);
				}
				Settings.Get<Audio>().BuildMode.AudioPlaceMolding.Play();
			}
			bool flag3 = list3.Count == list2.Count;
			if (flag3)
			{
				foreach (MoldingData item4 in list3)
				{
					bool flag4 = false;
					foreach (MoldingData item5 in list2)
					{
						if (item5.MoldingSettingGUID == item4.MoldingSettingGUID && item5.IsOnSideA == item4.IsOnSideA && item5.Colors == item4.Colors)
						{
							flag4 = true;
						}
					}
					if (!flag4)
					{
						flag3 = false;
					}
				}
			}
			if (!flag3)
			{
				UndoRedoManager.Instance.AddAction(new CreateMoldingAction
				{
					WallSection = wallSection,
					OldMoldings = list3,
					NewMoldings = list4,
					Nodes = new List<NodeObject>
					{
						wallSection.Wall.NodeA,
						wallSection.Wall.NodeB
					},
					StartHeight = wallSection.StartHeight,
					IsSideA = (item.WallSide == WallVerticalSectionPartSides.SideA),
					ActionID = actionID
				}, player.PlayerIndex);
			}
			SegmentManager.Instance.DirtyMeshes.AddUnique(wallSection.Wall);
		}
	}
}
