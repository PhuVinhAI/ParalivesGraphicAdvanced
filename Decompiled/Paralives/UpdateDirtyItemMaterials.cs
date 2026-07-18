using System.Diagnostics;
using Setting;

public class UpdateDirtyItemMaterials : ParaSystemBase
{
	public override void Update()
	{
		ItemManager instance = ItemManager.Instance;
		if (instance.DirtyMaterials.Count == 0)
		{
			return;
		}
		ItemStates itemStateSettings = Settings.Get<ItemStates>();
		Surfaces surfacesSettings = Settings.Get<Surfaces>();
		ItemAutoTiling autoTilingSettings = Settings.Get<ItemAutoTiling>();
		Player player = PlayerManager.Instance.GetHybridPlayer(0).Player;
		bool enableMouseOverEffects = Settings.Get<Cursors>().EnableMouseOverEffects;
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		while (instance.DirtyMaterials.Count > 0)
		{
			ItemMeshReference item = instance.DirtyMaterials[0];
			instance.DirtyMaterials.RemoveAt(0);
			instance.UpdateItemMaterial(item, itemStateSettings, surfacesSettings, autoTilingSettings, player, enableMouseOverEffects);
			if (GameLoadingManager.State == State.Game && stopwatch.ElapsedMilliseconds > 20)
			{
				break;
			}
		}
	}
}
