using System;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Trait
{
	public ulong GUID;

	public string DisplayName;

	public PhenotypeBehaviorType PhenotypeBehaviorType;

	[SettingItemReference(typeof(Genetics), "AllPhenotypes", true)]
	public UlongAndGuid[] PhenotypesReferences;

	public int PreciseParentChance;

	[SettingItemReference(typeof(Genetics), "AllTags", true)]
	public ulong AffectedEquipmentTag;

	[VisibilityBasedOnEnumField("PhenotypeBehaviorType", 1, false, false)]
	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public ulong GlobalColorTag;

	[VisibilityBasedOnEnumField("PhenotypeBehaviorType", 1, false, false)]
	[SettingItemReference(typeof(Swatches), "SwatchGroups", true)]
	public ulong SwatchGroup;

	public bool IsAsymmetric;

	[InspectorColor("#6CBDBD")]
	public Action ActionShowPunnetSquare;
}
