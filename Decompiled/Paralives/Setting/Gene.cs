namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Gene
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(Genetics), "AllAlleles", true)]
	public UlongAndGuid[] Alleles;

	[SettingItemReference(typeof(Species), "SpeciesItems", true)]
	public UlongAndGuid[] Species;

	public int CopyNumber = 1;
}
