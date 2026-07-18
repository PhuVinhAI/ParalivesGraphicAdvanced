using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class ParticleManager : MonoBehaviour
{
	public ParticleEffectSettings[] ParticleEffectSettings;

	public Dictionary<ParticleEffectTypes, List<ParticleEffectInstance>> AllParticleEffects = new Dictionary<ParticleEffectTypes, List<ParticleEffectInstance>>();

	private Dictionary<ParticleEffectTypes, List<ParticleEffectInstance>> _activeParticleInstances = new Dictionary<ParticleEffectTypes, List<ParticleEffectInstance>>();

	public static ParticleManager Instance { get; set; }

	private void Awake()
	{
		Instance = this;
		ParticleEffectSettings[] particleEffectSettings = ParticleEffectSettings;
		foreach (ParticleEffectSettings particleEffectSettings2 in particleEffectSettings)
		{
			AllParticleEffects.Add(particleEffectSettings2.ParticleEffectType, new List<ParticleEffectInstance>());
		}
		particleEffectSettings = ParticleEffectSettings;
		foreach (ParticleEffectSettings particleEffectSettings3 in particleEffectSettings)
		{
			_activeParticleInstances.Add(particleEffectSettings3.ParticleEffectType, new List<ParticleEffectInstance>());
		}
	}

	public void DestroyAllParticleEffects()
	{
		foreach (List<ParticleEffectInstance> value in AllParticleEffects.Values)
		{
			foreach (ParticleEffectInstance item in value)
			{
				Object.Destroy(item.GameObject);
			}
			value.Clear();
		}
		foreach (List<ParticleEffectInstance> value2 in _activeParticleInstances.Values)
		{
			value2.Clear();
		}
	}

	public ParticleEffectSettings GetParticleEffectSetting(ParticleEffectTypes type)
	{
		ParticleEffectSettings[] particleEffectSettings = ParticleEffectSettings;
		foreach (ParticleEffectSettings particleEffectSettings2 in particleEffectSettings)
		{
			if (particleEffectSettings2.ParticleEffectType == type)
			{
				return particleEffectSettings2;
			}
		}
		return null;
	}

	public void PlayParticleEffect(ParticleEffectSettings settings, Vector3 position, Quaternion rotation, Vector3 scale = default(Vector3), int burstCount = 0)
	{
		ParticleEffectInstance particleEffectInstance = GetParticleEffectInstance(settings);
		particleEffectInstance.GameObject.transform.position = position;
		particleEffectInstance.GameObject.transform.rotation = rotation;
		if (scale == default(Vector3))
		{
			scale = Vector3.one;
		}
		ParticleEffect particleEffect = particleEffectInstance.ParticleEffect;
		if (particleEffect.ParticleEffectMode == ParticleEffectMode.ParticleSystem)
		{
			ParticleSystem particleSystem = particleEffect.ParticleSystem;
			if (scale != default(Vector3))
			{
				ParticleSystem.ShapeModule shape = particleSystem.shape;
				shape.scale = scale;
			}
			if (burstCount != 0)
			{
				ParticleSystem.Burst burst = particleSystem.emission.GetBurst(0);
				burst.count = burstCount;
				particleSystem.emission.SetBurst(0, burst);
			}
		}
		particleEffect.Play();
	}

	public ParticleEffectInstance PlayParticleEffectWithInstance(ParticleEffectSettings settings, Transform transform, ulong characterGUID = 0uL, ulong spawnerItemGUID = 0uL, ItemObjectRoot parentItem = null, ulong bodyLocatorGUID = 0uL, Vector3 positionOffset = default(Vector3), Vector3 scale = default(Vector3), int burstCount = 0)
	{
		ParticleEffectInstance particleEffectInstance = GetParticleEffectInstance(settings);
		Vector3 vector = transform.rotation * positionOffset;
		particleEffectInstance.GameObject.transform.position = transform.position + vector;
		particleEffectInstance.GameObject.transform.rotation = transform.rotation;
		particleEffectInstance.GameObject.transform.localScale = transform.localScale;
		if (scale == default(Vector3))
		{
			scale = Vector3.one;
		}
		particleEffectInstance.CharacterGUID = characterGUID;
		particleEffectInstance.SpawnerItemGUID = spawnerItemGUID;
		particleEffectInstance.ParentItem = parentItem;
		particleEffectInstance.BodyLocatorGUID = bodyLocatorGUID;
		particleEffectInstance.PositionOffset = positionOffset;
		ParticleEffect particleEffect = particleEffectInstance.ParticleEffect;
		if (particleEffect.ParticleEffectMode == ParticleEffectMode.ParticleSystem)
		{
			ParticleSystem particleSystem = particleEffect.ParticleSystem;
			if (transform.localScale != default(Vector3) && burstCount != 0)
			{
				ParticleSystem.Burst burst = particleSystem.emission.GetBurst(0);
				burst.count = burstCount;
				particleSystem.emission.SetBurst(0, burst);
			}
		}
		else
		{
			particleEffectInstance.GameObject.transform.localScale = scale;
			if (particleEffectInstance.ParticleEffect.VisualEffect.HasFloat("Scale"))
			{
				particleEffectInstance.ParticleEffect.VisualEffect.SetFloat("Scale", scale.x);
			}
		}
		_activeParticleInstances[settings.ParticleEffectType].Add(particleEffectInstance);
		particleEffect.Play();
		return particleEffectInstance;
	}

	public void StopParticleEffect(ParticleEffectInstance instance)
	{
		foreach (ParticleEffectInstance item in AllParticleEffects[instance.ParticleEffectType])
		{
			if (instance.GameObject == item.GameObject)
			{
				StopParticleEffectInstance(item);
			}
		}
	}

	public void StopParticleEffect(ItemObjectRoot item)
	{
		foreach (List<ParticleEffectInstance> value in AllParticleEffects.Values)
		{
			foreach (ParticleEffectInstance item2 in value)
			{
				if (!(item2.ParentItem == null) && item2.ParentItem == item)
				{
					StopParticleEffectInstance(item2);
					return;
				}
			}
		}
	}

	private void StopParticleEffectInstance(ParticleEffectInstance instance)
	{
		instance.ParticleEffect.Stop();
		instance.CharacterGUID = 0uL;
		instance.SpawnerItemGUID = 0uL;
		instance.ParentItem = null;
		_activeParticleInstances[instance.ParticleEffectType].Remove(instance);
	}

	private ParticleEffectInstance GetParticleEffectInstance(ParticleEffectSettings settings)
	{
		foreach (ParticleEffectInstance item in AllParticleEffects[settings.ParticleEffectType])
		{
			if (item.ParticleEffect.ParticleSystem != null && !item.ParticleEffect.IsPlaying && !_activeParticleInstances[settings.ParticleEffectType].Contains(item))
			{
				return item;
			}
		}
		GameObject gameObject = Object.Instantiate(settings.Prefab);
		gameObject.transform.SetParent(base.transform);
		ParticleEffectInstance particleEffectInstance = new ParticleEffectInstance
		{
			GameObject = gameObject,
			ParticleEffectType = settings.ParticleEffectType
		};
		particleEffectInstance.ParticleEffect = new ParticleEffect();
		particleEffectInstance.ParticleEffect.ForceHideOnStop = settings.ForceHideOnStop;
		ParticleSystem component2;
		if (gameObject.TryGetComponent<VisualEffect>(out var component))
		{
			particleEffectInstance.ParticleEffect.ParticleEffectMode = ParticleEffectMode.VisualEffect;
			particleEffectInstance.ParticleEffect.VisualEffect = component;
		}
		else if (gameObject.TryGetComponent<ParticleSystem>(out component2))
		{
			particleEffectInstance.ParticleEffect.ParticleEffectMode = ParticleEffectMode.ParticleSystem;
			particleEffectInstance.ParticleEffect.ParticleSystem = component2;
		}
		AllParticleEffects[settings.ParticleEffectType].Add(particleEffectInstance);
		return particleEffectInstance;
	}
}
