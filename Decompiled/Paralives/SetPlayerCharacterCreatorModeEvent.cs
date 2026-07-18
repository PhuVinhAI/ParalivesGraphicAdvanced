using Setting;

public class SetPlayerCharacterCreatorModeEvent : ParaMessageSystem<MessageSetPlayerCharacterCreatorMode>
{
	public override void UpdateMessage(MessageSetPlayerCharacterCreatorMode message)
	{
		Player player = PlayerManager.Instance.Players[message.PlayerIndex];
		player.State = GameStates.CharacterCreator;
		ulong selectedCharacterGUID = player.GetSelectedCharacterGUID();
		CharacterManager.Instance.SelectCharacter(selectedCharacterGUID, message.PlayerIndex);
		UndoRedoManager.Instance.ClearStack(player.PlayerIndex);
		if (selectedCharacterGUID != 0L)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
			AssetCharacterVisualData data = character.Visual.Data;
			data.IsTextureDirty = true;
			data.IsAutoEquipedDirty = true;
			data.IsMeshCompositionDirty = true;
			data.IsStandaloneItemsDirty = true;
			PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).CharacterVisualInEdition.CharacterGUID = selectedCharacterGUID;
			UI.Get<UICharacterCreator>(0).UpdateUI(character);
			Settings.Get<Audio>().CharacterCreator.AudioCharacterCreatorEnter.Play();
		}
	}
}
