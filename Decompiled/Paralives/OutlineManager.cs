using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class OutlineManager : MonoBehaviour
{
	public LineRenderer SelectedLineRenderer;

	public LineRenderer HoverLineRenderer;

	public LineRenderer AlignmentLineRenderer;

	public Transform SelectedLineRendererTarget;

	public Transform HoverLineRendererTarget;

	public Transform AlignmentLineRendererTarget;

	public static OutlineManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
		CreateLineRenderer();
	}

	private void CreateLineRenderer()
	{
		GameObject gameObject = new GameObject("Outline Selected");
		SelectedLineRenderer = gameObject.AddComponent<LineRenderer>();
		SelectedLineRenderer.startWidth = 0.04f;
		SelectedLineRenderer.endWidth = 0.04f;
		SelectedLineRenderer.loop = true;
		SelectedLineRenderer.useWorldSpace = true;
		SelectedLineRenderer.alignment = LineAlignment.View;
		SelectedLineRenderer.shadowCastingMode = ShadowCastingMode.Off;
		SelectedLineRenderer.receiveShadows = false;
		SelectedLineRenderer.numCornerVertices = 2;
		SelectedLineRenderer.gameObject.layer = 13;
		gameObject = new GameObject("Outline Hover");
		HoverLineRenderer = gameObject.AddComponent<LineRenderer>();
		HoverLineRenderer.startWidth = 0.04f;
		HoverLineRenderer.endWidth = 0.04f;
		HoverLineRenderer.loop = true;
		HoverLineRenderer.useWorldSpace = true;
		HoverLineRenderer.alignment = LineAlignment.View;
		HoverLineRenderer.shadowCastingMode = ShadowCastingMode.Off;
		HoverLineRenderer.receiveShadows = false;
		HoverLineRenderer.numCornerVertices = 2;
		HoverLineRenderer.gameObject.layer = 13;
		gameObject = new GameObject("Outline Alignment");
		AlignmentLineRenderer = gameObject.AddComponent<LineRenderer>();
		AlignmentLineRenderer.startWidth = 0.04f;
		AlignmentLineRenderer.endWidth = 0.04f;
		AlignmentLineRenderer.loop = true;
		AlignmentLineRenderer.useWorldSpace = true;
		AlignmentLineRenderer.alignment = LineAlignment.View;
		AlignmentLineRenderer.shadowCastingMode = ShadowCastingMode.Off;
		AlignmentLineRenderer.receiveShadows = false;
		AlignmentLineRenderer.numCornerVertices = 2;
		AlignmentLineRenderer.gameObject.layer = 13;
	}

	public Material GetCharacterOutlineMaterial(bool isHovered)
	{
		if (isHovered)
		{
			return MaterialReferences.Instance.OutlineMaterials.CharacterHover;
		}
		return null;
	}

	public Material GetItemOutlineMaterial(bool isHovered, bool isSelected, bool isBulldozed, bool isUsedForAlignment)
	{
		if (isUsedForAlignment)
		{
			return MaterialReferences.Instance.OutlineMaterials.ItemUsedToCreateAlignment;
		}
		if (isBulldozed)
		{
			return MaterialReferences.Instance.OutlineMaterials.ItemIllegal;
		}
		if (isSelected)
		{
			return null;
		}
		if (isHovered)
		{
			return MaterialReferences.Instance.OutlineMaterials.ItemHover;
		}
		return null;
	}

	private Material GetPlatformOutlineMaterial(bool isHovered, bool isSelected, bool isBulldozed, bool isUsedForAlignment)
	{
		if (isUsedForAlignment)
		{
			return MaterialReferences.Instance.OutlineMaterials.WallUsedToCreateAlignment;
		}
		if (isBulldozed)
		{
			return MaterialReferences.Instance.OutlineMaterials.PlatformIllegal;
		}
		if (isSelected)
		{
			return MaterialReferences.Instance.OutlineMaterials.PlatformSelected;
		}
		if (isHovered)
		{
			return MaterialReferences.Instance.OutlineMaterials.PlatformHover;
		}
		return null;
	}

	public void UpdateOutlineOn(ZoneWallPlatformObject platform, bool isHovered, bool isSelected, bool isBulldozed, bool isUsedForAlignment)
	{
		LineRenderer lineRenderer = UpdateAndGetLineRenderer(platform.transform, isSelected, isHovered || isBulldozed, isUsedForAlignment);
		if (lineRenderer == null)
		{
			return;
		}
		List<Vector3> list = new List<Vector3>();
		foreach (ZoneSegment segment in platform.WallZone.Segments)
		{
			if (segment.FromAToB)
			{
				list.AddRange(segment.Segment.SegmentPoints);
				continue;
			}
			List<Vector3> list2 = segment.Segment.SegmentPoints.ToList();
			list2.Reverse();
			list.AddRange(list2);
		}
		Vector3[] array = list.ToArray();
		lineRenderer.material = GetPlatformOutlineMaterial(isHovered, isSelected, isBulldozed, isUsedForAlignment);
		lineRenderer.positionCount = array.Length;
		float y = platform.TopRenderer.transform.position.y;
		for (int i = 0; i < array.Length; i++)
		{
			lineRenderer.SetPosition(i, new Vector3(array[i].x, y, array[i].z));
		}
	}

	public void UpdateOutlineOn(SegmentWallSectionObject wallSection, bool isHovered, bool isSelected, bool isBulldozed, bool isUsedForAlignment)
	{
		LineRenderer lineRenderer = UpdateAndGetLineRenderer(wallSection.transform, isSelected, isHovered || isBulldozed, isUsedForAlignment);
		if (!(lineRenderer == null))
		{
			List<Vector3> segmentPoints = wallSection.Wall.SegmentPoints;
			lineRenderer.material = GetPlatformOutlineMaterial(isHovered, isSelected, isBulldozed, isUsedForAlignment);
			lineRenderer.positionCount = segmentPoints.Count * 2;
			Wall wall = Settings.Get<Wall>();
			Vector3 vector = Vector3.up * (wallSection.EndHeight - wallSection.StartHeight) * wall.StepHeight;
			vector.y += wallSection.transform.position.y;
			Vector3 vector2 = Vector3.up * wallSection.transform.position.y;
			for (int i = 0; i < segmentPoints.Count; i++)
			{
				lineRenderer.SetPosition(i, segmentPoints[i] + vector2);
				lineRenderer.SetPosition(lineRenderer.positionCount - i - 1, segmentPoints[i] + vector);
			}
		}
	}

	public void UpdateOutlineOn(SegmentWallObject wall, bool isHovered, bool isSelected, bool isBulldozed, bool isUsedForAlignment)
	{
		LineRenderer lineRenderer = UpdateAndGetLineRenderer(wall.transform, isSelected, isHovered || isBulldozed, isUsedForAlignment);
		if (!(lineRenderer == null))
		{
			List<Vector3> segmentPoints = wall.SegmentPoints;
			float num = 0f;
			if (wall.WallSections.Count > 0)
			{
				num = wall.WallSections[0].transform.position.y;
			}
			lineRenderer.material = GetPlatformOutlineMaterial(isHovered, isSelected, isBulldozed, isUsedForAlignment);
			lineRenderer.positionCount = segmentPoints.Count * 2;
			Wall wall2 = Settings.Get<Wall>();
			Vector3 vector = Vector3.up * wall.Height * wall2.StepHeight;
			vector.y += num;
			Vector3 vector2 = Vector3.up * num;
			for (int i = 0; i < segmentPoints.Count; i++)
			{
				lineRenderer.SetPosition(i, segmentPoints[i] + vector2);
				lineRenderer.SetPosition(lineRenderer.positionCount - i - 1, segmentPoints[i] + vector);
			}
		}
	}

	private LineRenderer UpdateAndGetLineRenderer(Transform target, bool isSelection, bool isHover, bool isUsedForAlignment)
	{
		if (isSelection)
		{
			if (SelectedLineRendererTarget != target)
			{
				SelectedLineRendererTarget = target;
				SelectedLineRenderer.enabled = true;
			}
			if (HoverLineRendererTarget == target)
			{
				HoverLineRendererTarget = null;
				HoverLineRenderer.enabled = false;
			}
			if (AlignmentLineRendererTarget == target)
			{
				AlignmentLineRendererTarget = null;
				AlignmentLineRenderer.enabled = false;
			}
			return SelectedLineRenderer;
		}
		if (isHover)
		{
			if (HoverLineRendererTarget != target)
			{
				HoverLineRendererTarget = target;
				HoverLineRenderer.enabled = true;
			}
			return HoverLineRenderer;
		}
		if (isUsedForAlignment)
		{
			if (AlignmentLineRendererTarget != target)
			{
				AlignmentLineRendererTarget = target;
				AlignmentLineRenderer.enabled = true;
			}
			return AlignmentLineRenderer;
		}
		if (HoverLineRendererTarget == target)
		{
			HoverLineRendererTarget = null;
			HoverLineRenderer.enabled = false;
		}
		if (SelectedLineRendererTarget == target)
		{
			SelectedLineRendererTarget = null;
			SelectedLineRenderer.enabled = false;
		}
		if (AlignmentLineRendererTarget == target)
		{
			AlignmentLineRendererTarget = null;
			AlignmentLineRenderer.enabled = false;
		}
		return null;
	}
}
