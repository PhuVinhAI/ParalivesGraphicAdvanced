using UnityEngine;

namespace Setting;

public class LotTypes : SettingBase
{
	public LotType[] AllLotTypes;

	[SettingItemReference(typeof(LotTypes), "AllLotTypes", true)]
	public ulong DefaultLotType;

	[Header("General Setting")]
	public Color OwnedLotColor;

	[SettingItemReference(typeof(CharacterRequirements), "AllCharacterRequirements", true)]
	public ulong CharacterRequirementForTeleportationToEnsurePresence;

	[Header("Debug")]
	[Dangerous(true, 0f)]
	public bool CanBuyAllLotTypes;

	public bool PrintTeleportationToEnsurePresence;

	public LotType GetLotTypeByGUID(ulong GUID)
	{
		LotType[] allLotTypes = AllLotTypes;
		foreach (LotType lotType in allLotTypes)
		{
			if (lotType.GUID == GUID)
			{
				return lotType;
			}
		}
		return null;
	}
}
