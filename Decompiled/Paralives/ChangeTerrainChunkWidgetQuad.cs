using Unity.Mathematics;
using UnityEngine;

public class ChangeTerrainChunkWidgetQuad : MonoBehaviour
{
	public int2 Coords;

	private void OnMouseUp()
	{
		if (!InputManager.Instance.IsPointerOverUI(PlayerManager.Instance.HybridPlayer1.Player.PlayerIndex))
		{
			TerrainManager.Instance.CreateAndAddTerrainChunkAtCoords(Coords);
		}
	}
}
