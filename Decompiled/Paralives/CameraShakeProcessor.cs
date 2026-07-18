public class CameraShakeProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.CameraShakeProfile == 0L)
		{
			return _errorResult;
		}
		PlayerManager.Instance.HybridPlayer1.Player.ShakeCamera(outcome.CameraShakeProfile);
		return _normalResult;
	}
}
