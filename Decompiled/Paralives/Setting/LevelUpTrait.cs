namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class LevelUpTrait
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(Personalities), "PersonalityTraitCategory", true)]
	public ulong PersonalityCategory;

	public LevelUpTraitType LevelUpTraitType;

	[VisibilityBasedOnEnumField("LevelUpTraitType", 1, false, false)]
	public int TraitIndex;

	[VisibilityBasedOnEnumField("LevelUpTraitType", 1, false, false)]
	public int EvolutionIndex;
}
