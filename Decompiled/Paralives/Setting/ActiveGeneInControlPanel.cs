namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class ActiveGeneInControlPanel
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(Genetics), "Genes", true)]
	public ulong GeneGUID;

	[SettingItemReference(typeof(Genetics), "AllAlleles", true)]
	public ulong Allele0;

	[SettingItemReference(typeof(Genetics), "AllAlleles", true)]
	public ulong Allele1;
}
