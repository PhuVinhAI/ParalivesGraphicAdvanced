using System.Collections.Generic;
using Setting;

public class HasCommonRelationshipLabelEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(data.OtherCharacterGUID);
		if (characterByGUID == null || characterByGUID2 == null)
		{
			return false;
		}
		List<ulong> list = new List<ulong>();
		foreach (AssetCharacterRelationshipData relationship in characterByGUID.Data.Relationships)
		{
			foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationship.RelationshipLabelData)
			{
				if (relationshipLabelDatum.LabelGUID == requirement.RelationshipLabel)
				{
					list.Add(relationship.With);
				}
			}
		}
		foreach (AssetCharacterRelationshipData relationship2 in characterByGUID2.Data.Relationships)
		{
			foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum2 in relationship2.RelationshipLabelData)
			{
				if (relationshipLabelDatum2.LabelGUID == requirement.RelationshipLabel && list.Contains(relationship2.With))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "not set";
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(requirement.RelationshipLabel);
		text = ((labelByGUID != null) ? labelByGUID.DisplayName : "null");
		return "Both characters share a [" + text + "] relationship together";
	}
}
