using Setting;
using UnityEngine;

public class IncrementTerrainBrushIntensityEvent : ParaMessageSystem<MessageIncrementTerrainBrushIntensity>
{
	public override void UpdateMessage(MessageIncrementTerrainBrushIntensity message)
	{
		Setting.Terrain terrain = Settings.Get<Setting.Terrain>();
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		if (player.State == GameStates.Terrain)
		{
			float num = terrain.MaxBrushIntensity - terrain.MinBrushIntensity;
			float num2 = message.BrushIntensityIncrement * num;
			float value = player.CurrentTerrainBrushIntensity + num2;
			player.CurrentTerrainBrushIntensity = Mathf.Clamp(value, terrain.MinBrushIntensity, terrain.MaxBrushIntensity);
		}
	}
}
