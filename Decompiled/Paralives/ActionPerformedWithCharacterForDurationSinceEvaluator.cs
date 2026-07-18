using Setting;
using UnityEngine;

public class ActionPerformedWithCharacterForDurationSinceEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		float num = 0f;
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Action && (requirement.RecentAction == 0L || requirement.RecentAction == assetCharacterMemoryLogSaveData.Data.ActionGUID) && assetCharacterMemoryLogSaveData.Data.OtherCharacterGUID == data.OtherCharacterGUID)
			{
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				num += assetCharacterMemoryLogSaveData.EndTime - assetCharacterMemoryLogSaveData.StartTime;
			}
		}
		num = Mathf.Min(num, ParaTime.TotalMinutes - data.TimeSince);
		float item = num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string elapsedTimeFromMinutes = FormatService.GetElapsedTimeFromMinutes(requirement.Value);
		if (requirement.RecentAction == 0L)
		{
			return $"Any action performed with character for {requirement.Rule} {elapsedTimeFromMinutes}";
		}
		ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(requirement.RecentAction);
		if (actionByGUID == null)
		{
			return $"Is doing action [NULL] with character for {requirement.Rule} {elapsedTimeFromMinutes}";
		}
		return $"Is doing action {actionByGUID.DisplayName} with character for {requirement.Rule} {elapsedTimeFromMinutes}";
	}
}
