using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class SegmentWallObject : SegmentObject
{
	public List<int> WallSectionHeights = new List<int>();

	public List<SegmentWallSectionObject> WallSections = new List<SegmentWallSectionObject>();

	public int Thickness;

	public int Height;

	public SegmentWallSectionObject OutlineSection;

	private bool _isOutline;

	public override SegmentTypes SegmentType => SegmentTypes.Wall;

	public WallVerticalSectionPartSides OutsideSide { get; set; }

	public bool WaitingForSideCheck { get; set; }

	public bool CurrentColliderState { get; set; }

	public bool AlwaysMergedWithImpostor { get; set; }

	public bool IsOutline
	{
		get
		{
			return _isOutline;
		}
		set
		{
			if (_isOutline != value)
			{
				_isOutline = value;
				RefreshOutlineStatus();
			}
		}
	}

	public void RefreshOutlineStatus()
	{
		bool flag = true;
		if (base.InvisibleBecauseOfWallMode || base.InvisibleBecauseOfLayers || base.InvisibleBecauseOfCamera)
		{
			flag = false;
		}
		foreach (SegmentWallSectionObject wallSection in WallSections)
		{
			foreach (MoldingObject molding in wallSection.Moldings)
			{
				foreach (MoldingObjectRenderer visual in molding.Visuals)
				{
					RefreshRendererVisibility(visual.MeshRenderer, visual.MeshCollider, flag && !_isOutline && !wallSection.DisabledByUser);
				}
			}
			RefreshWallSectionVisibility(wallSection, flag && !_isOutline && !wallSection.DisabledByUser);
		}
		OutlineSection.gameObject.SetActive(_isOutline);
	}

	public override Bounds GetBounds()
	{
		return WallSections[0].SideA.MeshRenderer.bounds;
	}

	public bool IsDisabledByUser()
	{
		foreach (SegmentWallSectionObject wallSection in WallSections)
		{
			if (!wallSection.DisabledByUser)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsFence()
	{
		foreach (SegmentWallSectionObject wallSection in WallSections)
		{
			if (wallSection.IsFence && WallSections.Count == 1)
			{
				return true;
			}
		}
		return false;
	}

	private void RefreshWallSectionVisibility(SegmentWallSectionObject wallSection, bool visible)
	{
		RefreshRendererVisibility(wallSection.SideA.MeshRenderer, wallSection.SideA.MeshCollider, visible);
		RefreshRendererVisibility(wallSection.SideB.MeshRenderer, wallSection.SideB.MeshCollider, visible);
		RefreshRendererVisibility(wallSection.Top.MeshRenderer, wallSection.Top.MeshCollider, visible);
	}

	private void RefreshRendererVisibility(MeshRenderer renderer, MeshCollider collider, bool visible)
	{
		renderer.shadowCastingMode = (visible ? ShadowCastingMode.On : ShadowCastingMode.ShadowsOnly);
		if (collider != null)
		{
			collider.enabled = visible;
		}
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		foreach (SegmentWallSectionObject wallSection in WallSections)
		{
			Object.Destroy(wallSection.SideA.MeshRenderer.material);
			Object.Destroy(wallSection.SideA.MeshRenderer.sharedMaterial);
			Object.Destroy(wallSection.SideB.MeshRenderer.material);
			Object.Destroy(wallSection.SideB.MeshRenderer.sharedMaterial);
			Object.Destroy(wallSection.Top.MeshRenderer.material);
			Object.Destroy(wallSection.Top.MeshRenderer.sharedMaterial);
			Object.Destroy(wallSection.SideA.MeshFilter.mesh);
			Object.Destroy(wallSection.SideA.MeshFilter.sharedMesh);
			Object.Destroy(wallSection.SideB.MeshFilter.mesh);
			Object.Destroy(wallSection.SideB.MeshFilter.sharedMesh);
			Object.Destroy(wallSection.Top.MeshFilter.mesh);
			Object.Destroy(wallSection.Top.MeshFilter.sharedMesh);
			Object.Destroy(wallSection.SideA.MeshCollider.sharedMesh);
			Object.Destroy(wallSection.SideB.MeshCollider.sharedMesh);
			Object.Destroy(wallSection.Top.MeshCollider.sharedMesh);
		}
		Object.Destroy(OutlineSection.SideA.MeshRenderer.material);
		Object.Destroy(OutlineSection.SideA.MeshRenderer.sharedMaterial);
		Object.Destroy(OutlineSection.SideB.MeshRenderer.material);
		Object.Destroy(OutlineSection.SideB.MeshRenderer.sharedMaterial);
		Object.Destroy(OutlineSection.Top.MeshRenderer.material);
		Object.Destroy(OutlineSection.Top.MeshRenderer.sharedMaterial);
		Object.Destroy(OutlineSection.SideA.MeshFilter.mesh);
		Object.Destroy(OutlineSection.SideA.MeshFilter.sharedMesh);
		Object.Destroy(OutlineSection.SideB.MeshFilter.mesh);
		Object.Destroy(OutlineSection.SideB.MeshFilter.sharedMesh);
		Object.Destroy(OutlineSection.Top.MeshFilter.mesh);
		Object.Destroy(OutlineSection.Top.MeshFilter.sharedMesh);
		Object.Destroy(OutlineSection.SideA.MeshCollider.sharedMesh);
		Object.Destroy(OutlineSection.SideB.MeshCollider.sharedMesh);
		Object.Destroy(OutlineSection.Top.MeshCollider.sharedMesh);
	}

	public float GetLength()
	{
		float num = 0f;
		for (int i = 0; i < SegmentPoints.Count - 1; i++)
		{
			Vector3 a = SegmentPoints[i];
			Vector3 b = SegmentPoints[i + 1];
			num += Vector3.Distance(a, b);
		}
		return num;
	}

	public override int GetPrice()
	{
		return MoneyManager.GetWallCostFromWall(this);
	}
}
