using System.Collections.Generic;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class RelationshipLabels : SettingBase
{
	public RelationshipLabel[] AllLabels;

	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public DefaultRelationshipLabel[] DefaultRelationshipLabels;

	public int DefaultLabelMaxLevel = 5;

	[Header("Relationship labels for information panel")]
	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public UlongAndGuid[] RomanticSituationLabels;

	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public UlongAndGuid[] FamilySituationLabels;

	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public ulong FamilyMemberLabel;

	[Header("Family relationship labels for family tree creation")]
	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public UlongAndGuid[] LabelsParent;

	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public UlongAndGuid[] LabelsChild;

	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public UlongAndGuid[] LabelsSibling;

	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public ulong HouseholdMemberLabel;

	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public ulong StrangerLabel;

	[Header("Developer")]
	[Dangerous(true, 0f)]
	public bool AllowCompleteLabelEdition;

	private Dictionary<ulong, RelationshipLabel> _relationshipLabelsDictionnary = new Dictionary<ulong, RelationshipLabel>();

	public override void Start()
	{
		RefreshDictionary();
	}

	public override void UpdateWhenDirty()
	{
		RefreshDictionary();
	}

	private void RefreshDictionary()
	{
		if (AllLabels == null)
		{
			return;
		}
		_relationshipLabelsDictionnary.Clear();
		RelationshipLabel[] allLabels = AllLabels;
		foreach (RelationshipLabel relationshipLabel in allLabels)
		{
			if (!_relationshipLabelsDictionnary.ContainsKey(relationshipLabel.GUID))
			{
				_relationshipLabelsDictionnary.Add(relationshipLabel.GUID, relationshipLabel);
			}
		}
	}

	public RelationshipLabel GetLabelByGUID(ulong guid)
	{
		if (_relationshipLabelsDictionnary.ContainsKey(guid))
		{
			return _relationshipLabelsDictionnary[guid];
		}
		return null;
	}
}
