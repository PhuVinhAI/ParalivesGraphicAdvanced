using System.Collections.Generic;
using Setting;
using UnityEngine;

public class RelieveRandomNeedProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		NeedManager instance = NeedManager.Instance;
		Needs needs = Settings.Get<Needs>();
		List<ulong> list = new List<ulong>();
		UlongAndGuid[] needsToAffect = outcome.NeedsToAffect;
		foreach (UlongAndGuid ulongAndGuid in needsToAffect)
		{
			if (instance.GetNeedValue(ulongAndGuid, characterByGUID) < instance.GetNeedCap(ulongAndGuid, characterByGUID))
			{
				list.Add(ulongAndGuid);
			}
		}
		if (list.Count == 0)
		{
			return _errorResult;
		}
		ulong num = list[Random.Range(0, list.Count)];
		instance.ChangeNeedByValue(num, characterByGUID, 1f);
		if (outcome.FloatingTextProfile != 0L)
		{
			Need needByGUID = needs.GetNeedByGUID(num);
			string newValue = TranslationManager.Get("Need_" + needByGUID.DisplayName);
			string text = TranslationManager.Get(outcome.FloatingTextTranslationKey);
			text = text.Replace("{0}", newValue);
			UI.Get<UIFloatingText>().ShowAtCenterOfScreen(outcome.FloatingTextProfile, text);
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Relieve a random non-full basic need by 1";
	}
}
