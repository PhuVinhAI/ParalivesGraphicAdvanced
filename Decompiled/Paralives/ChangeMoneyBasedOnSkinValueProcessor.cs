using Setting;

public class ChangeMoneyBasedOnSkinValueProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ulong skinGUID = data.Interaction.SkinGUID;
		Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(skinGUID);
		if (skinByGUID == null)
		{
			return _errorResult;
		}
		SkinProperty property = skinByGUID.GetProperty(outcome.SkinMoneyProperty);
		if (property == null)
		{
			return _errorResult;
		}
		int price = property.Price;
		MoneyManager.Instance.ChangeMoney(-price, 0, "Process", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\OutcomeManager.cs", 3421);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = "...";
		if (outcome.SkinMoneyProperty != 0L)
		{
			SkinPropertyTag skinPropertyTagByGUID = Settings.Get<Skins>().GetSkinPropertyTagByGUID(outcome.SkinMoneyProperty);
			text = ((skinPropertyTagByGUID != null) ? skinPropertyTagByGUID.DisplayName : "null");
		}
		return "Change money based on skin property [" + text + "]";
	}
}
