using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Gender
{
	public ulong GUID;

	[TranslatedText("Gender_", "")]
	public string DisplayName;

	[SettingItemReference(typeof(VoiceOvers), "Actors", true)]
	public ulong DefaultVoiceActor;

	public Color NewBabyColor;
}
