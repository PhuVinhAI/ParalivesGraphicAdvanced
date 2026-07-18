using System.Globalization;
using Unity.Mathematics;
using UnityEngine;

namespace Setting;

[TranslatedLabel("Settings_GeneralOptions_")]
[GenerateSettingAPI]
public class GeneralOptions : SettingBase
{
	[Header("Display")]
	[SettingItemReference(typeof(Translations), "Languages", false)]
	public ulong Language;

	public bool Hour24Mode;

	[SettingItemReference(typeof(Units), "MeasurementUnits", false)]
	public ulong MeasurementUnit;

	[Header("AutoSave")]
	public bool EnableAutoSave = true;

	[SettingItemReference(typeof(AutoSaves), "Intervals", false)]
	public ulong AutosaveFrequency = 2916773681345128037uL;

	[Header("Camera")]
	public bool EnableCameraEdgeScrolling;

	[Slider(20f, 300f)]
	[Round(0)]
	public float CameraMoveSensitivity = 100f;

	[Slider(20f, 300f)]
	[Round(0)]
	public float CameraZoomSensitivity = 100f;

	[Slider(20f, 300f)]
	[Round(0)]
	public float CameraRotateSensitivity = 100f;

	public bool InvertCameraRotateX;

	public bool InvertCameraRotateY;

	private static ulong _lastLanguage;

	public override void Start()
	{
		if (!PlayerPrefs.HasKey("GeneralOptionsFirstTime"))
		{
			Translations translations = Settings.Get<Translations>();
			string twoLetterISOLanguageName = CultureInfo.InstalledUICulture.TwoLetterISOLanguageName;
			Language[] languages = translations.Languages;
			foreach (Language language in languages)
			{
				if (language.Locale == twoLetterISOLanguageName)
				{
					GeneralOptionsSetter generalOptionsSetter = new GeneralOptionsSetter();
					generalOptionsSetter.InMod(ModManager.Instance.MyOptionsMod.GUID);
					generalOptionsSetter.SetLanguage(language.GUID);
					Language = language.GUID;
					break;
				}
			}
			if (Application.platform == RuntimePlatform.OSXPlayer)
			{
				VideoSetter videoSetter = new VideoSetter();
				videoSetter.InMod(ModManager.Instance.MyOptionsMod.GUID);
				videoSetter.SetScreenResolution(new int2(1920, 1080));
			}
			PlayerPrefs.SetString("GeneralOptionsFirstTime", "true");
			PlayerPrefs.Save();
		}
		if (_lastLanguage == 0L)
		{
			_lastLanguage = Language;
		}
	}

	public override void UpdateWhenDirty()
	{
		if (Language != _lastLanguage)
		{
			ModManager.Instance.LoadLanguageModBasedOnCurrentLanguage();
			_lastLanguage = Language;
		}
	}
}
