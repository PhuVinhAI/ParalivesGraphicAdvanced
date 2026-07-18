using System.Collections.Generic;
using Setting;

public class OpenNPCPickerAndInjectTownAutonomyRuleTargettingOwnLotProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return _errorResult;
		}
		ulong lastFrequentedLotGUID = characterByGUID.Data.LastFrequentedLotGUID;
		List<AssetCharacterRelationshipData> relationships = characterByGUID.Data.Relationships;
		UISelectCharacters uISelectCharacters = UI.Get<UISelectCharacters>(0);
		List<AssetCharacter> list = new List<AssetCharacter>();
		foreach (AssetCharacterRelationshipData item in relationships)
		{
			AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(item.With);
			if (characterByGUID2 != null && !characterByGUID2.IsInHousehold)
			{
				list.Add(characterByGUID2);
			}
		}
		uISelectCharacters.Show();
		uISelectCharacters.Init(list, outcome.TownAutonomyRule, lastFrequentedLotGUID, outcome.NotificationOnUserSelectedCharacter, outcome.NotificationOnUserSelectedCharacterError, OnUserSelectedCharacters);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = "[no rule selected]";
		if (outcome.TownAutonomyRule != 0L)
		{
			TownAutonomyRule townAutonomyRuleByGUID = Settings.Get<Autonomy>().GetTownAutonomyRuleByGUID(outcome.TownAutonomyRule);
			text = ((townAutonomyRuleByGUID != null) ? townAutonomyRuleByGUID.DisplayName : "[null]");
		}
		return "Select NPCs and inject " + text + " rule";
	}

	private void OnUserSelectedCharacters(List<AssetCharacter> selection, ulong townAutonomyRule, ulong lotGUID, ulong notificationGUID, ulong notificationErrorGUID)
	{
		foreach (AssetCharacter item in selection)
		{
			for (int i = 0; i < item.Data.Occupations.Count; i++)
			{
				(bool, bool) tuple = OccupationsManager.Instance.CheckIfInSchedule(item, i, ParaTime.DayOfWeek, ParaTime.MinutesOfDay);
				if (tuple.Item1 && tuple.Item2)
				{
					NotificationManager.Instance.ShowNotification(new NotificationData
					{
						CharacterGUIDs = new ulong[1] { item.GUID },
						NotificationGUID = notificationErrorGUID
					}, ignoreNonHouseholdCharacters: false);
					return;
				}
			}
			item.Data.EndOfCurrentTownAutonomyAction = ParaTime.TotalMinutes;
			PathfindingManager.Instance.SetCharacterPathfindingDataToNull(item);
			item.Data.CurrentInteractionsInQueue.Clear();
			CharacterManager.Instance.ResetTownAutonomy(item);
			AutonomyManager.Instance.InjectTownAutonomyToCharacter(item, townAutonomyRule, lotGUID, 0uL);
			NotificationManager.Instance.ShowNotification(new NotificationData
			{
				CharacterGUIDs = new ulong[1] { item.GUID },
				NotificationGUID = notificationGUID
			}, ignoreNonHouseholdCharacters: false);
		}
	}
}
