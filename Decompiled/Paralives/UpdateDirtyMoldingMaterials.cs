using Setting;
using UnityEngine;

public class UpdateDirtyMoldingMaterials : ParaSystemBase
{
	public override void Update()
	{
		if (MoldingManager.Instance.DirtyMaterials.Count == 0)
		{
			return;
		}
		Surfaces surfaceSetting = Settings.Get<Surfaces>();
		bool enableMouseOverEffects = Settings.Get<Cursors>().EnableMouseOverEffects;
		foreach (MoldingObject dirtyMaterial in MoldingManager.Instance.DirtyMaterials)
		{
			Player player = PlayerManager.Instance.GetHybridPlayer(0).Player;
			bool flag = player.MoldingHovered == dirtyMaterial && enableMouseOverEffects;
			bool bulldozeHover = flag && player.State == GameStates.Bulldozer;
			_ = ref dirtyMaterial.Data.Colors[0];
			Color[] colors = dirtyMaterial.Data.Colors;
			foreach (MoldingObjectRenderer visual in dirtyMaterial.Visuals)
			{
				MoldingElement moldingByGUID = Settings.Get<Moldings>().GetMoldingByGUID(dirtyMaterial.Data.MoldingSettingGUID);
				if (moldingByGUID != null && moldingByGUID.Surfaces != null && moldingByGUID.Surfaces.Length != 0)
				{
					MoldingManager.Instance.CreateOrUpdateMoldingMaterial(visual.MeshRenderer, moldingByGUID.Surfaces, colors, moldingByGUID.ColorZoneMap, surfaceSetting, flag, bulldozeHover);
				}
			}
		}
		MoldingManager.Instance.DirtyMaterials.Clear();
	}
}
