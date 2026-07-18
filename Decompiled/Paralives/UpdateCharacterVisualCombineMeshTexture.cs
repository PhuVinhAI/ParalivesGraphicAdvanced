using System.Collections.Generic;
using UnityEngine;

public class UpdateCharacterVisualCombineMeshTexture : ParaSystemBase
{
	public override void Update()
	{
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			UpdateCombine(character);
		}
		foreach (AssetCharacter fakePhotoCharacter in CharacterManager.Instance.FakePhotoCharacters)
		{
			UpdateCombine(fakePhotoCharacter);
		}
	}

	private void UpdateCombine(AssetCharacter character)
	{
		AssetCharacterVisualData data = character.Visual.Data;
		if (data != null && character.IsVisualLoaded)
		{
			if (data.MeshStatus == CharacterVisualComponentUpdateStatus.Completed && data.TextureStatus != CharacterVisualComponentUpdateStatus.Waiting)
			{
				SetMesh(data, character);
			}
			if (data.TextureStatus == CharacterVisualComponentUpdateStatus.Completed && data.MeshStatus != CharacterVisualComponentUpdateStatus.Waiting)
			{
				SetTexture(data, character);
			}
		}
	}

	private void SetTexture(AssetCharacterVisualData characterVisual, AssetCharacter character)
	{
		Dictionary<string, bool> usageDictionary = new Dictionary<string, bool>();
		foreach (KeyValuePair<string, Texture> newTexture in characterVisual.NewTextures)
		{
			usageDictionary.Add(newTexture.Key, value: false);
		}
		if (character.IsVisibleInWorld)
		{
			CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(character.GUID);
			foreach (KeyValuePair<string, Texture> newTexture2 in characterVisual.NewTextures)
			{
				loadedCharacterVisual.SetSkinTexture(newTexture2.Key, PassOnOriginalTextureOrCopy(newTexture2.Key));
			}
		}
		CharacterVisual characterCreatorVisual = CharacterManager.Instance.GetCharacterCreatorVisual(character.GUID);
		if (characterCreatorVisual != null)
		{
			foreach (KeyValuePair<string, Texture> newTexture3 in characterVisual.NewTextures)
			{
				characterCreatorVisual.SetSkinTexture(newTexture3.Key, PassOnOriginalTextureOrCopy(newTexture3.Key));
			}
		}
		if (CharacterThumbnailManager.Instance.CurrentCharacterWaitingForThumbnail == character.GUID)
		{
			foreach (KeyValuePair<string, Texture> newTexture4 in characterVisual.NewTextures)
			{
				CharacterThumbnailManager.Instance.SetSkinTexture(newTexture4.Key, PassOnOriginalTextureOrCopy(newTexture4.Key));
			}
		}
		if (ItemMannequinCreationManager.Instance.CurrentCharacterForMannequinWaitingForCreation == character.GUID)
		{
			foreach (KeyValuePair<string, Texture> newTexture5 in characterVisual.NewTextures)
			{
				ItemMannequinCreationManager.Instance.SetSkinTexture(newTexture5.Key, PassOnOriginalTextureOrCopy(newTexture5.Key));
			}
		}
		characterVisual.IsTextureDirty = false;
		foreach (KeyValuePair<string, bool> item in usageDictionary)
		{
			if (!item.Value)
			{
				Object.Destroy(characterVisual.NewTextures[item.Key]);
			}
		}
		characterVisual.TextureStatus = CharacterVisualComponentUpdateStatus.Idle;
		Texture PassOnOriginalTextureOrCopy(string key)
		{
			if (usageDictionary[key])
			{
				Texture texture = characterVisual.NewTextures[key];
				Texture2D texture2D = new Texture2D(texture.width, texture.height, TextureFormat.RGBA64, texture.mipmapCount, linear: true);
				Graphics.CopyTexture(texture, texture2D);
				return texture2D;
			}
			usageDictionary[key] = true;
			return characterVisual.NewTextures[key];
		}
	}

	private void SetMesh(AssetCharacterVisualData characterVisual, AssetCharacter character)
	{
		Mesh characterMesh;
		bool originalMeshAlreadyUsed;
		if (characterVisual.NewMeshes.Count != 0)
		{
			characterMesh = characterVisual.NewMeshes[0];
			originalMeshAlreadyUsed = false;
			CharacterVisual characterVisual2 = null;
			if (character.IsVisibleInWorld)
			{
				characterVisual2 = CharacterManager.Instance.GetLoadedCharacterVisual(character.GUID);
				characterVisual2.SetMesh(PassOnOriginalMeshOrCopy());
			}
			CharacterVisual characterCreatorVisual = CharacterManager.Instance.GetCharacterCreatorVisual(character.GUID);
			if (characterCreatorVisual != null)
			{
				characterCreatorVisual.SetMesh(PassOnOriginalMeshOrCopy());
			}
			if (CharacterThumbnailManager.Instance.CurrentCharacterWaitingForThumbnail == character.GUID)
			{
				CharacterThumbnailManager.Instance.SetMesh(PassOnOriginalMeshOrCopy());
			}
			if (ItemMannequinCreationManager.Instance.CurrentCharacterForMannequinWaitingForCreation == character.GUID)
			{
				ItemMannequinCreationManager.Instance.SetMesh(PassOnOriginalMeshOrCopy());
			}
			if (!originalMeshAlreadyUsed)
			{
				Object.Destroy(characterMesh);
			}
			characterVisual.NewMeshes.RemoveAt(0);
			if (characterVisual2 != null)
			{
				characterVisual2.UpdateStandaloneEquipments(character.Data.CurrentCharacterModelGUID, characterVisual.NewMeshes, characterVisual.NewStandaloneMaterials);
			}
			if (characterCreatorVisual != null)
			{
				characterCreatorVisual.UpdateStandaloneEquipments(character.Data.CurrentCharacterModelGUID, characterVisual.NewMeshes, characterVisual.NewStandaloneMaterials);
			}
			if (CharacterThumbnailManager.Instance.CurrentCharacterWaitingForThumbnail == character.GUID)
			{
				CharacterThumbnailManager.Instance.CharacterObject.GetComponent<CharacterVisual>().UpdateStandaloneEquipments(character.Data.CurrentCharacterModelGUID, characterVisual.NewMeshes, characterVisual.NewStandaloneMaterials);
			}
			characterVisual.MeshStatus = CharacterVisualComponentUpdateStatus.Idle;
			characterVisual.NewMeshes = null;
		}
		Mesh PassOnOriginalMeshOrCopy()
		{
			if (originalMeshAlreadyUsed)
			{
				return Object.Instantiate(characterMesh);
			}
			originalMeshAlreadyUsed = true;
			return characterMesh;
		}
	}
}
