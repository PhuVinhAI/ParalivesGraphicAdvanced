using Setting;

public class CanPayFastTravelCostEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		FastTravelMethod fastTravelMethodByGUID = Settings.Get<FastTravelMethods>().GetFastTravelMethodByGUID(requirement.FastTravelMethod);
		if (fastTravelMethodByGUID == null)
		{
			return false;
		}
		return MoneyManager.Instance.Money >= PlayerManager.Instance.HybridPlayer1.Player.SelectedCharactersGUID.Count * fastTravelMethodByGUID.Cost;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "(NULL)";
		FastTravelMethod fastTravelMethodByGUID = Settings.Get<FastTravelMethods>().GetFastTravelMethodByGUID(requirement.FastTravelMethod);
		if (fastTravelMethodByGUID != null)
		{
			text = fastTravelMethodByGUID.Cost + "<sprite name=\"Money\" tint=1> per character";
		}
		return "Can pay fast travel cost: " + text;
	}
}
