using UnityEngine;

public class MoveInteractionTargetTowardsLotFrontSegmentProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return _errorResult;
		}
		LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(CharacterManager.Instance.GetLotForCharacter(characterByGUID));
		Vector3 b = Vector3.zero;
		if (lotPerimeterZoneObjectByGUID.FrontSegmentIndex == -1)
		{
			lotPerimeterZoneObjectByGUID.FrontSegmentIndex = 0;
		}
		SegmentObject segment = lotPerimeterZoneObjectByGUID.Segments[lotPerimeterZoneObjectByGUID.FrontSegmentIndex].Segment;
		if (segment != null)
		{
			b = segment.GetCenter();
		}
		Vector3 vector = data.Interaction.ClickedWorldPosition;
		if (data.Interaction.TargetItem.IsSome(out var value))
		{
			ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(value.ItemInstanceID);
			if (itemByInstanceID != null)
			{
				vector = itemByInstanceID.transform.position;
			}
		}
		data.Interaction.SocialClusterOverrideLookAtPosition = Option<Vector3>.Some(vector);
		data.Interaction.Target.ItemInstanceID = -1;
		data.Interaction.TargetItem = ItemIDAndSlotOption.None;
		data.Interaction.Item = null;
		data.Interaction.ItemInstanceID = -1;
		data.Interaction.ClickedWorldPosition = Vector3.Lerp(vector, b, 0.2f);
		return _normalResult;
	}
}
