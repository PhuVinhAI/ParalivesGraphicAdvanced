public class OpenCommunityCenterDonationProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null || itemRoot.CommunityBundleGroupGUID == 0L)
		{
			return _errorResult;
		}
		UIInventory uIInventory = UI.Get<UIInventory>(0);
		uIInventory.Show();
		uIInventory.InitDonation(isMuseum: false, itemRoot.CommunityBundleGroupGUID);
		UIDonateToCommunityBundle uIDonateToCommunityBundle = UI.Get<UIDonateToCommunityBundle>(0);
		uIDonateToCommunityBundle.Show();
		uIDonateToCommunityBundle.InitBundleGroup(itemRoot.CommunityBundleGroupGUID);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Open Community Center donation UI";
	}
}
