using Setting;
using UnityEngine.Rendering;

public class UpdateDirtyPlatformVisibilities : ParaSystemBase
{
	public override void Update()
	{
		UnityLayersManager.GameObjectsLayers gameObjects = UnityLayersManager.Instance.GameObjects;
		bool ceilingsCastShadows = Settings.Get<Gameplay>().CeilingsCastShadows;
		foreach (ZoneObject dirtyVisibility in ZoneManager.Instance.DirtyVisibilities)
		{
			bool invisibleBecauseOfWallMode = dirtyVisibility.InvisibleBecauseOfWallMode;
			bool invisibleBecauseOfLayers = dirtyVisibility.InvisibleBecauseOfLayers;
			if (dirtyVisibility.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			ZoneWallObject obj = dirtyVisibility as ZoneWallObject;
			bool ceilingInvisibleBecauseOfLayers = dirtyVisibility.CeilingInvisibleBecauseOfLayers;
			bool undersideInvisibleBecauseOfCameraWallMode = dirtyVisibility.UndersideInvisibleBecauseOfCameraWallMode;
			bool flag = !invisibleBecauseOfWallMode && !invisibleBecauseOfLayers && !dirtyVisibility.InvisibleBecauseOfLotLoading;
			bool flag2 = !invisibleBecauseOfWallMode && !ceilingInvisibleBecauseOfLayers && !dirtyVisibility.CeilingInvisibleBecauseOfLotLoading;
			bool flag3 = flag && !undersideInvisibleBecauseOfCameraWallMode;
			foreach (ZoneWallPlatformObject platform in obj.Platforms)
			{
				if (!(platform.TopRenderer == null) && !(platform.UndersideRenderer == null))
				{
					bool flag4 = (platform.IsCeiling ? flag2 : flag);
					if (invisibleBecauseOfLayers || !flag4)
					{
						platform.TopRenderer.MeshRenderer.enabled = false;
					}
					else
					{
						platform.TopRenderer.MeshRenderer.enabled = true;
						platform.TopRenderer.MeshRenderer.shadowCastingMode = (flag4 ? ShadowCastingMode.On : ShadowCastingMode.ShadowsOnly);
					}
					if (ceilingInvisibleBecauseOfLayers)
					{
						platform.UndersideRenderer.MeshRenderer.shadowCastingMode = ((!flag3) ? (ceilingsCastShadows ? ShadowCastingMode.TwoSided : ShadowCastingMode.ShadowsOnly) : (ceilingsCastShadows ? ShadowCastingMode.TwoSided : ShadowCastingMode.Off));
					}
					platform.TopRenderer.MeshRenderer.gameObject.layer = (flag4 ? gameObjects.Floor : gameObjects.FloorInvisible);
					platform.UndersideRenderer.MeshRenderer.gameObject.layer = (flag3 ? gameObjects.Floor : gameObjects.FloorInvisible);
				}
			}
		}
		ZoneManager.Instance.DirtyVisibilities.Clear();
	}
}
