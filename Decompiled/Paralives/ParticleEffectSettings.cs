using System;
using UnityEngine;

[Serializable]
public class ParticleEffectSettings
{
	public ParticleEffectTypes ParticleEffectType;

	public GameObject Prefab;

	public bool ForceHideOnStop;
}
