using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Aura
{
	public ulong GUID;

	public string DisplayName;

	[Tooltip("Effect radius in m")]
	public float EffectRadius = 15f;

	[Tooltip("A layer being a house floor. Both the aura emitter and the aura receiver have to be in the same floor for the aura to transmit")]
	public bool NeedsToBeOnSameHouseLayer = true;

	[Tooltip("Both the aura emitter and the aura receiver have to be in the same room for the aura to transmit")]
	public bool NeedsToBeOnSameWallZone = true;

	[SettingItemReference(typeof(CharacterRequirements), "AllCharacterRequirements", true)]
	[Tooltip("If empty, affects everyone")]
	public ulong AffectsCharactersMeetingRequirements;

	public bool AuraAffectsEmittingCharacter;

	[VisibilityBasedOnBoolField("AuraAffectsEmittingCharacter", false)]
	public bool AuraAffectsEmittingCharacterIfRequirementsAreMet;

	[VisibilityBasedOnBoolField("AuraAffectsEmittingCharacterIfRequirementsAreMet", true)]
	public ContextRequirement[] AuraAffectsEmittingCharacterRequirements;

	[Header("Aura Items")]
	public bool AutomaticallyAddThisAuraToItems;

	[VisibilityBasedOnBoolField("AutomaticallyAddThisAuraToItems", true)]
	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public UlongAndGuid[] ItemTags;

	[VisibilityBasedOnBoolField("AutomaticallyAddThisAuraToItems", true)]
	[Tooltip("Item state required for the aura to be added automatically. All Requirements have to be true in order to be added.")]
	public ItemStateRequirement[] RequiredItemStates;

	public bool MeetsRequirement(ItemObjectRoot root)
	{
		bool flag = true;
		ItemStateRequirement[] requiredItemStates = RequiredItemStates;
		foreach (ItemStateRequirement itemStateRequirement in requiredItemStates)
		{
			if (!root.StateValues.ContainsKey(itemStateRequirement.State))
			{
				return false;
			}
			flag &= ComparaisonService.Compare(itemStateRequirement.ComparaisonThreshold, root.StateValues[itemStateRequirement.State], itemStateRequirement.Value);
		}
		return flag;
	}
}
