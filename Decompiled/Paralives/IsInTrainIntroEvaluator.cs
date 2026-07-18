public class IsInTrainIntroEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(data.PlayerIndex);
		if (hybridPlayer == null)
		{
			return false;
		}
		return hybridPlayer.Player.IsInIntro;
	}
}
