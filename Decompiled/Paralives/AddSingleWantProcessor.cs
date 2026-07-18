using System.Collections.Generic;
using Setting;

public class AddSingleWantProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.Want == 0L)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		Occupation occupationByIndex = OccupationsManager.Instance.GetOccupationByIndex(character, data.OccupationIndex);
		AssetCharacterWantData item = new AssetCharacterWantData
		{
			Timestamp = ParaTime.TotalMinutes,
			WantGUID = outcome.Want,
			OccupationGUID = (occupationByIndex?.GUID ?? 0),
			DoesNotCount = outcome.WantIgnoresLimit
		};
		character.Data.Wants.Add(item);
		if (ReturnOutcomeResults)
		{
			return new OutcomeResult
			{
				ResultType = OutcomeResultTypes.Normal,
				ResultData = new List<OutcomeResultData>
				{
					new OutcomeResultData
					{
						ResultType = OutcomeResultDataTypes.WantGained,
						CharacterGUID = data.CharacterGUID,
						WantGUID = outcome.Want
					}
				}
			};
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = (outcome.WantIgnoresLimit ? " (ignoring want limit)" : "");
		if (outcome.Want == 0L)
		{
			return "Add want [Not set]" + text;
		}
		Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(outcome.Want);
		if (wantByGUID == null)
		{
			return "Add want [null]" + text;
		}
		return "Add want " + wantByGUID.DisplayName + text;
	}
}
