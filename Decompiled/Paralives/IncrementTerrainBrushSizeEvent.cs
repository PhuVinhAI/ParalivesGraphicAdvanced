using Setting;
using UnityEngine;

public class IncrementTerrainBrushSizeEvent : ParaMessageSystem<MessageIncrementTerrainBrushSize>
{
	public override void UpdateMessage(MessageIncrementTerrainBrushSize message)
	{
		Setting.Terrain terrain = Settings.Get<Setting.Terrain>();
		Player player = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player;
		if (player.State == GameStates.Terrain)
		{
			(float Min, float Max) brushRadiusRange = terrain.GetBrushRadiusRange(player.CurrentTerrainTool);
			float item = brushRadiusRange.Min;
			float item2 = brushRadiusRange.Max;
			float num = item2 - item;
			float num2 = message.BrushSizeIncrement * num;
			float value = player.CurrentTerrainBrushSize + num2;
			player.CurrentTerrainBrushSize = Mathf.Clamp(value, item, item2);
		}
	}
}
