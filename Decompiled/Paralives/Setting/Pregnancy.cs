using UnityEngine;

namespace Setting;

public class Pregnancy : SettingBase
{
	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong GaveBirthNotification;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong AdoptNotification;

	[Header("Chance of identical/fraternal twins")]
	[Tooltip("If babies are twins, this is the chance to get identical twins (instead of fraternal twins). identical twins have exact same genetics + same gender")]
	[Slider(0f, 1f)]
	[Round(1)]
	public float ChancesToHaveIdenticalTwins = 0.3f;

	[Tooltip("If babies are triplets, this is the chance to get 3 identical triplets (instead of fraternal twins). identical twins have exact same genetics + same gender")]
	[Slider(0f, 1f)]
	[Round(1)]
	public float ChancesToHaveThreeIdenticalTriplets = 0.1f;

	[Tooltip("If babies are triplets, this is the chance to get 3 fraternal triplets (instead of identical twins). identical twins have exact same genetics + same gender")]
	[Slider(0f, 1f)]
	[Round(1)]
	public float ChancesToHaveThreeFraternalTriplets = 0.2f;

	[Header("Status Effects")]
	[SettingItemReference(typeof(StatusEffects), "AllStatusEffects", true)]
	public ulong PregnancyStatusEffect;

	[SettingItemReference(typeof(StatusEffects), "AllStatusEffects", true)]
	public UlongAndGuid[] StatusEffectsToRemoveWhenGivingBirth;

	[Header("Personality")]
	[SettingItemReference(typeof(Personalities), "PersonalityTraits", true)]
	public ulong CanGetPregnant;

	[SettingItemReference(typeof(Personalities), "PersonalityTraits", true)]
	public ulong CanGetOthersPregnant;

	[Header("Character visual")]
	[SettingItemReference(typeof(DeformationSliders), "Sliders", true)]
	public UlongAndGuid[] PregnancyDeformationSliders;

	public int UpdateCharacterVisualStepsCount = 5;

	[Header("Age")]
	[SettingItemReference(typeof(DeformationSliders), "Sliders", true)]
	public ulong AgeSlider;
}
