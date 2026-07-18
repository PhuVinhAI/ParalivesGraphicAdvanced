using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateParticlesOnItemsAndCharacters : ParaSystemBase
{
	public override void LateUpdate()
	{
		if (ItemManager.Instance.ItemInEdition != null)
		{
			return;
		}
		ParticleManager instance = ParticleManager.Instance;
		CharacterManager instance2 = CharacterManager.Instance;
		_ = ItemManager.Instance;
		CharacterBodyLocatorManager instance3 = CharacterBodyLocatorManager.Instance;
		CharacterBodyLocators characterBodyLocators = Settings.Get<CharacterBodyLocators>();
		foreach (List<ParticleEffectInstance> value in instance.AllParticleEffects.Values)
		{
			foreach (ParticleEffectInstance item in value)
			{
				if (!item.GameObject.activeInHierarchy || !item.ParticleEffect.IsPlaying)
				{
					continue;
				}
				if (item.CharacterGUID == 0L && item.ParentItem == null)
				{
					instance.StopParticleEffect(item);
					continue;
				}
				Transform transform = null;
				Vector3 vector = Vector3.zero;
				if (item.ParentItem != null)
				{
					ItemObjectRoot parentItem = item.ParentItem;
					if (!parentItem.gameObject.activeInHierarchy)
					{
						if (parentItem != null && parentItem.TryGetComponent<SpawnParticlesBasedOnState>(out var component))
						{
							component.ParticlesPlaying.Clear();
						}
						instance.StopParticleEffect(item);
						continue;
					}
					GameObject spawnerItem = GetSpawnerItem(parentItem, item);
					transform = ((!(spawnerItem == null)) ? spawnerItem.transform : parentItem.transform);
					vector = transform.rotation * item.PositionOffset;
				}
				else if (item.CharacterGUID != 0L)
				{
					CharacterVisual loadedCharacterVisual = instance2.GetLoadedCharacterVisual(item.CharacterGUID);
					CharacterBodyLocator locatorByGUID = characterBodyLocators.GetLocatorByGUID(item.BodyLocatorGUID);
					if (loadedCharacterVisual == null || !loadedCharacterVisual.isActiveAndEnabled)
					{
						instance.StopParticleEffect(item);
						continue;
					}
					(Vector3, Quaternion) locatorPositionAndRotation = instance3.GetLocatorPositionAndRotation(loadedCharacterVisual, locatorByGUID);
					transform = loadedCharacterVisual.transform;
					if (locatorByGUID != null)
					{
						vector = locatorPositionAndRotation.Item1 - loadedCharacterVisual.transform.position;
					}
				}
				if (!(transform == null) && (item.GameObject.transform.position != transform.position + vector || item.GameObject.transform.rotation != transform.transform.rotation))
				{
					item.GameObject.transform.position = transform.transform.position + vector;
					item.GameObject.transform.rotation = transform.transform.rotation;
				}
			}
		}
	}

	private GameObject GetSpawnerItem(ItemObjectRoot parentObject, ParticleEffectInstance instance)
	{
		foreach (ItemObject child in parentObject.GetChildren<ItemObject>())
		{
			if (child.GUID == instance.SpawnerItemGUID)
			{
				return child.gameObject;
			}
		}
		return null;
	}
}
