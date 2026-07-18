using System.Collections.Generic;
using Setting;
using UnityEngine;

public class GiveRandomWantProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		Wants wants = Settings.Get<Wants>();
		List<ulong> list = new List<ulong>();
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character.Data.OfferedWants.Count == 0)
		{
			return _errorResult;
		}
		foreach (AssetCharacterOfferedWant offeredWant in character.Data.OfferedWants)
		{
			bool flag = false;
			foreach (AssetCharacterWantData want in character.Data.Wants)
			{
				if (want.WantGUID == offeredWant.WantGUID)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				Want wantByGUID = wants.GetWantByGUID(offeredWant.WantGUID);
				if (wantByGUID.WantType == WantTypes.Want)
				{
					list.Add(wantByGUID.GUID);
				}
			}
		}
		if (list.Count == 0)
		{
			return _errorResult;
		}
		WantsManager.Instance.AddWant(character, list[Random.Range(0, list.Count)], data.BrainLogicGUID, 0uL, 0uL, 0uL, 0uL, doesNotCount: true);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Give random want that does not count for max";
	}
}
