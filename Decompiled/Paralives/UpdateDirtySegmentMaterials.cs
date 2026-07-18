using System.Diagnostics;
using Setting;
using UnityEngine;

public class UpdateDirtySegmentMaterials : ParaSystemBase
{
	public override void Update()
	{
		if (SegmentManager.Instance.DirtyMaterials.Count == 0)
		{
			return;
		}
		Player player = PlayerManager.Instance.GetHybridPlayer(0).Player;
		Wall wall = Settings.Get<Wall>();
		Surfaces surfaces = Settings.Get<Surfaces>();
		LotImpostors lotImpostors = Settings.Get<LotImpostors>();
		bool enableMouseOverEffects = Settings.Get<Cursors>().EnableMouseOverEffects;
		ulong[] array = new ulong[1] { surfaces.DefaultWallTopSurface };
		Color[] colors = new Color[1] { Color.white };
		bool flag = player.State == GameStates.Painting && player.PaintCategory == PaintCategory.Walls;
		bool flag2 = player.State == GameStates.Painting && player.PaintCategory != PaintCategory.Walls;
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		while (SegmentManager.Instance.DirtyMaterials.Count > 0)
		{
			SegmentObject segmentObject = SegmentManager.Instance.DirtyMaterials[0];
			SegmentManager.Instance.DirtyMaterials.RemoveAt(0);
			if (segmentObject == null || segmentObject.SegmentType == SegmentTypes.Road || segmentObject.SegmentType == SegmentTypes.Null)
			{
				continue;
			}
			bool flag3 = false;
			int num = 0;
			bool flag4 = player.SegmentHovered == segmentObject;
			bool flag5 = player.SegmentSelected == segmentObject;
			if (flag2)
			{
				flag4 = false;
			}
			if (flag4)
			{
				flag3 = player.State == GameStates.Bulldozer;
			}
			flag4 = flag4 && enableMouseOverEffects;
			flag5 = flag5 && enableMouseOverEffects;
			if (segmentObject.SegmentType == SegmentTypes.Wall)
			{
				SegmentWallObject segmentWallObject = segmentObject as SegmentWallObject;
				bool flag6 = false;
				if (lotImpostors.ShowDebugWallSides)
				{
					flag6 = SegmentManager.Instance.IsWallExterior(segmentWallObject, Settings.Get<Items>(), Settings.Get<BuildModeCatalogTags>());
				}
				foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
				{
					bool flag7 = flag4 && player.SegmentSectionHoveredIndex == num;
					if (player.State == GameStates.Painting && player.PaintCategory != PaintCategory.Walls)
					{
						flag7 = false;
					}
					if (player.MoldingHovered != null && player.MoldingHovered.WallSection == wallSection)
					{
						flag7 = true;
					}
					bool isSelected = flag5 && player.SegmentSectionSelectedIndex == num;
					if (flag3)
					{
						flag7 = true;
						if (InputManager.Shift)
						{
							flag3 = player.SegmentSectionHoveredIndex == num;
						}
					}
					Color[] array2 = ((wallSection.IsPreviewingA && wallSection.PreviewColors != null) ? wallSection.PreviewColors : wallSection.ColorsSideA);
					Color[] array3 = ((wallSection.IsPreviewingB && wallSection.PreviewColors != null) ? wallSection.PreviewColors : wallSection.ColorsSideB);
					if (!wallSection.IsFence && (array2 == null || array2.Length == 0))
					{
						array2 = SwatchManager.Instance.GetNullColors();
					}
					if (!wallSection.IsFence && (array3 == null || array3.Length == 0))
					{
						array3 = SwatchManager.Instance.GetNullColors();
					}
					ulong num2 = wallSection.SurfaceSideAGUID;
					ulong num3 = wallSection.SurfaceSideBGUID;
					if (wallSection.SurfacePreviewedGUID != 0L)
					{
						if (wallSection.IsPreviewingA)
						{
							num2 = wallSection.SurfacePreviewedGUID;
						}
						if (wallSection.IsPreviewingB)
						{
							num3 = wallSection.SurfacePreviewedGUID;
						}
					}
					if (wall.ShowClusterDebug)
					{
						int cluster = segmentWallObject.Cluster;
						if (cluster != -1)
						{
							array2[0] = Color.HSVToRGB((float)cluster / 15f % 1f, 1f, 1f);
							array3[0] = Color.HSVToRGB((float)cluster / 15f % 1f, 1f, 1f);
						}
					}
					bool isHovered = !flag && flag7;
					bool disabledButVisible = wallSection.DisabledButVisible;
					if (disabledButVisible && InputManager.Shift)
					{
						flag3 = false;
					}
					if (wallSection.IsFence)
					{
						FenceData fenceByGUID = Settings.Get<Fences>().GetFenceByGUID(wallSection.FenceGUID);
						if (fenceByGUID == null)
						{
							return;
						}
						Color[] array4 = ((wallSection.PreviewColors == null) ? wallSection.FenceColors : wallSection.PreviewColors);
						if (array4 == null || array4.Length == 0)
						{
							array4 = SwatchManager.Instance.GetNullColors();
						}
						SegmentManager.Instance.CreateOrUpdateWallMaterial(wallSection.Fence.MeshRenderer, 0f, fenceByGUID.Surfaces.ToUlongArray(), isSelected, isHovered, flag3, disabledButVisible, wallSection, surfaces, wall, array4);
						NodeWallObject nodeWallObject = (NodeWallObject)segmentObject.NodeA;
						NodeWallObject obj = (NodeWallObject)segmentObject.NodeB;
						if (nodeWallObject.FencePost.GetFenceGUID() == wallSection.FenceGUID)
						{
							SegmentManager.Instance.CreateOrUpdateWallMaterial(nodeWallObject.FencePost.GetFenceMeshRenderer(), 0f, fenceByGUID.Surfaces.ToUlongArray(), isSelected, isHovered, flag3, isDisabledButVisible: false, wallSection, surfaces, wall, array4);
						}
						if (obj.FencePost.GetFenceGUID() == wallSection.FenceGUID)
						{
							SegmentManager.Instance.CreateOrUpdateWallMaterial(((NodeWallObject)segmentObject.NodeB).FencePost.GetFenceMeshRenderer(), 0f, fenceByGUID.Surfaces.ToUlongArray(), isSelected, isHovered, flag3, isDisabledButVisible: false, wallSection, surfaces, wall, array4);
						}
					}
					else
					{
						ulong[] surfaces2 = new ulong[1] { num2 };
						ulong[] surfaces3 = new ulong[1] { num3 };
						if (lotImpostors.ShowDebugWallSides)
						{
							if (flag6)
							{
								surfaces2 = (surfaces3 = array);
								array2 = new Color[1] { (wallSection.Wall.OutsideSide == WallVerticalSectionPartSides.SideB) ? Color.red : Color.green };
								array3 = new Color[1] { (wallSection.Wall.OutsideSide == WallVerticalSectionPartSides.SideA) ? Color.red : Color.green };
							}
							else
							{
								surfaces2 = (surfaces3 = array);
								Color[] obj2 = new Color[1] { Color.black };
								array3 = obj2;
								array2 = obj2;
							}
						}
						SegmentManager.Instance.CreateOrUpdateWallMaterial(wallSection.SideA.MeshRenderer, wallSection.LengthDiffSideA, surfaces2, isSelected, isHovered, flag3, disabledButVisible, wallSection, surfaces, wall, array2);
						SegmentManager.Instance.CreateOrUpdateWallMaterial(wallSection.SideB.MeshRenderer, wallSection.LengthDiffSideB, surfaces3, isSelected, isHovered, flag3, disabledButVisible, wallSection, surfaces, wall, array3);
						SegmentManager.Instance.CreateOrUpdateWallMaterial(wallSection.Top.MeshRenderer, 0f, array, isSelected, isHovered, flag3, disabledButVisible, wallSection, surfaces, wall, colors);
						if (num == 0)
						{
							SegmentManager.Instance.CreateOrUpdateWallMaterial(segmentWallObject.OutlineSection.SideA.MeshRenderer, segmentWallObject.OutlineSection.LengthDiffSideA, surfaces2, isSelected, isHovered, flag3, disabledButVisible, wallSection, surfaces, wall, array2);
							SegmentManager.Instance.CreateOrUpdateWallMaterial(segmentWallObject.OutlineSection.SideB.MeshRenderer, segmentWallObject.OutlineSection.LengthDiffSideB, surfaces3, isSelected, isHovered, flag3, disabledButVisible, wallSection, surfaces, wall, array3);
							SegmentManager.Instance.CreateOrUpdateWallMaterial(segmentWallObject.OutlineSection.Top.MeshRenderer, 0f, array, isSelected, isHovered, flag3, disabledButVisible, wallSection, surfaces, wall, colors);
						}
					}
					num++;
				}
			}
			else if (segmentObject.SegmentType == SegmentTypes.LotPerimeter)
			{
				SegmentLotPerimeterObject segmentLotPerimeterObject = segmentObject as SegmentLotPerimeterObject;
				if (flag3)
				{
					segmentLotPerimeterObject.MeshRenderer.material.SetColor("_Color", Color.red);
				}
				else
				{
					segmentLotPerimeterObject.MeshRenderer.material.SetColor("_Color", Color.white);
				}
			}
			if (GameLoadingManager.State == State.Game && stopwatch.ElapsedMilliseconds > 20)
			{
				break;
			}
		}
	}
}
