using System.Collections.Generic;
using System.Diagnostics;
using Setting;
using UnityEngine;

public class UpdateDirtyPlatformMaterials : ParaSystemBase
{
	public override void Update()
	{
		if (ZoneManager.Instance.DirtyPlatformMaterials.Count == 0)
		{
			return;
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		Surfaces surfaces = Settings.Get<Surfaces>();
		bool enableMouseOverEffects = Settings.Get<Cursors>().EnableMouseOverEffects;
		while (ZoneManager.Instance.DirtyPlatformMaterials.Count > 0)
		{
			ZoneWallPlatformObject zoneWallPlatformObject = ZoneManager.Instance.DirtyPlatformMaterials[0];
			ZoneManager.Instance.DirtyPlatformMaterials.RemoveAt(0);
			ZoneWallPlatformRenderer topRenderer = zoneWallPlatformObject.TopRenderer;
			ZoneWallPlatformRenderer undersideRenderer = zoneWallPlatformObject.UndersideRenderer;
			if (topRenderer == null || undersideRenderer == null)
			{
				continue;
			}
			Player player = PlayerManager.Instance.GetHybridPlayer(0).Player;
			bool flag = false;
			bool flag2 = player.PlatformHovered == zoneWallPlatformObject && enableMouseOverEffects;
			if (player.State == GameStates.Painting && player.PaintCategory != PaintCategory.Floors)
			{
				flag2 = false;
			}
			if (flag2)
			{
				flag = player.State == GameStates.Bulldozer;
			}
			Color[] array = ((zoneWallPlatformObject.PreviewColors == null) ? zoneWallPlatformObject.Colors : zoneWallPlatformObject.PreviewColors);
			if (Settings.Get<Wall>().ShowClusterDebug && zoneWallPlatformObject.WallZone.Cluster != -1)
			{
				array[0] = Color.HSVToRGB((float)zoneWallPlatformObject.WallZone.Cluster / 15f % 15f, 1f, 1f);
			}
			ulong num = ((zoneWallPlatformObject.PreviewSurfaceGUID != 0L) ? zoneWallPlatformObject.PreviewSurfaceGUID : zoneWallPlatformObject.SurfaceGUID);
			Surface surfaceByGUID = surfaces.GetSurfaceByGUID(num);
			if (surfaceByGUID != null)
			{
				ZoneDefinition zoneDefinition = ZoneDefinition.OneZoneNew;
				if (surfaceByGUID.ColorZoneMap != 0L)
				{
					zoneDefinition = ZoneDefinition.ColorZoneMapNew;
				}
				bool withBatching = !flag && !flag2 && !zoneWallPlatformObject.DisabledButVisible && zoneWallPlatformObject.FloorOrientation == 0f && surfaces.EnableMaterialBatching;
				Material material = MaterialBuilder.Init().WithColorZoneDefinition(zoneDefinition).WithSurfaces(new List<ulong> { num, num, num, num })
					.IsFlashingRed(flag)
					.WithColorZoneMap(surfaceByGUID.ColorZoneMap, surfaceByGUID.ColorZoneMapTiling)
					.WithColors(array)
					.IsFloor()
					.IsDisabledButVisible(zoneWallPlatformObject.DisabledButVisible)
					.UpdateMaterial(topRenderer.MeshRenderer, withBatching);
				material.SetFloat("_Rotation", zoneWallPlatformObject.FloorOrientation);
				material.SetFloat("_Rotation", zoneWallPlatformObject.FloorOrientation);
				if (zoneWallPlatformObject.HasOrientationArrows)
				{
					material.SetTexture("_DetailTexture", AssetManager.Instance.GetTexture(Settings.Get<UIIcons>().FloorOrientationIconGUID));
				}
				else
				{
					material.SetTexture("_DetailTexture", null);
				}
				topRenderer.MeshRenderer.material = material;
				undersideRenderer.MeshRenderer.material = material;
				if (GameLoadingManager.State == State.Game && stopwatch.ElapsedMilliseconds > 20)
				{
					break;
				}
			}
		}
	}
}
