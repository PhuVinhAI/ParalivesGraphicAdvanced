using UnityEngine;

public class ParticleEffectInstance
{
	public GameObject GameObject;

	public ParticleEffect ParticleEffect;

	public ParticleEffectTypes ParticleEffectType;

	public ItemObjectRoot ParentItem;

	public ulong SpawnerItemGUID;

	public ulong CharacterGUID;

	public ulong BodyLocatorGUID;

	public Vector3 PositionOffset;
}
