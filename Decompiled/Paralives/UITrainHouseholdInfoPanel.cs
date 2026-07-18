using TMPro;

public class UITrainHouseholdInfoPanel : UIContainer
{
	public TextMeshProUGUI HeaderLabel;

	public TextMeshProUGUI BiographyLabel;

	private AssetHousehold _currentHousehold;

	private int _playerIndex;

	public void Refresh(int playerIndex, AssetHousehold household)
	{
		_currentHousehold = household;
		_playerIndex = playerIndex;
		HeaderLabel.text = household.Data.GetHouseholdName();
		BiographyLabel.text = (household.Data.Biography.StartsWith("HouseholdBio_") ? TranslationManager.Get(household.Data.Biography) : household.Data.Biography);
	}

	public void OnClickEditInParamaker()
	{
		StopStoryboard();
		CharacterManager.Instance.UnselectCharacter(PlayerManager.Instance.HybridPlayer1.Player.GetSelectedCharacterGUID(), _playerIndex);
		SavedGameManager.Instance.CurrentSavedGame.Data.CurrentHouseholdGUID = _currentHousehold.GUID;
		HouseholdManager.Instance.CurrentHousehold.Data.CharacterCreatorShouldUnselectThisHouseholdAfterCancellingChanges = true;
		SystemManager.Instance.RegisterMessage(new MessageSetPlayerCharacterCreatorMode
		{
			PlayerIndex = _playerIndex
		});
	}

	public void OnClickPlayNow()
	{
		StopStoryboard();
		CharacterManager.Instance.SelectCharacter(_currentHousehold.Data.Characters[0], _playerIndex);
		SavedGameManager.Instance.CurrentSavedGame.Data.CurrentHouseholdGUID = _currentHousehold.GUID;
		Back();
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(_playerIndex);
		EmotionsTutorialManager.Instance.StartTutorial();
		hybridPlayer.Player.IsInSelectHouseholdTutorial = false;
	}

	private void StopStoryboard()
	{
		StoryboardManager.Instance.Stop(_currentHousehold.Data.IntroStoryBoard);
	}

	public override void Back()
	{
		StopStoryboard();
		Hide();
	}
}
