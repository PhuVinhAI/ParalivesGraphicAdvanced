using System.Collections.Generic;
using Setting;
using UnityEngine;

public class GiveRandomOccupationUpgradePointProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < character.Data.Occupations.Count; i++)
		{
			if (character.Data.Occupations[i].IsActive)
			{
				list.Add(i);
			}
		}
		if (list.Count == 0)
		{
			return _errorResult;
		}
		int num = list[Random.Range(0, list.Count)];
		OccupationsManager.Instance.GrantOccupationUpgradeToCharacter(character, num, forceUpgrade: true);
		if (outcome.FloatingTextProfile != 0L)
		{
			Occupation occupationByIndex = OccupationsManager.Instance.GetOccupationByIndex(character, num);
			UI.Get<UIFloatingText>().ShowAtCenterOfScreen(outcome.FloatingTextProfile, TranslationManager.Get(outcome.FloatingTextTranslationKey, TranslationManager.Get("OccupationName_" + occupationByIndex.DisplayName)));
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Give an occupation upgrade point in a random occupation";
	}
}
