using System.Collections.Generic;
using UnityEngine;

public class ZoneWallPlatformObject : MonoBehaviour
{
	public int InstanceID;

	public ZoneWallObject WallZone;

	public int Height;

	public Color[] Colors;

	public Color[] PreviewColors;

	public ulong SurfaceGUID;

	public ulong PreviewSurfaceGUID;

	public float FloorOrientation;

	public float OriginalFloorOrientation;

	public bool IsCeiling;

	public bool DisabledButVisible;

	public bool DisabledByUser;

	public List<ItemObjectRoot> ItemsOnThis = new List<ItemObjectRoot>();

	public List<PathLink> NavMeshPathLinks = new List<PathLink>();

	public ZoneWallPlatformRenderer TopRenderer;

	public ZoneWallPlatformRenderer UndersideRenderer;

	public Transform NavMeshLinkParent;

	public MeshCollider NavMeshCollider;

	public MeshFilter NavMeshMeshFilter;

	public bool HasOrientationArrows;

	public List<Vector2> PreviousPoints = new List<Vector2>();

	public List<List<Vector2>> PreviousHoles = new List<List<Vector2>>();
}
