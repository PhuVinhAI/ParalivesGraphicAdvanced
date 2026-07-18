using System.Collections.Generic;

public class PerformOutcomeOnTargetCharacterProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.OutcomesToPerformOnTargetCharacter == null || outcome.OutcomesToPerformOnTargetCharacter.Length == 0)
		{
			return _errorResult;
		}
		List<ulong> charactersThatCanBeSelected = new List<ulong>();
		List<ulong> list = new List<ulong>();
		if (data.BrainLogicGUID != 0L)
		{
			list.Add(data.CharacterGUID);
			UI.Get<UICharacters>(0).SetCharacterSelectionModeFromBrainLogic(charactersThatCanBeSelected, list, delegate(ulong characterGUID)
			{
				if (outcome.MakeTargetMainCharacter)
				{
					data.CharacterGUID = characterGUID;
				}
				data.OtherCharacterGUID = characterGUID;
				Outcome[] outcomesToPerformOnTargetCharacter = outcome.OutcomesToPerformOnTargetCharacter;
				foreach (Outcome outcome2 in outcomesToPerformOnTargetCharacter)
				{
					OutcomeManager.Instance.ProcessOutcome(outcome2, data);
				}
			}, delegate
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
				for (int num = characterByGUID.Data.WantCooldowns.Count - 1; num >= 0; num--)
				{
					if (characterByGUID.Data.WantCooldowns[num].WantGUID == data.WantGUID)
					{
						characterByGUID.Data.WantCooldowns.RemoveAt(num);
					}
				}
				characterByGUID.Data.BrainLogicForWantsUsedToday.Remove(data.BrainLogicGUID);
			});
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Perform outcomes on selected target character";
	}
}
