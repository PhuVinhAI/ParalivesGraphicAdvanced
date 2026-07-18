using System.Collections.Generic;
using Setting;
using Unity.Mathematics;

public class CancelTerrainTools : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.LastFrameTerrainHeightTool.IsSome(out var value) && (player.State != GameStates.Terrain || player.CurrentTerrainTool != TerrainTools.Height || player.CurrentTerrainHeightTool != value))
		{
			switch (value)
			{
			case TerrainHeightTools.Elevate:
				CancelScupltTerrain(player);
				break;
			case TerrainHeightTools.Lower:
				CancelScupltTerrain(player);
				break;
			case TerrainHeightTools.Smooth:
				CancelSmoothTerrain(player);
				break;
			case TerrainHeightTools.Flatten:
				CancelFlattenTerrain(player);
				break;
			}
			player.LastFrameTerrainHeightTool = Option<TerrainHeightTools>.None;
		}
		if (player.LastFrameWasUsingTerrainMaterialTool && (player.State != GameStates.Terrain || player.CurrentTerrainTool != TerrainTools.Terrain3DMesh))
		{
			CancelMaterialTool(player);
		}
	}

	private void CancelFlattenTerrain(Player player)
	{
		player.StartedTerrainAction = false;
		TerrainManager instance = TerrainManager.Instance;
		foreach (KeyValuePair<int2, float> currentTerrainElevationChange in player.CurrentTerrainElevationChanges)
		{
			float heightAtHeightMapPosition = instance.GetHeightAtHeightMapPosition(currentTerrainElevationChange.Key.x, currentTerrainElevationChange.Key.y);
			float num = heightAtHeightMapPosition - currentTerrainElevationChange.Value;
			if (num != heightAtHeightMapPosition)
			{
				instance.SetHeightAtHeightMapPosition(currentTerrainElevationChange.Key.x, currentTerrainElevationChange.Key.y, num);
			}
		}
		player.CurrentTerrainElevationChanges.Clear();
		Settings.Get<Audio>().BuildMode.AudioFlattenTerrain.Stop();
		Settings.Get<Audio>().BuildMode.AudioFlattenTerrainEnd.Play();
	}

	private void CancelSmoothTerrain(Player player)
	{
		player.StartedTerrainAction = false;
		TerrainManager instance = TerrainManager.Instance;
		foreach (KeyValuePair<int2, float> currentTerrainElevationChange in player.CurrentTerrainElevationChanges)
		{
			float heightAtHeightMapPosition = instance.GetHeightAtHeightMapPosition(currentTerrainElevationChange.Key.x, currentTerrainElevationChange.Key.y);
			float num = heightAtHeightMapPosition - currentTerrainElevationChange.Value;
			if (num != heightAtHeightMapPosition)
			{
				instance.SetHeightAtHeightMapPosition(currentTerrainElevationChange.Key.x, currentTerrainElevationChange.Key.y, num);
			}
		}
		player.CurrentTerrainElevationChanges.Clear();
		Settings.Get<Audio>().BuildMode.AudioSmoothTerrain.Stop();
		Settings.Get<Audio>().BuildMode.AudioSmoothTerrainEnd.Play();
	}

	private void CancelScupltTerrain(Player player)
	{
		player.StartedTerrainAction = false;
		TerrainManager instance = TerrainManager.Instance;
		foreach (KeyValuePair<int2, float> currentTerrainElevationChange in player.CurrentTerrainElevationChanges)
		{
			float heightAtHeightMapPosition = instance.GetHeightAtHeightMapPosition(currentTerrainElevationChange.Key.x, currentTerrainElevationChange.Key.y);
			float num = heightAtHeightMapPosition - currentTerrainElevationChange.Value;
			if (num != heightAtHeightMapPosition)
			{
				instance.SetHeightAtHeightMapPosition(currentTerrainElevationChange.Key.x, currentTerrainElevationChange.Key.y, num);
			}
		}
		player.CurrentTerrainElevationChanges.Clear();
		Settings.Get<Audio>().BuildMode.AudioRaiseTerrain.Stop();
		Settings.Get<Audio>().BuildMode.AudioLowerTerrain.Stop();
	}

	private void CancelMaterialTool(Player player)
	{
		player.LastFrameTerrainHeightTool = Option<TerrainHeightTools>.None;
		player.LastFrameWasUsingTerrainMaterialTool = false;
		TerrainManager instance = TerrainManager.Instance;
		foreach (KeyValuePair<int2, (int, int)> currentTerrainMaterialChange in player.CurrentTerrainMaterialChanges)
		{
			instance.SetTerrainMaterialAt(currentTerrainMaterialChange.Key.x, currentTerrainMaterialChange.Key.y, currentTerrainMaterialChange.Value.Item1);
		}
		player.CurrentTerrainMaterialChanges.Clear();
		foreach (KeyValuePair<int2, (float[], float[])> currentTerrainSplatChange in player.CurrentTerrainSplatChanges)
		{
			instance.SetTerrainPaintPixels(currentTerrainSplatChange.Key.x, currentTerrainSplatChange.Key.y, currentTerrainSplatChange.Value.Item1);
		}
		player.CurrentTerrainSplatChanges.Clear();
		Terrain3DMeshItem terrain3DMeshByGUID = Settings.Get<Terrain>().GetTerrain3DMeshByGUID(player.SelectedTerrain3dMeshGUID);
		if (terrain3DMeshByGUID != null)
		{
			terrain3DMeshByGUID.AudioWhilePainting.Stop();
			terrain3DMeshByGUID.AudioEndPainting.Play();
		}
	}
}
