using Setting;

public class InjectSkinProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (outcome.SkinToInject != 0L)
		{
			itemRoot.SetupSkin(outcome.SkinToInject);
		}
		else
		{
			if (outcome.ItemSkinType == 0L)
			{
				return _errorResult;
			}
			itemRoot.SetupSkin(Settings.Get<Skins>().GetRandomSkinByType(outcome.ItemSkinType));
		}
		return _normalResult;
	}
}
