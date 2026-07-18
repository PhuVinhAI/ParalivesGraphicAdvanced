using System.Collections.Generic;
using UnityEngine;

public class GetRandomWantFromTogetherCardUserProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L || data.OtherCharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.OtherCharacterGUID);
		if (characterByGUID.Data.Wants.Count == 0)
		{
			return _errorResult;
		}
		ulong wantGUID = characterByGUID.Data.Wants[Random.Range(0, characterByGUID.Data.Wants.Count)].WantGUID;
		WantsManager.Instance.AddWant(CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID), wantGUID, 0uL, 0uL, 0uL, 0uL, 0uL, doesNotCount: true);
		if (ReturnOutcomeResults)
		{
			return new OutcomeResult
			{
				ResultType = OutcomeResultTypes.Normal,
				ResultData = new List<OutcomeResultData>
				{
					new OutcomeResultData
					{
						CharacterGUID = data.CharacterGUID,
						ResultType = OutcomeResultDataTypes.WantGained,
						WantGUID = wantGUID
					}
				}
			};
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Get random want from together card user";
	}
}
