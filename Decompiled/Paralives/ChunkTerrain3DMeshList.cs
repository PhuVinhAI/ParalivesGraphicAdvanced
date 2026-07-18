using System.Collections.Generic;
using UnityEngine;

public class ChunkTerrain3DMeshList
{
	public enum VisibilityStates
	{
		PerTransformCheck,
		PerTransformCheckDistanceOnly,
		PerTransformCheckFrustumOnly,
		ForcedVisibleFromDistance,
		HiddenFromChunkDistance,
		HiddenFromFrustum
	}

	public Dictionary<ulong, Terrain3DMeshList> Terrain3DMeshVisuals = new Dictionary<ulong, Terrain3DMeshList>();

	public Material Material;

	public VisibilityStates VisibilityState;

	public bool IsForcedHidden
	{
		get
		{
			if (VisibilityState != VisibilityStates.HiddenFromChunkDistance)
			{
				return VisibilityState == VisibilityStates.HiddenFromFrustum;
			}
			return true;
		}
	}

	public bool IsForcedVisible => VisibilityState == VisibilityStates.ForcedVisibleFromDistance;
}
