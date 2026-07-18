using System.Collections.Generic;

public class IsInOwnedLotEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		List<ulong> ownedLotsOfCharacterHousehold = HouseholdManager.Instance.GetOwnedLotsOfCharacterHousehold(character);
		if (ownedLotsOfCharacterHousehold == null)
		{
			return false;
		}
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(CharacterManager.Instance.GetLotForCharacter(character, canCheckLastFrequentedLot: false));
		if (character.Data.CurrentOccupationIndex != -1)
		{
			return false;
		}
		if (lotByGUID != null && ownedLotsOfCharacterHousehold.Contains(lotByGUID.GUID))
		{
			return true;
		}
		if (requirement.DistanceFromLot == 0f)
		{
			return false;
		}
		foreach (ulong item in ownedLotsOfCharacterHousehold)
		{
			if (LotManager.Instance.GetLotByGUID(item) == null)
			{
				LotManager.Instance.GetLotByGUID(LotManager.Instance.GetProxyLot(item));
			}
			LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(item);
			if (lotPerimeterZoneObjectByGUID == null)
			{
				continue;
			}
			foreach (ZoneSegment segment in lotPerimeterZoneObjectByGUID.Segments)
			{
				if (SegmentManager.Instance.GetDistanceToSegment(segment.Segment, character.Data.Position) < requirement.DistanceFromLot)
				{
					return true;
				}
			}
		}
		return false;
	}
}
