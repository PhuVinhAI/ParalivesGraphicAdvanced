using System;
using System.Collections.Generic;

public class MultiselectTutorialManager
{
	private static readonly Lazy<MultiselectTutorialManager> lazy = new Lazy<MultiselectTutorialManager>(() => new MultiselectTutorialManager());

	private const int _playerIndex = 0;

	private UIMultiselectTutorial _uiMultiselectTutorial;

	public static MultiselectTutorialManager Instance => lazy.Value;

	public void StartTutorial()
	{
		PlayerManager.Instance.Players[0].CanChangeSelectionIntro = true;
		_uiMultiselectTutorial = UI.GetOrNull<UIMultiselectTutorial>(0, createIfNotExists: true);
		if (_uiMultiselectTutorial != null)
		{
			_uiMultiselectTutorial.Show();
		}
	}

	public void StopTutorial()
	{
		_uiMultiselectTutorial = UI.GetOrNull<UIMultiselectTutorial>(0, createIfNotExists: true);
		if (_uiMultiselectTutorial != null)
		{
			_uiMultiselectTutorial.Hide();
		}
	}

	public bool CheckAllCharactersInHouseholdSelected()
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return false;
		}
		List<ulong> characters = HouseholdManager.Instance.CurrentHousehold.Data.Characters;
		if (characters.Count + 1 != PlayerManager.Instance.Players[0].SelectedCharactersGUID.Count)
		{
			return false;
		}
		foreach (ulong item in characters)
		{
			if (!PlayerManager.Instance.Players[0].SelectedCharactersGUID.Contains(item))
			{
				return false;
			}
		}
		bool flag = false;
		foreach (ulong item2 in PlayerManager.Instance.Players[0].SelectedCharactersGUID)
		{
			if (CharacterManager.Instance.GetCharacterByGUID(item2).IsPartOfTutorialHousehold)
			{
				flag = true;
			}
		}
		if (flag)
		{
			OutcomeManager.Instance.ProcessOutcome(new Outcome
			{
				Type = OutcomeType.ReenableItemFaderByItemId,
				Value = 744
			}, default(OutcomeData));
			OutcomeManager.Instance.ProcessOutcome(new Outcome
			{
				Type = OutcomeType.ReenableItemFaderByItemId,
				Value = 745
			}, default(OutcomeData));
			OutcomeManager.Instance.ProcessOutcome(new Outcome
			{
				Type = OutcomeType.DisableItemByName,
				Name = "TransportationTrainFrontRoof"
			}, default(OutcomeData));
			GoHereTutorialManager.Instance.NextTutorialStep();
			PlayerManager.Instance.Players[0].CanChangeSelectionIntro = false;
		}
		return flag;
	}
}
