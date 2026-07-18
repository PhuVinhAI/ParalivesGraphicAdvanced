using System.Collections.Generic;

public class GetToKnowProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		if (HouseholdManager.Instance.CurrentHousehold.Data.Characters.Contains(data.CharacterGUID))
		{
			return _errorResult;
		}
		AssetSavedGame currentSavedGame = SavedGameManager.Instance.CurrentSavedGame;
		bool flag = false;
		for (int i = 0; i < currentSavedGame.Data.KnownInformationOnCharacters.Count; i++)
		{
			AssetKnownInformationOnCharacterData assetKnownInformationOnCharacterData = currentSavedGame.Data.KnownInformationOnCharacters[i];
			if (assetKnownInformationOnCharacterData.CharacterGUID == data.CharacterGUID)
			{
				assetKnownInformationOnCharacterData.KnownInformation |= outcome.InformationToGet;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			currentSavedGame.Data.KnownInformationOnCharacters.Add(new AssetKnownInformationOnCharacterData
			{
				CharacterGUID = data.CharacterGUID,
				KnownInformation = outcome.InformationToGet
			});
		}
		SavedGameManager.Instance.CurrentSavedGame.IsSaveDirty = true;
		if (ReturnOutcomeResults)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
			GetToKnowData data2 = GetToKnowManager.Instance.GetData(character, outcome.InformationToGet);
			string text = "";
			if (data2.TranslatedKey != null)
			{
				text = TranslationManager.Get(data2.TranslatedKey, data2.Parameters);
			}
			if (data2.MultipleData != null)
			{
				for (int j = 0; j < data2.MultipleData.Length; j++)
				{
					if (text.Length > 0)
					{
						text += ", ";
					}
					text += TranslationManager.Get(data2.MultipleData[j].TranslatedKey, data2.MultipleData[j].Parameters);
				}
			}
			OutcomeResult result = default(OutcomeResult);
			result.ResultType = OutcomeResultTypes.Normal;
			result.ResultData = new List<OutcomeResultData>();
			result.ResultData.Add(new OutcomeResultData
			{
				CharacterGUID = data.CharacterGUID,
				ResultType = OutcomeResultDataTypes.GetToKnow,
				GetToKnowData = text
			});
			return result;
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.InformationToGet == (KnownInformationOnCharacter)0)
		{
			return "Unlock get to know [no information set]";
		}
		return $"Unlock get to know {outcome.InformationToGet}";
	}
}
