using Setting;

public class UpdateLoopRequests : ParaSystemBase
{
	private bool CanShowExclamation(AssetCharacter character)
	{
		if (character == null || character.IsInHousehold || !character.IsVisualLoaded || character.IsInImpostorLot)
		{
			return false;
		}
		CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(character.GUID);
		if (loadedCharacterVisual == null || !loadedCharacterVisual.IsVisible)
		{
			return false;
		}
		return true;
	}

	public override void Update()
	{
		Player player = PlayerManager.Instance.HybridPlayer1.Player;
		bool flag = !HouseholdManager.Instance.HasCurrentHousehold || HouseholdManager.Instance.CurrentHousehold.IsTemporaryHousehold || HouseholdManager.Instance.CurrentHousehold.JustCameOutOfTheIntro;
		bool flag2 = player.IsInIntro || flag || player.State != GameStates.LiveMode;
		if (GoalsManager.Instance.CurrentRequests.Count == 0 || flag2)
		{
			GoalsManager.Instance.CurrentRequestBoards.Clear();
		}
		if (flag2)
		{
			return;
		}
		Goals goals = Settings.Get<Goals>();
		if (!goals.ShowThoughtBubblesForGoals)
		{
			return;
		}
		if (GoalsManager.Instance.CurrentRequestBoards.Count == 0)
		{
			foreach (ItemObjectRoot allItem in ItemManager.Instance.AllItems)
			{
				if (allItem.CatalogueGUID == goals.RequestBoard)
				{
					GoalsManager.Instance.CurrentRequestBoards.Add(allItem);
				}
			}
		}
		UIThoughtBubbles uIThoughtBubbles = UI.Get<UIThoughtBubbles>(0);
		if (ParaTime.TotalMinutes > SavedGameManager.Instance.CurrentSavedGame.Data.NPCInitiativeCooldown)
		{
			foreach (var currentRequest in GoalsManager.Instance.CurrentRequests)
			{
				if (currentRequest.requester != 0L)
				{
					AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(currentRequest.requester);
					if (characterByGUID != null && CanShowExclamation(characterByGUID))
					{
						uIThoughtBubbles.AddThoughtBubble(currentRequest.requester, null, goals.RequestAvailableThoughtBubble);
					}
				}
			}
		}
		if (GoalsManager.Instance.CurrentRequests.Count > 0)
		{
			foreach (ItemObjectRoot currentRequestBoard in GoalsManager.Instance.CurrentRequestBoards)
			{
				uIThoughtBubbles.AddThoughtBubble(0uL, currentRequestBoard, goals.RequestAvailableThoughtBubble);
			}
		}
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (CanShowExclamation(character) && GoalsManager.Instance.NPCHasRequestToTurnInWithAnyHouseholdCharacter(character.GUID))
			{
				uIThoughtBubbles.AddThoughtBubble(character.GUID, null, goals.RequestCompletedThoughtBubble);
			}
		}
	}
}
