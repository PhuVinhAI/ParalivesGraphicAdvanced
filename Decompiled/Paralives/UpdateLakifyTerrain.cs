using Unity.Mathematics;

public class UpdateLakifyTerrain : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.State == GameStates.Terrain && player.CurrentTerrainTool == TerrainTools.Water && !InputManager.Instance.IsPointerOverUI(player.PlayerIndex) && PlayerManager.Instance.GetHybridPlayer(player).ButtonConfirm.Down)
		{
			ModifyLake(player);
		}
	}

	private void ModifyLake(Player player)
	{
		float heightMapsPointSpacing = TerrainManager.Instance.Chunks.HeightMapsPointSpacing;
		bool isRisingLake = !player.MouseAndKeyboardOwner || !InputManager.ControlOrCommand;
		float3 xZPlanePosition = PlaneCastService.GetXZPlanePosition(player.PlayerIndex, InputManager.Instance.GetCursorPosition(player.PlayerIndex), 0uL);
		xZPlanePosition.y = 0f;
		int2 startCoord = new int2((int)math.round(xZPlanePosition.x / heightMapsPointSpacing), (int)math.round(xZPlanePosition.z / heightMapsPointSpacing));
		LakeManager.Instance.ModifyLakeAt(startCoord, isRisingLake);
	}
}
