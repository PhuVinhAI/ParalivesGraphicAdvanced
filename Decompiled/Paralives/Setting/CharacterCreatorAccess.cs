namespace Setting;

public class CharacterCreatorAccess : SettingBase
{
	public LimitedCreatorAccess[] LimitedCharacterCreatorAccess;

	[SettingItemReference(typeof(CharacterCreatorAccess), "LimitedCharacterCreatorAccess", true)]
	public ulong LimitedAccessForOutfits;

	public LimitedCreatorAccess GetLimitedCreatorAccessByGUID(ulong GUID)
	{
		LimitedCreatorAccess[] limitedCharacterCreatorAccess = LimitedCharacterCreatorAccess;
		foreach (LimitedCreatorAccess limitedCreatorAccess in limitedCharacterCreatorAccess)
		{
			if (limitedCreatorAccess.GUID == GUID)
			{
				return limitedCreatorAccess;
			}
		}
		return null;
	}
}
