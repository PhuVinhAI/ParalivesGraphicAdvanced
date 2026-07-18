using System.Collections.Generic;
using Setting;
using UnityEngine;

public class CharacterClothPhysics : MonoBehaviour
{
	private Dictionary<ulong, CharacterClothPhysicsBone> _clothPhysicsBones = new Dictionary<ulong, CharacterClothPhysicsBone>();

	public CharacterVisual CharacterVisual { get; set; }

	private void LateUpdate()
	{
		if (SavedGameManager.Instance.HasLoadedSavedGame)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(CharacterVisual.CharacterGUID);
			if (character != null)
			{
				AssetCharacterVisual visual = character.Visual;
				UpdateClothPhysics(character, visual);
			}
		}
	}

	private void UpdateClothPhysics(AssetCharacter character, AssetCharacterVisual characterVisual)
	{
		AnimatedClothBone[] clothBones = Settings.Get<ClothPhysics>().ClothBones;
		foreach (AnimatedClothBone animatedClothBone in clothBones)
		{
			if (animatedClothBone.CharacterModel != character.Data.CurrentCharacterModelGUID)
			{
				continue;
			}
			if (!CharacterVisual.BoneTransformByName.ContainsKey(animatedClothBone.BoneName))
			{
				Debug.Log("Warning - CharacterClothPhysics: Character does not have a bone name [" + animatedClothBone.BoneName + "]");
				continue;
			}
			BoneTransform boneTransform = CharacterVisual.BoneTransformByName[animatedClothBone.BoneName];
			CharacterClothPhysicsBone characterClothPhysicsBone = null;
			if (_clothPhysicsBones.ContainsKey(animatedClothBone.GUID))
			{
				characterClothPhysicsBone = _clothPhysicsBones[animatedClothBone.GUID];
			}
			else
			{
				characterClothPhysicsBone = new CharacterClothPhysicsBone();
				characterClothPhysicsBone.Init(CharacterVisual.transform);
				_clothPhysicsBones[animatedClothBone.GUID] = characterClothPhysicsBone;
			}
			if (CharacterVisual.IsFakePhotoModeModel)
			{
				characterClothPhysicsBone.UpdateFaked(animatedClothBone, boneTransform);
			}
			else
			{
				characterClothPhysicsBone.Update(animatedClothBone, boneTransform, Time.deltaTime);
			}
		}
	}
}
