namespace Setting;

public class ItemStateContextRequirementReferences : SettingBase
{
	public ItemStateContextRequirementReference[] RequirementReferences;

	public ItemStateContextRequirementReference GetRequirementReferenceByGUID(ulong GUID)
	{
		ItemStateContextRequirementReference[] requirementReferences = RequirementReferences;
		foreach (ItemStateContextRequirementReference itemStateContextRequirementReference in requirementReferences)
		{
			if (itemStateContextRequirementReference.GUID == GUID)
			{
				return itemStateContextRequirementReference;
			}
		}
		return null;
	}
}
