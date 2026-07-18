namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Phenotype
{
	public ulong GUID;

	public string DisplayName;

	public ColorAndGuid[] ExtraColorsForAlgorithm;

	[SettingItemReference(typeof(Genetics), "AllTags", true)]
	public ulong EquipmentTag;

	public bool IsPresent;

	public bool IsGenetic;

	[VisibilityBasedOnBoolField("IsGenetic", true)]
	public UsedAllele[] UsedAlleles;
}
