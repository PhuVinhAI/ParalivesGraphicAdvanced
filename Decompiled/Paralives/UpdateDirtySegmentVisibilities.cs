using UnityEngine;
using UnityEngine.Rendering;

public class UpdateDirtySegmentVisibilities : ParaSystemBase
{
	public override void Update()
	{
		foreach (SegmentObject dirtyVisibility in SegmentManager.Instance.DirtyVisibilities)
		{
			bool flag = true;
			bool invisibleBecauseOfWallMode = dirtyVisibility.InvisibleBecauseOfWallMode;
			bool invisibleBecauseOfLayers = dirtyVisibility.InvisibleBecauseOfLayers;
			bool invisibleBecauseOfCamera = dirtyVisibility.InvisibleBecauseOfCamera;
			if (invisibleBecauseOfWallMode || invisibleBecauseOfLayers || invisibleBecauseOfCamera || dirtyVisibility.InvisibleBecauseOfLotLoading)
			{
				flag = false;
			}
			if (dirtyVisibility.SegmentType == SegmentTypes.Wall)
			{
				SegmentWallObject segmentWallObject = dirtyVisibility as SegmentWallObject;
				foreach (SegmentWallSectionObject wallSection in segmentWallObject.WallSections)
				{
					if (wallSection.IsFence)
					{
						flag = true;
						if (invisibleBecauseOfLayers)
						{
							flag = false;
						}
					}
				}
				bool isOutline = segmentWallObject.IsOutline;
				RefreshSegmentVisibility(segmentWallObject, flag, invisibleBecauseOfLayers);
				if (!flag)
				{
					if (!invisibleBecauseOfLayers && (invisibleBecauseOfWallMode || invisibleBecauseOfCamera) && segmentWallObject.WallSections[0].StartHeight == 0 && !segmentWallObject.WallSections[0].DisabledByUser)
					{
						if (!isOutline)
						{
							segmentWallObject.IsOutline = true;
						}
						else
						{
							RefreshSegmentVisibility(segmentWallObject, visible: false, invisibleBecauseOfLayers);
						}
					}
				}
				else if (segmentWallObject.IsOutline)
				{
					segmentWallObject.IsOutline = false;
					RefreshSegmentVisibility(segmentWallObject, visible: true, invisibleBecauseOfLayers);
				}
				foreach (SegmentWallSectionObject wallSection2 in segmentWallObject.WallSections)
				{
					foreach (ItemObjectRoot itemsOnThi in wallSection2.ItemsOnThis)
					{
						RefreshItemVisibility(itemsOnThi);
					}
				}
				RefreshWallSectionVisibility(segmentWallObject.OutlineSection, segmentWallObject.IsOutline && !invisibleBecauseOfLayers, invisibleBecauseOfLayers);
			}
			else if (dirtyVisibility.SegmentType == SegmentTypes.LotPerimeter)
			{
				bool invisibleBecauseOfLotSelection = (dirtyVisibility as SegmentLotPerimeterObject).InvisibleBecauseOfLotSelection;
				RefreshRendererVisibility((dirtyVisibility as SegmentLotPerimeterObject).MeshRenderer, null, !invisibleBecauseOfLayers && !invisibleBecauseOfLotSelection, invisibleBecauseOfLayers);
			}
			else if (dirtyVisibility.SegmentType == SegmentTypes.Road)
			{
				RefreshRendererVisibility((dirtyVisibility as SegmentRoadObject).MeshRenderer, null, !invisibleBecauseOfLayers, invisibleBecauseOfLayers);
			}
			void RefreshItemVisibility(ItemObjectRoot item)
			{
				item.InvisibleBecauseOfLayers = invisibleBecauseOfLayers;
				item.InvisibleBecauseOfCamera = !item.AlwaysVisibleOnWalls && invisibleBecauseOfCamera;
				item.InvisibleBecauseOfWallMode = !item.AlwaysVisibleOnWalls && invisibleBecauseOfWallMode;
				ItemManager.Instance.DirtyVisibilities.Add(item);
				if (item.ItemsOnThis != null)
				{
					foreach (ItemObjectRoot itemsOnThi2 in item.ItemsOnThis)
					{
						RefreshItemVisibility(itemsOnThi2);
					}
				}
			}
		}
		SegmentManager.Instance.DirtyVisibilities.Clear();
	}

	private void RefreshSegmentVisibility(SegmentObject segment, bool visible, bool invisibleBecauseOfLayers)
	{
		foreach (SegmentWallSectionObject wallSection in (segment as SegmentWallObject).WallSections)
		{
			bool visible2 = !wallSection.DisabledByUser && visible;
			foreach (MoldingObject molding in wallSection.Moldings)
			{
				foreach (MoldingObjectRenderer visual in molding.Visuals)
				{
					RefreshRendererVisibility(visual.MeshRenderer, visual.MeshCollider, visible2, invisibleBecauseOfLayers);
				}
			}
			RefreshWallSectionVisibility(wallSection, visible, invisibleBecauseOfLayers);
			RefreshFenceVisibility(wallSection, visible, invisibleBecauseOfLayers);
		}
	}

	private void RefreshFenceVisibility(SegmentWallSectionObject wallSection, bool visible, bool invisibleBecauseOfLayers)
	{
		RefreshRendererVisibility(wallSection.Fence.MeshRenderer, wallSection.Fence.MeshCollider, visible, invisibleBecauseOfLayers);
		if (wallSection.Wall.NodeA != null)
		{
			RefreshRendererVisibility(((NodeWallObject)wallSection.Wall.NodeA).FencePost.GetFenceMeshRenderer(), null, visible, invisibleBecauseOfLayers);
		}
		if (wallSection.Wall.NodeB != null)
		{
			RefreshRendererVisibility(((NodeWallObject)wallSection.Wall.NodeB).FencePost.GetFenceMeshRenderer(), null, visible, invisibleBecauseOfLayers);
		}
	}

	private void RefreshWallSectionVisibility(SegmentWallSectionObject wallSection, bool visible, bool invisibleBecauseOfLayers)
	{
		RefreshRendererVisibility(wallSection.SideA.MeshRenderer, wallSection.SideA.MeshCollider, visible, invisibleBecauseOfLayers);
		RefreshRendererVisibility(wallSection.SideB.MeshRenderer, wallSection.SideB.MeshCollider, visible, invisibleBecauseOfLayers);
		RefreshRendererVisibility(wallSection.Top.MeshRenderer, wallSection.Top.MeshCollider, visible, invisibleBecauseOfLayers);
	}

	private void RefreshRendererVisibility(MeshRenderer renderer, MeshCollider collider, bool visible, bool invisibleBecauseOfLayers)
	{
		UnityLayersManager.GameObjectsLayers gameObjects = UnityLayersManager.Instance.GameObjects;
		if (renderer != null)
		{
			if (invisibleBecauseOfLayers)
			{
				renderer.enabled = false;
			}
			else
			{
				renderer.enabled = true;
				renderer.shadowCastingMode = (visible ? ShadowCastingMode.On : ShadowCastingMode.ShadowsOnly);
			}
		}
		if (collider != null)
		{
			collider.gameObject.layer = (visible ? gameObjects.Wall : gameObjects.WallInvisible);
		}
	}
}
