using Setting;

public class UpdateItemLightsToOpenThemAtNight : ParaSystemBase
{
	public override void Update()
	{
		Astronomy astronomy = Settings.Get<Astronomy>();
		if (!astronomy.AutomaticalyTurnOnAtNight || PlayerManager.Instance.Players[0].State == GameStates.PrefabEditor)
		{
			return;
		}
		foreach (ItemObjectLight light in ItemManager.Instance.Lights)
		{
			float num = (float)(light.GetInstanceID() % 15) / 15f;
			bool flag = ParaTime.DayNightRatio <= astronomy.DayNightRatioTreshold + astronomy.DayNightRatioTresholdDelayBasedOnItemID * num;
			if (light.gameObject.activeInHierarchy != flag)
			{
				light.gameObject.SetActive(flag);
				ItemObjectRoot componentInParent = light.GetComponentInParent<ItemObjectRoot>();
				if (componentInParent != null)
				{
					ItemManager.Instance.ProcessStateEffectRule(componentInParent, new ItemEffects
					{
						Duration = 0f,
						State = Settings.Get<ItemStates>().ItemIsOn,
						StateEffect = StateRuleEffect.SetValue,
						Value = (flag ? 1 : 0)
					}, dirtyLot: false);
				}
			}
		}
	}
}
