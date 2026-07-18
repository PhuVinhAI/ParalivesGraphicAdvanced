using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SpawnParticlesStateSubRule : ItemStateSubRule
{
	public ParticleEffectTypes ParticleEffectToPlay;

	public override void Process(GameObject targetObject, bool meetsRule, ulong stateGUID = 0uL, bool fromLoad = false, bool dirtiesLot = true)
	{
		if (targetObject == null)
		{
			return;
		}
		SpawnParticlesBasedOnState spawnParticlesBasedOnState = targetObject.GetComponentInParent<SpawnParticlesBasedOnState>();
		if (spawnParticlesBasedOnState == null)
		{
			spawnParticlesBasedOnState = targetObject.GetComponentInChildren<SpawnParticlesBasedOnState>();
		}
		Dictionary<(ulong, ParticleEffectTypes), ParticleEffectInstance> particlesPlaying = spawnParticlesBasedOnState.ParticlesPlaying;
		if (particlesPlaying.ContainsKey((stateGUID, ParticleEffectToPlay)) && particlesPlaying[(stateGUID, ParticleEffectToPlay)] != null)
		{
			if (particlesPlaying[(stateGUID, ParticleEffectToPlay)].ParticleEffectType == ParticleEffectToPlay && particlesPlaying[(stateGUID, ParticleEffectToPlay)].ParticleEffect.IsPlaying && meetsRule)
			{
				return;
			}
			ParticleManager.Instance.StopParticleEffect(particlesPlaying[(stateGUID, ParticleEffectToPlay)]);
			particlesPlaying[(stateGUID, ParticleEffectToPlay)] = null;
		}
		if (!meetsRule)
		{
			return;
		}
		ParticleEffectSettings particleEffectSetting = ParticleManager.Instance.GetParticleEffectSetting(ParticleEffectToPlay);
		if (ParticleEffectToPlay == ParticleEffectTypes.None || particleEffectSetting == null)
		{
			return;
		}
		ParticleEffectInstance particleEffectInstance = ParticleManager.Instance.PlayParticleEffectWithInstance(particleEffectSetting, targetObject.transform, 0uL, targetObject.GetComponent<ItemObject>().GUID, spawnParticlesBasedOnState.Item.Root, 0uL, default(Vector3), targetObject.transform.localScale);
		if (particleEffectInstance != null && particleEffectInstance.ParticleEffect.IsNotNull && particleEffectInstance.ParticleEffect.Loops)
		{
			if (particlesPlaying.ContainsKey((stateGUID, ParticleEffectToPlay)))
			{
				particlesPlaying[(stateGUID, ParticleEffectToPlay)] = particleEffectInstance;
			}
			else
			{
				particlesPlaying.Add((stateGUID, ParticleEffectToPlay), particleEffectInstance);
			}
		}
	}
}
