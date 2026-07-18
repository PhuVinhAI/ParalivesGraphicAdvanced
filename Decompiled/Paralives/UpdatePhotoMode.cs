using System.Collections.Generic;
using Animancer;
using UnityEngine;

public class UpdatePhotoMode : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		UIPhotoMode orNull = UI.GetOrNull<UIPhotoMode>(player.PlayerIndex);
		if (orNull == null || !orNull.PhotoModeActive)
		{
			return;
		}
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (character == null || character.Data.IsDeadOrTakenAway || character.IsDummy || character.DoNotLoadVisual || !character.IsVisualLoaded)
			{
				continue;
			}
			if (!orNull.HasCharacterVisualLoaded(character.GUID))
			{
				CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(character.GUID);
				if (loadedCharacterVisual == null || loadedCharacterVisual.Mesh == null)
				{
					continue;
				}
				CharacterAnimator characterAnimator = loadedCharacterVisual.CharacterAnimator;
				CharacterVisual characterVisual = Object.Instantiate(CharacterManager.Instance.CharacterPrefab);
				characterVisual.transform.localPosition = loadedCharacterVisual.transform.localPosition;
				characterVisual.transform.localEulerAngles = loadedCharacterVisual.transform.localEulerAngles;
				characterVisual.CharacterGUID = character.GUID;
				characterVisual.SetMesh(loadedCharacterVisual.Mesh);
				foreach (KeyValuePair<string, Texture> item in loadedCharacterVisual.TextureDictionary)
				{
					characterVisual.SetSkinTexture(item.Key, item.Value);
				}
				foreach (GameObject standaloneMeshObject in loadedCharacterVisual.StandaloneMeshObjects)
				{
					characterVisual.AddPhotoModeStandaloneItem(standaloneMeshObject);
				}
				characterVisual.RootScale = loadedCharacterVisual.RootScale;
				characterVisual.IsFakePhotoModeModel = true;
				AnimancerState animancerState = characterVisual.CharacterAnimator.PlayAnimation(characterAnimator.CurrentlyPlayingAnimationGUID, null, 0f);
				animancerState.NormalizedTime = animancerState.NormalizedTime;
				orNull.AddVisual(character.GUID, characterVisual);
				character.Visual.Data.InPhotoMode = true;
			}
			if (character.GetSelectingPlayer() == player.PlayerIndex && orNull.CurrentCharacterGUID != character.GUID)
			{
				orNull.CurrentCharacterGUID = character.GUID;
				orNull.InitializeAnimatorFields();
			}
		}
		foreach (AssetCharacter fakePhotoCharacter in CharacterManager.Instance.FakePhotoCharacters)
		{
			if (fakePhotoCharacter.GetSelectingPlayer() == player.PlayerIndex && orNull.CurrentCharacterGUID != fakePhotoCharacter.GUID)
			{
				orNull.CurrentCharacterGUID = fakePhotoCharacter.GUID;
				orNull.InitializeAnimatorFields();
			}
		}
		if (orNull.OverrideTime == -1f)
		{
			float timeOfDay = (UpdateStarOrbit.DebugTimeOfDay ? UpdateStarOrbit.DebugTimeOfDayInMinutes : ParaTime.MinutesOfDay);
			orNull.SetTimeOfDay(timeOfDay);
		}
		UI.Get<UIKeyBindingTips>(0).AddBindingTip("KeybindingTip_HideUI", "ToggleUI");
	}
}
