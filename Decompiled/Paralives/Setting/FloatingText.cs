using UnityEngine;

namespace Setting;

public class FloatingText : SettingBase
{
	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfileGameSaved;

	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfileGainMoney;

	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfileLoseMoney;

	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfileCharacterHeight;

	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfileDebugEntityPosition;

	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfileLotPerimeterSurface;

	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfileError;

	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfileReimportingAssets;

	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfileMoneyLabelGreen;

	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfileMoneyLabelRed;

	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfileAngleWidgetText;

	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfilePerfectCurveText;

	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfileMeasuringLine;

	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfileLoadingFullScreen;

	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfileScreenshotTaken;

	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfileWhiteTextFloatingUp;

	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfileCollectStamp;

	[Header("Translations")]
	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfileTranslationOK;

	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfileTranslationMissing;

	[SettingItemReference(typeof(FloatingText), "Profiles", true)]
	public ulong ProfileTranslationNoComponent;

	[Header("All profiles")]
	public FloatingTextProfile[] Profiles;

	[Header("Backplate")]
	public FloatingTextBackplates[] Backplates;

	[SettingItemReference(typeof(FloatingText), "Backplates", true)]
	public ulong BackplateRightAngle;

	[SettingItemReference(typeof(FloatingText), "Backplates", true)]
	public ulong BackplateOtherAngle;

	[Header("Enabling specific profiles")]
	public bool ShowMoneyChangeText;

	public FloatingTextProfile GetProfile(ulong profileGUID)
	{
		FloatingTextProfile[] profiles = Profiles;
		foreach (FloatingTextProfile floatingTextProfile in profiles)
		{
			if (floatingTextProfile.GUID == profileGUID)
			{
				return floatingTextProfile;
			}
		}
		return null;
	}

	public FloatingTextBackplates GetBackplate(ulong backplateGUID)
	{
		return null;
	}
}
