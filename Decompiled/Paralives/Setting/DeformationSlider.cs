using System;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class DeformationSlider
{
	[Header("Deformation info")]
	public ulong GUID;

	[TranslatedText("CustomizationSlider_", "")]
	public string DisplayName;

	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public ulong CharacterModelGUID;

	public bool IsSexTraitGenetics;

	[VisibilityBasedOnBoolField("IsSexTraitGenetics", true)]
	[SettingItemReference(typeof(Genetics), "AllFloatTraitRanges", true)]
	public ulong GeneticsSexRanges;

	[VisibilityBasedOnBoolField("IsSexTraitGenetics", false)]
	[SettingItemReference(typeof(Genetics), "FloatTraitTypes", true)]
	public ulong GeneticsFloatTraitType;

	[Tooltip("Use genetics tag to group several deformations")]
	[SettingItemReference(typeof(Genetics), "AllTags", true)]
	public ulong GeneticsGroup;

	[Header("Deformation parameters")]
	[Slider(0f, 1f)]
	[Round(2)]
	public float DefaultValue = 0.5f;

	public MeshDeformationSliderItem[] MeshDeformationSliderItems;

	public BoneDeformationSliderItem[] BoneDeformationSliderItems;

	[SettingItemReference(typeof(DeformationSliders), "Sliders", true)]
	[Tooltip("If set, this deformation will only be applied if the target deformation slider has a value of 1 on the character.")]
	public ulong OnlyApplyIfDeformationIsActive;

	public RangeLimitersToApply[] RangeLimiters;

	[Header("Test on selected character")]
	[Slider(0f, 1f)]
	[Round(2)]
	[SettingNoSerialize]
	[InspectorColor("#6CBDBD")]
	public float TestValue = 0.5f;

	[InspectorColor("#6CBDBD")]
	[Tooltip("Clicking here will disable the deformation entirely, be careful not to commit these changes on github")]
	public Action ActionDisable;

	public string TranslationKey => "CustomizationSlider_" + DisplayName;
}
