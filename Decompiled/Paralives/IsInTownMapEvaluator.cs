public class IsInTownMapEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (PlayerManager.Instance.GetHybridPlayer(data.PlayerIndex) == null)
		{
			return false;
		}
		UITownMap uITownMap = UI.Get<UITownMap>(data.PlayerIndex);
		if (uITownMap == null || !uITownMap.IsVisible)
		{
			return false;
		}
		return true;
	}
}
