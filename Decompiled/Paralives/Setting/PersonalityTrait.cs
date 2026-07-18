using Unity.Mathematics;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class PersonalityTrait
{
	public ulong GUID;

	public bool Enabled = true;

	[TranslatedText("Trait_", "")]
	public string DisplayName;

	[TranslatedText("TraitDescription_", "DisplayName")]
	public ulong Description;

	public float4 DescriptionParameters;

	[SettingItemReference(typeof(Personalities), "PersonalityTraitCategory", true)]
	public ulong PersonalityTraitCategory;

	public PersonalityTraitType Type;

	[SettingItemReference(typeof(Personalities), "PersonalityTraits", true)]
	[VisibilityBasedOnEnumField("Type", new int[] { 3 }, false, false)]
	public UlongAndGuid[] Choices;

	[AssetInspector(AssetType.Texture)]
	public ulong Icon;

	[AlwaysHidden]
	public PersonalityTrait[] ChildrenTraits;

	[VisibilityBasedOnUndefinedUlongField("PersonalityTraitCategory", false)]
	[VisibilityBasedOnEnumField("Type", 0, false, false)]
	public PersonalityTraitEvolutions[] Evolutions;

	[Tooltip("Requirement to set the default choice, if no requirement, it will be false by default")]
	public ContextRequirement DefaultValueRequirement;

	public bool ShowInAdvancedPersonalityPanel;

	[VisibilityBasedOnBoolField("ShowInAdvancedPersonalityPanel", true)]
	public ContextRequirement RequirementInAdvancedPersonality;

	public string TranslationKey => "Trait_" + DisplayName;

	public string DescriptionTranslationKey => "TraitDescription_" + DisplayName;
}
