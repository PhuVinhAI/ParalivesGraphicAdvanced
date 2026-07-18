using Unity.Mathematics;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class LotType
{
	public ulong GUID;

	[TranslatedText("LotType_", "")]
	public string DisplayName;

	public float LotPriceMultiplier = 1f;

	[Header("Data")]
	public int MaxAmountOfNPCs;

	[Minutes(false)]
	public float OpeningHoursStart;

	[Minutes(false)]
	public float OpeningHoursEnd = 1440f;

	public bool CanPurchase;

	public bool GenerateImpostor = true;

	public bool MakesCollectibleInvisible;

	public bool IntroDestination;

	public bool CanBeVisitedByPlayer;

	[Header("Town Map Icon")]
	[AssetInspector(AssetType.Texture)]
	public ulong IconAsset;

	public Color IconColor;

	public Color IconColorWhenSold;

	public float IconScale = 1f;

	[Header("Teleporting NPCs")]
	public bool TeleportNPCsToEnsureWorkerPresence;

	[VisibilityBasedOnBoolField("TeleportNPCsToEnsureWorkerPresence", true)]
	public int2 MinWorkerAmountRandomRange = new int2(1, 2);

	[VisibilityBasedOnBoolField("TeleportNPCsToEnsureWorkerPresence", true)]
	[SettingItemReference(typeof(Autonomy), "TownAutonomyRules", true)]
	public ulong WorkTownAutonomyRuleToInject;

	public bool TeleportNPCsToEnsureVisitorPresence;

	[VisibilityBasedOnBoolField("TeleportNPCsToEnsureVisitorPresence", true)]
	public int2 MinVisitorAmountRandomRange = new int2(1, 2);

	[VisibilityBasedOnBoolField("TeleportNPCsToEnsureVisitorPresence", true)]
	[SettingItemReference(typeof(Autonomy), "TownAutonomyRules", true)]
	public ulong VisitorTownAutonomyRuleToInject;

	public string TranslationKey => "LotType_" + DisplayName;

	public bool IsOpen()
	{
		int num = Mathf.FloorToInt(ParaTime.MinutesOfDay);
		if (OpeningHoursStart > OpeningHoursEnd)
		{
			if (!((float)num >= OpeningHoursStart))
			{
				return (float)num < OpeningHoursEnd;
			}
			return true;
		}
		if ((float)num >= OpeningHoursStart)
		{
			return (float)num < OpeningHoursEnd;
		}
		return false;
	}
}
