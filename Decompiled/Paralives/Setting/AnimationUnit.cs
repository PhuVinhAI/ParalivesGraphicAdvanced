using System;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AnimationUnit
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public ulong CharacterModel;

	public AnimationUnitType Type;

	[Range(0f, 1000f)]
	public float DistanceFromTarget;

	[Header("The Animation File")]
	[AssetInspector(AssetType.Animation)]
	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	public ulong AnimationAsset;

	[VisibilityBasedOnEnumField("Type", new int[] { 3, 2, 1, 4 }, false, false)]
	public AnimationUnit[] Container;

	[VisibilityBasedOnEnumField("Type", 4, false, false)]
	public AnimationConditionTypes Condition;

	[Tooltip("[A list of values for containers, each value except the last one uses 'greater than or equal' to decide if the condition is met]\nThere should be as many ConditionValues as there are Containers because a value at position i will correspond to the container at position i.\nFor the last value in the array, the end value is the maximum. This way, you do not have to worry about inputting a very high value to make sure that the highest condition is met.")]
	[VisibilityBasedOnEnumField("Condition", new int[] { 104, 202, 201, 203 }, false, false)]
	public FloatAndGuid[] ConditionValues;

	[VisibilityBasedOnEnumField("Condition", new int[] { 104, 103 }, false, false)]
	public bool ConsiderEquipmentHeightOffset;

	[Tooltip("A list of context requirements\nThere should be one less list of requirement as there are containers. The last container will be the 'else' condition if no other condition is met")]
	[VisibilityBasedOnEnumField("Condition", 500, false, false)]
	public ContextRequirement[] ContextRequirements;

	[Tooltip("A list of skin tags\nThere should be one less tag as there are containers. The last container will be the 'else' condition if no other tag is found in the skin")]
	[VisibilityBasedOnEnumField("Condition", 600, false, false)]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong SkinTag;

	[VisibilityBasedOnUndefinedUlongField("SkinTag", false)]
	[SettingItemReference(typeof(Animations), "AnimationSkinTags", true)]
	public UlongAndGuid[] AnimationSkinTags;

	[Tooltip("A list of item tags\nThere should be one less tag as there are containers. The last container will be the 'else' condition if no other tag is found in the item")]
	[VisibilityBasedOnEnumField("Condition", 700, false, false)]
	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public UlongAndGuid[] Tags;

	public AnimationLoopType LoopType;

	[VisibilityBasedOnEnumField("LoopType", 2, false, false)]
	public int LoopCount = 2;

	[VisibilityBasedOnEnumField("LoopType", 3, false, false)]
	public int MinLoopCount = 2;

	[VisibilityBasedOnEnumField("LoopType", 3, false, false)]
	public int MaxLoopCount = 3;

	[Header("Multitasking")]
	[Tooltip("Select \"base\" for animations that are not multitaskable or that are tied to a full body pose like standing, walking, sitting, dancing, etc. Animations on the base layer will never have an animation mask applied but they can be partly overriden by animations on higher layers.\n\nSelect \"DynamicAndMasked\" for animations that can be overlayed and that can affect only some parts of the body.")]
	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	public AnimancerLayer Layer;

	[Tooltip("Define a priority for each body parts. When combining animations for multitasking, each animation will look at these priorities to see if they have priority over the other animations for specific body parts. This is how the correct animation mask to use will be deduced.")]
	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[SettingItemReference(typeof(Animations), "AnimationMaskingGroups", true)]
	public ulong AnimationMaskingGroup;

	[Header("Look At")]
	public LookAtTarget LookAtTarget;

	public bool UseDefaultItemLocatorForLookAt = true;

	[VisibilityBasedOnBoolField("UseDefaultItemLocatorForLookAt", false)]
	[SettingItemReference(typeof(ItemLocators), "Tags", true)]
	public ulong ItemLocator;

	public bool UseDefaultBodyLocatorForLookAt = true;

	[VisibilityBasedOnBoolField("UseDefaultBodyLocatorForLookAt", false)]
	[SettingItemReference(typeof(CharacterBodyLocators), "BodyLocators", true)]
	public ulong BodyLocator;

	public bool CanLookAtPasserBy;

	[Header("The Effects")]
	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	public AnimationEffects Effects;

	[VisibilityBasedOnEnumField("Effects", 1, false, false)]
	public AnimationRiggingConstraints[] RiggingConstraints;

	[SettingItemReference(typeof(AnimationProceduralConstraints), "AllConstraintGroupsWithWeights", true)]
	[VisibilityBasedOnEnumField("Effects", 1, false, false)]
	public UlongAndGuid[] RiggingConstraintsWithWeights;

	[Tooltip("Useful for when an animation is not part of an interaction so it doesn't know the associated item like getting up from a chair after cancelling the sit interaction.")]
	[VisibilityBasedOnEnumField("Effects", 1, false, false)]
	public bool UseLocatorOfPreviousInteraction;

	[VisibilityBasedOnEnumField("Effects", 4, false, false)]
	public AnimationEffectPlaySpeed PlaySpeed;

	[VisibilityBasedOnEnumField("Effects", 2, false, false)]
	public AnimationEffectAudioTrigger[] AudioTriggers;

	[VisibilityBasedOnEnumField("Effects", 32, false, false)]
	public float FadeInDuration;

	[VisibilityBasedOnEnumField("Effects", 8, false, false)]
	public float ReferenceHeight;

	[VisibilityBasedOnEnumField("Effects", 8, false, false)]
	public float ReferenceTranslationSpeed;

	[VisibilityBasedOnEnumField("Effects", 8, false, false)]
	public float TranslationSpeed;

	[SettingItemReference(typeof(Animations), "AnimationLocomotions", true)]
	[VisibilityBasedOnEnumField("Effects", 8, false, false)]
	public ulong AnimationLocomotion;

	[VisibilityBasedOnEnumField("Effects", 8, false, false)]
	public bool ConsiderEquipmentHeight;

	[VisibilityBasedOnEnumField("Effects", 64, false, false)]
	public CensoredEffectRectangle CensoredRectangleOverlay;

	[VisibilityBasedOnEnumField("Effects", 128, false, false)]
	public AnimationOutcome[] Outcomes;

	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	[Header("Items")]
	public AnimationItemRequired[] ItemsRequired;

	[Header("Test the animation")]
	[InspectorColor("#6CBDBD")]
	public Action ActionPlayOnSelectedCharacter;

	[InspectorColor("#6CBDBD")]
	public Action ActionPlayOnHouseholdCharacters;

	[Header("Duplication")]
	[InspectorColor("#6CBDBD")]
	public Action ActionDuplicate;
}
