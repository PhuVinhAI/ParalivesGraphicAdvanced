namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class PersonalityTraitCategory
{
	public ulong GUID;

	[TranslatedText("TraitCategory_", "")]
	public string DisplayName;

	public bool Required;

	public PersonalityTraitType DisplayType;

	[VisibilityBasedOnEnumField("DisplayType", new int[] { 1 }, false, false)]
	public int MaxPointsPerStat = 1;

	[VisibilityBasedOnEnumField("DisplayType", new int[] { 1 }, false, false)]
	public int MaxPointsPerStatExtended = 1;

	[SettingItemReference(typeof(LifeStages), "AllLifeStages", true)]
	public ulong DisabledBeforeLifestage;

	public bool ShowInAdvancedPersonalityPanel;
}
