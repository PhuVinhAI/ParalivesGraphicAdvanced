using UnityEngine;

public class TakeItemProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null)
		{
			return _errorResult;
		}
		ItemManager.Instance.DisconnectItem(itemRoot);
		AssetCharacterDataInteraction interaction = data.Interaction;
		if (outcome.MakeTakenItemCreatedItem)
		{
			interaction.ItemCreatedInstanceID = itemRoot.InstanceID;
		}
		if (outcome.InjectSkinFromItemIntoInteraction)
		{
			interaction.OriginalSkinGUID = itemRoot.CurrentSkinGUID;
		}
		if (outcome.MakeItemPlacedOnClickedItem)
		{
			interaction.ItemInstanceID = itemRoot.ItemPlacedOn.InstanceID;
		}
		itemRoot.CharacterHoldingGUID = data.CharacterGUID;
		itemRoot.CharacterHoldingBodyLocatorGUID = outcome.BodyLocatorGUID;
		ItemManager.Instance.AddAnimationItem(data.CharacterGUID, outcome.BodyLocatorGUID, itemRoot.CatalogueGUID, itemRoot.gameObject, Vector3.zero, Vector3.zero);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Take item";
	}
}
