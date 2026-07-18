using System.Collections.Generic;
using Setting;

public class HasDoneActionOnItemCreatedBySpecificParaSinceEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, List<ulong> characters, bool hasEvaluatedCharacters) EvaluateCharacters(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RecentAction))
		{
			return (evaluatesTrue: false, characters: new List<ulong>(), hasEvaluatedCharacters: true);
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float num = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		List<ulong> list = new List<ulong>();
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.Data.ItemCreatorGUID != 0L && !(assetCharacterMemoryLogSaveData.StartTime < num) && assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Action && assetCharacterMemoryLogSaveData.Data.ActionGUID == requirement.RecentAction)
			{
				if ((requirement.IgnoringSelf && assetCharacterMemoryLogSaveData.Data.ItemCreatorGUID == data.CharacterGUID) || data.OtherCharacterGUID != assetCharacterMemoryLogSaveData.Data.ItemCreatorGUID)
				{
					return (evaluatesTrue: false, characters: new List<ulong>(), hasEvaluatedCharacters: true);
				}
				list.Add(assetCharacterMemoryLogSaveData.Data.ItemCreatorGUID);
			}
		}
		return (evaluatesTrue: list.Count > 0, characters: list, hasEvaluatedCharacters: true);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = (requirement.IgnoringSelf ? "by OTHER PARA" : "by SELF");
		if (requirement.RecentAction == 0L)
		{
			return "Has done action [...] with item created " + text + " in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
		}
		ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(requirement.RecentAction);
		if (actionByGUID == null)
		{
			return "Has done action [NULL] with item created " + text + " in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
		}
		return "Has done action " + actionByGUID.DisplayName + " with item created " + text + " in the last " + FormatService.GetElapsedTimeFromMinutes(requirement.TimePeriodSinceInMinutes);
	}
}
