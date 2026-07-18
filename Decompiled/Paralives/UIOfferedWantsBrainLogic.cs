using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UIOfferedWantsBrainLogic : UIListItemBase
{
	[Header("References")]
	public TranslatedText BrainLogicLabel;

	public UIList OfferedWantsList;

	public void Init(ulong brainLogicGUID, List<AssetCharacterOfferedWant> offeredWants)
	{
		OfferedWantsList.DeactivateAndPoolAllItems();
		BrainTriggerAndLogic brainTriggerAndLogicByGUID = Settings.Get<BrainLogic>().GetBrainTriggerAndLogicByGUID(brainLogicGUID);
		BrainLogicLabel.Key = "BrainLogic_" + brainTriggerAndLogicByGUID.DisplayName;
		int num = 0;
		foreach (AssetCharacterOfferedWant offeredWant in offeredWants)
		{
			OfferedWantsList.GetItemAtIndex<UIOfferedWantsItem>(num++).Init(offeredWant);
		}
	}
}
