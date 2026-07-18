using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public sealed class CharacterBodyLocatorManager
{
	private static readonly Lazy<CharacterBodyLocatorManager> lazy = new Lazy<CharacterBodyLocatorManager>(() => new CharacterBodyLocatorManager());

	public static CharacterBodyLocatorManager Instance => lazy.Value;

	private CharacterBodyLocatorManager()
	{
	}

	public List<LocatorData> GetCharacterLocators(ulong characterGUID, bool shouldBeSelfLocators = false)
	{
		return GetCharacterLocators(AssetManager.Instance.GetCharacter(characterGUID), shouldBeSelfLocators);
	}

	public List<LocatorData> GetCharacterLocatorsByGUID(ulong characterGUID, ulong locatorGUID, bool shouldBeSelfLocators = false)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(character.GUID);
		List<LocatorData> list = new List<LocatorData>();
		CharacterBodyLocator[] bodyLocators = Settings.Get<CharacterBodyLocators>().BodyLocators;
		foreach (CharacterBodyLocator characterBodyLocator in bodyLocators)
		{
			if (characterBodyLocator.GUID == locatorGUID && characterBodyLocator.BoneName != "" && characterBodyLocator.CharacterModel == character.Data.CurrentCharacterModelGUID && loadedCharacterVisual.BoneTransformByName != null && loadedCharacterVisual.BoneTransformByName.ContainsKey(characterBodyLocator.BoneName) && shouldBeSelfLocators == characterBodyLocator.IsSelfLocator)
			{
				LocatorData locatorData = new LocatorData();
				locatorData.TagGUID = characterBodyLocator.GUID;
				(Vector3, Quaternion) locatorPositionAndRotation = GetLocatorPositionAndRotation(loadedCharacterVisual, characterBodyLocator);
				Vector3 item = locatorPositionAndRotation.Item1;
				Quaternion item2 = locatorPositionAndRotation.Item2;
				locatorData.Position = item;
				locatorData.Rotation = item2;
				list.Add(locatorData);
			}
		}
		return list;
	}

	public List<LocatorData> GetCharacterLocators(AssetCharacter character, bool shouldBeSelfLocators = false)
	{
		CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(character.GUID);
		List<LocatorData> list = new List<LocatorData>();
		CharacterBodyLocator[] bodyLocators = Settings.Get<CharacterBodyLocators>().BodyLocators;
		foreach (CharacterBodyLocator characterBodyLocator in bodyLocators)
		{
			if (characterBodyLocator.BoneName != "" && characterBodyLocator.CharacterModel == character.Data.CurrentCharacterModelGUID && loadedCharacterVisual.BoneTransformByName != null && loadedCharacterVisual.BoneTransformByName.ContainsKey(characterBodyLocator.BoneName) && shouldBeSelfLocators == characterBodyLocator.IsSelfLocator)
			{
				LocatorData locatorData = new LocatorData();
				locatorData.TagGUID = characterBodyLocator.GUID;
				(Vector3, Quaternion) locatorPositionAndRotation = GetLocatorPositionAndRotation(loadedCharacterVisual, characterBodyLocator);
				Vector3 item = locatorPositionAndRotation.Item1;
				Quaternion item2 = locatorPositionAndRotation.Item2;
				locatorData.Position = item;
				locatorData.Rotation = item2;
				list.Add(locatorData);
			}
		}
		return list;
	}

	public List<Vector3> GetCharacterLocatorsPositionsForBedDeformation(ulong characterGUID)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(characterGUID);
		List<Vector3> list = new List<Vector3>();
		if (character == null || loadedCharacterVisual == null)
		{
			return list;
		}
		CharacterBodyLocator[] bodyLocators = Settings.Get<CharacterBodyLocators>().BodyLocators;
		foreach (CharacterBodyLocator characterBodyLocator in bodyLocators)
		{
			if (characterBodyLocator.BoneName != "" && characterBodyLocator.CharacterModel == character.Data.CurrentCharacterModelGUID && loadedCharacterVisual.BoneTransformByName != null && loadedCharacterVisual.BoneTransformByName.ContainsKey(characterBodyLocator.BoneName) && characterBodyLocator.AppliesDeformation)
			{
				Vector3 item = GetLocatorPositionAndRotation(loadedCharacterVisual, characterBodyLocator).Item1;
				list.Add(item);
			}
		}
		return list;
	}

	public (Vector3, Quaternion) GetLocatorPositionAndRotation(CharacterVisual visual, CharacterBodyLocator locator)
	{
		if (visual.BoneTransformByName == null || locator == null)
		{
			return (Vector3.zero, Quaternion.identity);
		}
		if (!visual.BoneTransformByName.ContainsKey(locator.BoneName))
		{
			Debug.LogError("Locator " + locator.BoneName + " not found in visual " + visual.name);
			return (Vector3.zero, Quaternion.identity);
		}
		BoneTransform boneTransform = visual.BoneTransformByName[locator.BoneName];
		if (boneTransform.Transform == null)
		{
			return (Vector3.zero, Quaternion.identity);
		}
		Quaternion quaternion = boneTransform.Transform.rotation * Quaternion.Euler(locator.RotationOffset);
		Vector3 item = boneTransform.Transform.position + boneTransform.Transform.rotation * locator.PositionOffset;
		if (locator.UsesDeformations)
		{
			foreach (var locatorDeformation in visual.LocatorDeformations)
			{
				if (locatorDeformation.locatorGUID == locator.GUID)
				{
					item += quaternion * locatorDeformation.deformation;
				}
			}
		}
		return (item, quaternion);
	}

	public (Vector3, Quaternion) GetLocatorLocalPositionAndRotation(CharacterVisual visual, CharacterBodyLocator locator)
	{
		if (visual.BoneTransformByName == null)
		{
			return (Vector3.zero, Quaternion.identity);
		}
		if (!visual.BoneTransformByName.ContainsKey(locator.BoneName))
		{
			Debug.LogError("Locator " + locator.BoneName + " not found in visual " + visual.name);
			return (Vector3.zero, Quaternion.identity);
		}
		BoneTransform boneTransform = visual.BoneTransformByName[locator.BoneName];
		if (boneTransform.Transform == null)
		{
			return (Vector3.zero, Quaternion.identity);
		}
		Quaternion quaternion = boneTransform.Transform.localRotation * Quaternion.Euler(locator.RotationOffset);
		Vector3 item = boneTransform.Transform.localPosition + locator.PositionOffset;
		if (locator.UsesDeformations)
		{
			foreach (var locatorDeformation in visual.LocatorDeformations)
			{
				if (locatorDeformation.locatorGUID == locator.GUID)
				{
					item += quaternion * locatorDeformation.deformation;
				}
			}
		}
		return (item, quaternion);
	}
}
