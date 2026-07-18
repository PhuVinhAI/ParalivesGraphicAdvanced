using System.Collections.Generic;

public class UpdateDisabledVisibleVerticalSections : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.State == GameStates.PlaceSegment || player.PlatformSelected != null || player.SegmentSelected != null || player.State == GameStates.Bulldozer || player.State == GameStates.ReplaceWallWithFence)
		{
			ShowAllDisabledWallSections(player);
		}
		else
		{
			if (SegmentManager.Instance.DirtyDisabledButVisibleVerticalSections.Count <= 0)
			{
				return;
			}
			foreach (SegmentWallSectionObject dirtyDisabledButVisibleVerticalSection in SegmentManager.Instance.DirtyDisabledButVisibleVerticalSections)
			{
				if (!(dirtyDisabledButVisibleVerticalSection == null))
				{
					if (dirtyDisabledButVisibleVerticalSection.gameObject != null && dirtyDisabledButVisibleVerticalSection.DisabledButVisible)
					{
						dirtyDisabledButVisibleVerticalSection.gameObject.SetActive(value: false);
						dirtyDisabledButVisibleVerticalSection.DisabledButVisible = false;
					}
					if (dirtyDisabledButVisibleVerticalSection.Wall != null && dirtyDisabledButVisibleVerticalSection.Wall.OutlineSection != null && dirtyDisabledButVisibleVerticalSection.Wall.OutlineSection.DisabledButVisible)
					{
						dirtyDisabledButVisibleVerticalSection.Wall.OutlineSection.gameObject.SetActive(value: false);
						dirtyDisabledButVisibleVerticalSection.Wall.OutlineSection.DisabledButVisible = false;
					}
				}
			}
			SegmentManager.Instance.DirtyDisabledButVisibleVerticalSections.Clear();
		}
	}

	private void ShowAllDisabledWallSections(Player player)
	{
		foreach (SegmentObject segmentsInOwnLot in SegmentManager.Instance.GetSegmentsInOwnLots())
		{
			if (segmentsInOwnLot.SegmentType == SegmentTypes.Wall)
			{
				ShowDisabledWallSectionsOnSegment(segmentsInOwnLot as SegmentWallObject, player);
			}
		}
	}

	private void ShowDisabledWallSectionsOnSegment(SegmentWallObject segment, Player player)
	{
		bool flag = false;
		List<SegmentWallSectionObject> wallSections = segment.WallSections;
		bool flag2 = player.SegmentSelected == segment;
		if (segment.InvisibleBecauseOfCamera || segment.InvisibleBecauseOfLayers || segment.InvisibleBecauseOfWallMode)
		{
			return;
		}
		foreach (SegmentWallSectionObject item in wallSections)
		{
			if (item.DisabledByUser)
			{
				bool flag3 = true;
				if (flag2 && wallSections[player.SegmentSectionSelectedIndex].InstanceID != item.InstanceID && item.DisabledButVisible)
				{
					flag3 = false;
				}
				if (flag3 && !item.GameObject.activeInHierarchy)
				{
					flag = true;
					item.DisabledButVisible = true;
					item.gameObject.SetActive(value: true);
					SegmentManager.Instance.DirtyDisabledButVisibleVerticalSections.Add(item);
				}
				if (!item.SideA.MeshCollider.enabled)
				{
					item.SideA.MeshCollider.enabled = true;
					item.SideB.MeshCollider.enabled = true;
					item.Top.MeshCollider.enabled = true;
				}
			}
		}
		if (flag)
		{
			SegmentManager.Instance.DirtyMaterials.AddUnique(segment);
		}
	}
}
