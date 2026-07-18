using System.Collections.Generic;
using UnityEngine;

public class SegmentWallSectionObject : MonoBehaviour
{
	public int InstanceID;

	public int Layer;

	public GameObject GameObject;

	public int StartHeight;

	public int EndHeight;

	public SegmentWallObject Wall;

	public Color[] ColorsSideA;

	public Color[] ColorsSideB;

	public Color[] PreviewColors;

	public ulong SurfaceSideAGUID;

	public ulong SurfaceSideBGUID;

	public ulong SurfacePreviewedGUID;

	public float LengthOffsetNodeASideA;

	public float LengthOffsetNodeBSideA;

	public float LengthOffsetNodeASideB;

	public float LengthOffsetNodeBSideB;

	public SegmentWallSectionRenderer SideA;

	public SegmentWallSectionRenderer SideB;

	public SegmentWallSectionNavmeshCollider NavmeshColliderSideA;

	public SegmentWallSectionNavmeshCollider NavmeshColliderSideB;

	public SegmentWallSectionRenderer Top;

	public bool IsFence;

	public ulong FenceGUID;

	public SegmentWallSectionRenderer Fence;

	public Color[] FenceColors;

	public bool WasManuallySplit;

	public bool IsPreviewingA;

	public bool IsPreviewingB;

	public bool IsPreviewA;

	public List<ItemObjectRoot> ItemsOnThis = new List<ItemObjectRoot>();

	public List<MoldingObject> Moldings = new List<MoldingObject>();

	private bool _disabledButVisible;

	private bool _disabledByUser;

	public int RealEndHeight { get; set; }

	public float LengthDiffSideA => 0f - LengthOffsetNodeASideA + (0f - LengthOffsetNodeBSideA);

	public float LengthDiffSideB => 0f - LengthOffsetNodeASideB + (0f - LengthOffsetNodeBSideB);

	public bool DisabledByUser
	{
		get
		{
			return _disabledByUser;
		}
		set
		{
			_disabledByUser = value;
			SetIgnoreFromBuild(value);
		}
	}

	public bool DisabledButVisible
	{
		get
		{
			return _disabledButVisible;
		}
		set
		{
			if (value)
			{
				SegmentManager.Instance.DisabledButVisibleVerticalSections.AddUnique(this);
			}
			else
			{
				SegmentManager.Instance.DisabledButVisibleVerticalSections.Remove(this);
			}
			SetIgnoreFromBuild(value);
			_disabledButVisible = value;
		}
	}

	public int MeshRequestID { get; set; } = -1;

	public bool MeshRequestAsync { get; set; }

	public Vector3 SideCheckNormal { get; set; }

	public bool IsEmpty
	{
		get
		{
			if (!IsFence)
			{
				return DisabledByUser;
			}
			return false;
		}
	}

	public void ChangeLayers(bool visible)
	{
		UnityLayersManager.GameObjectsLayers gameObjects = UnityLayersManager.Instance.GameObjects;
		SideA.gameObject.layer = (visible ? gameObjects.Wall : gameObjects.WallInvisible);
		SideB.gameObject.layer = (visible ? gameObjects.Wall : gameObjects.WallInvisible);
		Top.gameObject.layer = (visible ? gameObjects.Wall : gameObjects.WallInvisible);
	}

	public void SetIgnoreFromBuild(bool ignoreFromBuild)
	{
		NavmeshColliderSideA.NavMeshModifier.ignoreFromBuild = ignoreFromBuild;
		NavmeshColliderSideB.NavMeshModifier.ignoreFromBuild = ignoreFromBuild;
	}

	private void OnDestroy()
	{
		SegmentManager.Instance.DirtyDisabledButVisibleVerticalSections.Remove(this);
		SegmentManager.Instance.DisabledButVisibleVerticalSections.Remove(this);
	}

	private void Awake()
	{
		GameObject = base.gameObject;
	}
}
