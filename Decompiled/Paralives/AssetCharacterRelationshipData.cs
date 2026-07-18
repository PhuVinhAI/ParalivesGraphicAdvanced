using System;
using System.Collections.Generic;

[Serializable]
public class AssetCharacterRelationshipData
{
	public ulong With;

	public List<AssetCharacterRelationshipLabelData> RelationshipLabelData = new List<AssetCharacterRelationshipLabelData>();

	public float TimestampOfLastInteracted;
}
