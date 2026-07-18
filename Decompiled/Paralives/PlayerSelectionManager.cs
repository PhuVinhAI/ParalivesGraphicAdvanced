using Setting;

public class PlayerSelectionManager
{
	public static void TrySelect(int playerIndex, ulong characterGUID, bool canGoToCharacterCreator = true)
	{
		Player player = PlayerManager.Instance.Players[playerIndex];
		if (player.State == GameStates.CharacterCreator)
		{
			if (player.GetSelectedCharacterGUID() != characterGUID)
			{
				Settings.Get<Audio>().CharacterCreator.AudioSwitchCharacterCreator.Play();
				UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(playerIndex);
				uITransitionFade.ActionFadedIn = delegate
				{
					SwitchCharacterInEditon(playerIndex, characterGUID);
				};
				uITransitionFade.Show();
			}
			return;
		}
		if (InputManager.Shift)
		{
			if (!player.HasCharacterSelected(characterGUID))
			{
				CharacterManager.Instance.AddSelectedCharacter(characterGUID, playerIndex);
				Settings.Get<Audio>().CharacterCreator.AudioSwitchCharacterLiveMode.Play();
			}
			else if (player.SelectedCharactersGUID.Count > 1)
			{
				CharacterManager.Instance.UnselectCharacter(characterGUID, playerIndex);
			}
		}
		else if (player.SelectedCharactersGUID.Count > 1 || (player.SelectedCharactersGUID.Count <= 1 && player.GetSelectedCharacterGUID() != characterGUID))
		{
			CharacterManager.Instance.SelectCharacter(characterGUID, playerIndex);
			Settings.Get<Audio>().CharacterCreator.AudioSwitchCharacterLiveMode.Play();
		}
		if (player.State != GameStates.CharacterCreator || player.State != GameStates.LiveMode)
		{
			SystemManager.Instance.RegisterMessage(new MessageSetPlayerLiveMode
			{
				PlayerIndex = playerIndex
			});
		}
		if (InputManager.ControlOrCommand && canGoToCharacterCreator)
		{
			UITransitionFade uITransitionFade2 = UI.Get<UITransitionFade>(playerIndex);
			uITransitionFade2.ActionFadedIn = delegate
			{
				SetModeCharacterCreator(playerIndex, characterGUID);
			};
			uITransitionFade2.Show();
		}
	}

	public static void SwitchCharacterInEditon(int playerIndex, ulong characterGUID)
	{
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(playerIndex);
		CharacterThumbnailManager.Instance.CreateRequest(hybridPlayer.Player.GetSelectedCharacterGUID(), 0uL, 0uL, 0uL, null, null, 0uL, 0uL, 0uL, writeOnDisk: true, null, 0uL, 0uL);
		hybridPlayer.CharacterVisualInEdition.ResetObjects();
		CharacterManager.Instance.SelectCharacter(characterGUID, playerIndex);
		SetModeCharacterCreator(playerIndex, characterGUID);
	}

	private static void SetModeCharacterCreator(int playerIndex, ulong characterGUID)
	{
		SystemManager.Instance.RegisterMessage(new MessageSetPlayerCharacterCreatorMode
		{
			PlayerIndex = playerIndex
		});
		UI.Get<UICharacterCreator>(playerIndex).UpdateUI(AssetManager.Instance.GetCharacter(characterGUID));
	}
}
