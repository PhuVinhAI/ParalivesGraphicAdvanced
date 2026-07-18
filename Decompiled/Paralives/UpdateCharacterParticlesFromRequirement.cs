using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateCharacterParticlesFromRequirement : ParaSystemBase
{
	public override void Update()
	{
		if (ParaTime.IsPaused || ItemManager.Instance.ItemInEdition != null)
		{
			return;
		}
		CharacterParticles characterParticles = Settings.Get<CharacterParticles>();
		ParticleManager instance = ParticleManager.Instance;
		CharacterBodyLocators characterBodyLocators = Settings.Get<CharacterBodyLocators>();
		CharacterBodyLocatorManager instance2 = CharacterBodyLocatorManager.Instance;
		CharacterManager instance3 = CharacterManager.Instance;
		for (int i = 0; i < instance3.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = instance3.Characters[i];
			if (!assetCharacter.IsVisualLoaded)
			{
				continue;
			}
			CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(assetCharacter.GUID);
			if (loadedCharacterVisual == null)
			{
				continue;
			}
			Particles[] particles = characterParticles.Particles;
			foreach (Particles particles2 in particles)
			{
				bool flag = ContextEvaluationManager.Instance.Evaluate(particles2.ContextRequirements, new ContextData
				{
					CharacterGUID = assetCharacter.GUID
				});
				if (flag && !loadedCharacterVisual.ParticlesOnCharacter.ContainsKey(particles2.GUID))
				{
					List<ParticleEffectInstance> list = new List<ParticleEffectInstance>();
					UlongAndGuid[] bodyLocatorsForParticlesToSpawn = particles2.BodyLocatorsForParticlesToSpawn;
					foreach (UlongAndGuid ulongAndGuid in bodyLocatorsForParticlesToSpawn)
					{
						CharacterBodyLocator locatorByGUID = characterBodyLocators.GetLocatorByGUID(ulongAndGuid);
						Vector3 positionOffset = instance2.GetLocatorPositionAndRotation(loadedCharacterVisual, locatorByGUID).Item1 - loadedCharacterVisual.transform.position;
						float num = Random.Range(particles2.MinimumParticleSizeOnCharacter, particles2.MaximumParticleSizeOnCharacter);
						list.Add(instance.PlayParticleEffectWithInstance(scale: new Vector3(num, num, num), settings: ParticleManager.Instance.GetParticleEffectSetting(particles2.ParticleToSpawn), transform: loadedCharacterVisual.transform, characterGUID: assetCharacter.GUID, spawnerItemGUID: 0uL, parentItem: null, bodyLocatorGUID: ulongAndGuid, positionOffset: positionOffset));
					}
					loadedCharacterVisual.ParticlesOnCharacter.Add(particles2.GUID, list);
					loadedCharacterVisual.IsVisibilityDirty = true;
				}
				else
				{
					if (flag || !loadedCharacterVisual.ParticlesOnCharacter.ContainsKey(particles2.GUID))
					{
						continue;
					}
					foreach (ParticleEffectInstance item in loadedCharacterVisual.ParticlesOnCharacter[particles2.GUID])
					{
						ParticleManager.Instance.StopParticleEffect(item);
					}
					loadedCharacterVisual.ParticlesOnCharacter.Remove(particles2.GUID);
				}
			}
		}
	}
}
