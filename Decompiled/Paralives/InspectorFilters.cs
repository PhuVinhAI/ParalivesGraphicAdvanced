using Setting;
using Unity.Mathematics;
using UnityEngine;

public class InspectorFilters
{
	public InspectorFilterTypes AppliedFilters;

	[Header("Filters")]
	[VisibilityBasedOnEnumField("AppliedFilters", 1, true, false)]
	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public ulong[] CharacterModels;

	[VisibilityBasedOnEnumField("AppliedFilters", 2, true, false)]
	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public ulong[] CharacterCreatorTags;

	[VisibilityBasedOnEnumField("AppliedFilters", 2, true, false)]
	[SettingItemReference(typeof(Equipment), "CharacterYOffsets", true)]
	public ulong[] CharacterYOffsets;

	[VisibilityBasedOnEnumField("AppliedFilters", 8, true, false)]
	public float2 ItemPriceRange;
}
