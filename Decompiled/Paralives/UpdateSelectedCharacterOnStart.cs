public class UpdateSelectedCharacterOnStart : ParaSystemBase
{
	public override void Update()
	{
		Player player = PlayerManager.Instance.HybridPlayer1.Player;
		if (player.GetSelectedCharacterGUID() != 0L)
		{
			return;
		}
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (HouseholdManager.Instance.HasCurrentHousehold && character.Data.SerializedSelectedByPlayerAtIndexDoNotUseForGameplay != -1 && HouseholdManager.Instance.CurrentHousehold.Data.Characters.Contains(character.GUID))
			{
				CharacterManager.Instance.AddSelectedCharacter(character.GUID, character.Data.SerializedSelectedByPlayerAtIndexDoNotUseForGameplay);
			}
		}
		if (HouseholdManager.Instance.HasCurrentHousehold && player.SelectedCharactersGUID.Count == 0)
		{
			TryToSelectOneFreeCharacter(player.PlayerIndex);
		}
	}

	private void TryToSelectOneFreeCharacter(int playerIndex)
	{
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (HouseholdManager.Instance.CurrentHousehold.Data.Characters.Contains(character.GUID) && character.GetSelectingPlayer() == -1)
			{
				CharacterManager.Instance.SelectCharacter(character.GUID, playerIndex);
				break;
			}
		}
	}
}
