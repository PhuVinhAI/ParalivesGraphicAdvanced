namespace Setting;

public class Species : SettingBase
{
	public SpeciesItem[] SpeciesItems;

	[SettingItemReference(typeof(Species), "SpeciesItems", true)]
	public ulong HumanSpecies;

	public SpeciesItem GetItemByGUID(ulong GUID)
	{
		SpeciesItem[] speciesItems = SpeciesItems;
		foreach (SpeciesItem speciesItem in speciesItems)
		{
			if (speciesItem.GUID == GUID)
			{
				return speciesItem;
			}
		}
		return null;
	}
}
