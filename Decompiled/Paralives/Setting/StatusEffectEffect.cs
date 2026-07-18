namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
[ArrayItemNameBasedOnFieldNameValue("EffectType", false)]
public class StatusEffectEffect
{
	public ulong GUID;

	public StatusEffectEffectTypes EffectType;

	[VisibilityBasedOnEnumField("EffectType", new int[] { 0, 1, 2, 3, 4, 5, 6, 7 }, false, false)]
	[SettingItemReference(typeof(Skills), "AllSkills", true)]
	public ulong SkillGUID;

	[VisibilityBasedOnEnumField("EffectType", new int[] { 100, 103, 102, 401, 104, 105 }, false, false)]
	[SettingItemReference(typeof(Needs), "AllNeeds", true)]
	public ulong NeedGUID;

	[VisibilityBasedOnEnumField("EffectType", new int[] { 200, 402, 201 }, false, false)]
	[SettingItemReference(typeof(Emotions), "AllEmotions", true)]
	public ulong EmotionGUID;

	[VisibilityBasedOnEnumField("EffectType", new int[] { 300, 301, 302 }, false, false)]
	[SettingItemReference(typeof(Personalities), "PersonalityTraits", true)]
	public ulong PersonalityTraitGUID;

	[VisibilityBasedOnEnumField("EffectType", new int[] { 400 }, false, false)]
	[SettingItemReference(typeof(StatusEffects), "AllStatusEffects", true)]
	public ulong StatusEffectGUID;

	[VisibilityBasedOnEnumField("EffectType", 700, false, false)]
	[SettingItemReference(typeof(Auras), "AllAuras", true)]
	public ulong Aura;

	[VisibilityBasedOnEnumField("EffectType", new int[] { 402, 401, 400 }, false, false)]
	public StatusEffectMaskingTypes MaskingType;

	[VisibilityBasedOnEnumField("EffectType", new int[] { 1, 4, 1002 }, false, false)]
	public bool BasedOnVariable;

	[VisibilityBasedOnBoolField("BasedOnVariable", true)]
	public ContextRequirement ContextVariable;

	[VisibilityBasedOnBoolField("BasedOnVariable", true)]
	public float Multiplier;

	[VisibilityBasedOnBoolField("BasedOnVariable", false)]
	[VisibilityBasedOnEnumField("EffectType", new int[]
	{
		402, 401, 400, 1100, 104, 0, 6, 700, 1400, 1600,
		1610
	}, false, true)]
	public float Value;

	[VisibilityBasedOnEnumField("EffectType", 1100, false, false)]
	[SettingItemReference(typeof(DeformationSliders), "Sliders", true)]
	public ulong BodySliderToChange;

	[VisibilityBasedOnEnumField("EffectType", 1100, false, false)]
	public float SliderRatioIncrementPerHour;

	[VisibilityBasedOnEnumField("EffectType", 1400, false, false)]
	[SettingItemReference(typeof(ItemStates), "States", true)]
	public ulong StateToAdd;

	[Tooltip("Leave empty to affect all items")]
	[VisibilityBasedOnEnumField("EffectType", 1400, false, false)]
	[SettingItemReference(typeof(Items), "AllItems", true)]
	public UlongAndGuid[] AffectedItems;

	[VisibilityBasedOnEnumField("EffectType", 1600, false, false)]
	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public UlongAndGuid[] TagsToHide;

	[VisibilityBasedOnEnumField("EffectType", 1610, false, false)]
	public CensoredEffectRectangle CensoredRectangleOverlay;
}
