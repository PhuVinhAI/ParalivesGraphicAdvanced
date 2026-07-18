using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateCharacterSelector : ParaSystemBase
{
	public override void Update()
	{
		CharacterSelector setting = Settings.Get<CharacterSelector>();
		foreach (KeyValuePair<ulong, CharacterVisual> loadedCharacterVisual in CharacterManager.Instance.LoadedCharacterVisuals)
		{
			CheckIfCharacterIsSelected(loadedCharacterVisual, setting);
		}
		foreach (KeyValuePair<ulong, CharacterVisual> photoModeTemporaryAddedCharacterVisual in CharacterManager.Instance.PhotoModeTemporaryAddedCharacterVisuals)
		{
			CheckIfCharacterIsSelected(photoModeTemporaryAddedCharacterVisual, setting);
		}
		foreach (KeyValuePair<ulong, CharacterVisual> photoModeDuplicatedCharacterVisual in CharacterManager.Instance.PhotoModeDuplicatedCharacterVisuals)
		{
			CheckIfCharacterIsSelected(photoModeDuplicatedCharacterVisual, setting);
		}
	}

	private void CheckIfCharacterIsSelected(KeyValuePair<ulong, CharacterVisual> character, CharacterSelector setting)
	{
		ulong key = character.Key;
		if (key == 0L)
		{
			return;
		}
		AssetCharacter character2 = AssetManager.Instance.GetCharacter(key);
		if (character2 != null && !character2.IsDummy && !character2.DoNotLoadVisual)
		{
			bool flag = CharacterManager.Instance.IsCharacterInEdition(key);
			bool flag2 = IsSelected(key) && !flag && !UIPhotoMode.TakingPicture && character.Value.MeshSetOnce && !StoryboardManager.Instance.IsCurrentlyPlayingStoryboards;
			CharacterSelectionObject characterSelectionObject = character.Value.SelectionObject;
			if (characterSelectionObject == null)
			{
				CharacterSelectionObject characterSelectionObject2 = (character.Value.SelectionObject = new GameObject("Selector").AddComponent<CharacterSelectionObject>());
				characterSelectionObject = characterSelectionObject2;
				characterSelectionObject.Init();
				characterSelectionObject.transform.parent = character.Value.transform;
			}
			characterSelectionObject.SetMesh(setting.Mesh);
			characterSelectionObject.SetShader(setting.ShaderType, setting.ShaderLightingMethod, setting.RenderOnTop, setting.Transparent, setting.Texture);
			characterSelectionObject.transform.localPosition = setting.SelectorPosition;
			characterSelectionObject.transform.rotation = Quaternion.Euler(setting.SelectorRotation);
			characterSelectionObject.transform.localScale = setting.SelectorScale;
			characterSelectionObject.gameObject.SetActive(flag2 && setting.EnableSelector);
			AssetCharacterDataInteraction firstRunningInteractionOfCharacter = InteractionManager.Instance.GetFirstRunningInteractionOfCharacter(key);
			if (firstRunningInteractionOfCharacter != null && (firstRunningInteractionOfCharacter.UsedItem.IsSome(out var value) || character2.Data.RestrictedOnItem.IsSome(out value)))
			{
				characterSelectionObject.transform.position = value.LocatorPosition + setting.SelectorPosition;
			}
		}
	}

	private bool IsSelected(ulong characterGUID)
	{
		for (int i = 0; i < PlayerManager.Instance.PlayerCount; i++)
		{
			Player player = PlayerManager.Instance.GetHybridPlayer(i).Player;
			if ((player.State == GameStates.LiveMode || player.State == GameStates.Photo) && player.HasCharacterSelected(characterGUID))
			{
				return true;
			}
		}
		return false;
	}
}
