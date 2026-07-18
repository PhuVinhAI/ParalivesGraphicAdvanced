public class StopAudioProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.AudioContainer == 0L || outcome.AudioContainer.IsPlaying())
		{
			return _errorResult;
		}
		outcome.AudioContainer.Stop();
		return _normalResult;
	}
}
