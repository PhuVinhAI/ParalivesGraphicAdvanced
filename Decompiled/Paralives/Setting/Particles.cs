namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Particles
{
	public ulong GUID;

	public string DisplayName;

	public ContextRequirement[] ContextRequirements;

	[SettingItemReference(typeof(StatusEffects), "AllStatusEffects", true)]
	public ParticleEffectTypes ParticleToSpawn;

	[SettingItemReference(typeof(CharacterBodyLocators), "BodyLocators", true)]
	public UlongAndGuid[] BodyLocatorsForParticlesToSpawn;

	public float MinimumParticleSizeOnCharacter;

	public float MaximumParticleSizeOnCharacter;
}
