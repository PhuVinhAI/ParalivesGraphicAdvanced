using Setting;

public class AddSecretProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.Secret == 0L)
		{
			return _errorResult;
		}
		AssetManager.Instance.GetCharacter(data.CharacterGUID).Data.Secrets.Add(new AssetCharacterSecretData
		{
			SecretGUID = outcome.Secret
		});
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Secret == 0L)
		{
			return "Add secret [Not set]";
		}
		Secrets.Secret secretByGUID = Settings.Get<Secrets>().GetSecretByGUID(outcome.Secret);
		if (secretByGUID == null)
		{
			return "Add secret [null]";
		}
		return "Add secret " + secretByGUID.DisplayName;
	}
}
