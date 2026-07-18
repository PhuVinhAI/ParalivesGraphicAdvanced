using System.Collections.Generic;
using Setting;

public class LotHasActiveLotItemLayerEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(data.LotGUID);
		if (lotByGUID == null)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
			if (characterByGUID != null)
			{
				lotByGUID = LotManager.Instance.GetLotByGUID(CharacterManager.Instance.GetLotForCharacter(characterByGUID));
			}
		}
		if (lotByGUID == null)
		{
			return false;
		}
		foreach (KeyValuePair<ulong, List<AssetLot>> lotsWithLotItemLayer in LotManager.Instance.LotsWithLotItemLayers)
		{
			if (!LotManager.Instance.ActiveLotItemLayers.Contains(lotsWithLotItemLayer.Key) || (requirement.LotItemLayer != lotsWithLotItemLayer.Key && requirement.LotItemLayer != 0L))
			{
				continue;
			}
			foreach (AssetLot item in lotsWithLotItemLayer.Value)
			{
				if (item.GUID == lotByGUID.GUID)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		LotItemLayer lotItemLayerByGUID = Settings.Get<LotItemLayers>().GetLotItemLayerByGUID(requirement.LotItemLayer);
		if (requirement.LotItemLayer != 0L)
		{
			if (lotItemLayerByGUID != null)
			{
				return "Lot has active item layer: " + lotItemLayerByGUID.DisplayName;
			}
			return "Lot has UNKNWON active item layer";
		}
		return "Lot has any active item layer";
	}
}
