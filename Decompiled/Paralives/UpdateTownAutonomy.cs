using System.Collections.Generic;
using System.Text;
using Setting;
using UnityEngine;

public class UpdateTownAutonomy : ParaSystemBase
{
	private int _characterIndexToUpdate;

	public override void Update()
	{
		Autonomy autonomy = Settings.Get<Autonomy>();
		if (!ParaTime.IsPaused && CharacterManager.Instance.Characters.Count != 0 && autonomy.EnableTownAutonomy && !PlayerManager.Instance.HybridPlayer1.Player.IsInIntro && !GameLoadingManager.Instance.HasRequests)
		{
			UpdateOneCharacter(autonomy);
			_characterIndexToUpdate++;
			if (_characterIndexToUpdate >= CharacterManager.Instance.Characters.Count)
			{
				_characterIndexToUpdate = 0;
			}
		}
	}

	private void UpdateOneCharacter(Autonomy autonomySetting)
	{
		if (_characterIndexToUpdate >= CharacterManager.Instance.Characters.Count)
		{
			return;
		}
		AssetCharacter assetCharacter = CharacterManager.Instance.Characters[_characterIndexToUpdate];
		AssetCharacterData characterData = assetCharacter.Data;
		Logger<UpdateTownAutonomy>.GetLogger()?.LogCharacter(assetCharacter, "Running town autonomy", "UpdateOneCharacter", 32, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateTownAutonomy.cs");
		if (characterData.IsDeadOrTakenAway || assetCharacter.IsDummy || assetCharacter.DoNotLoadVisual)
		{
			Logger<UpdateTownAutonomy>.GetLogger()?.LogCharacter(assetCharacter, " Dead, taken away, dummy or do not load, skipping", "UpdateOneCharacter", 36, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateTownAutonomy.cs");
			return;
		}
		ulong num = 0uL;
		AssetHousehold householdOfCharacter = HouseholdManager.Instance.GetHouseholdOfCharacter(assetCharacter.GUID);
		if (householdOfCharacter != null)
		{
			num = householdOfCharacter.GUID;
		}
		if (num == HouseholdManager.Instance.CurrentHouseholdGUID)
		{
			Logger<UpdateTownAutonomy>.GetLogger()?.LogCharacter(assetCharacter, "Household character, skipping", "UpdateOneCharacter", 48, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateTownAutonomy.cs");
			return;
		}
		if (ParaTime.TotalMinutes < characterData.LastUpdatedTownAutonomy)
		{
			Logger<UpdateTownAutonomy>.GetLogger()?.LogCharacter(assetCharacter, $"Time travel shenanigans occured (LastUpdatedTownAutonomy {characterData.LastUpdatedTownAutonomy} is greater than TotalMinutes {ParaTime.TotalMinutes}, resetting", "UpdateOneCharacter", 54, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateTownAutonomy.cs");
			characterData.LastUpdatedTownAutonomy = 0f;
			characterData.EndOfCurrentTownAutonomyAction = 0f;
		}
		if (ParaTime.TotalMinutes - characterData.LastUpdatedTownAutonomy < autonomySetting.TownAutonomyWaitTime)
		{
			Logger<UpdateTownAutonomy>.GetLogger()?.LogCharacter(assetCharacter, "Checked autonomy " + FormatService.GetElapsedTimeFromMinutes(ParaTime.TotalMinutes - characterData.LastUpdatedTownAutonomy) + " ago, which is less than wait time, skipping", "UpdateOneCharacter", 61, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateTownAutonomy.cs");
			return;
		}
		if (characterData.CurrentTownAutonomyDurationIsWhileLotLoadedAndOpen)
		{
			AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(CharacterManager.Instance.GetLotForCharacter(assetCharacter));
			if (lotByGUID != null)
			{
				LotType lotTypeByGUID = Settings.Get<LotTypes>().GetLotTypeByGUID(lotByGUID.Data.LotTypeGUID);
				if (lotTypeByGUID != null && lotTypeByGUID.IsOpen())
				{
					Logger<UpdateTownAutonomy>.GetLogger()?.LogCharacter(assetCharacter, "In town autonomy until the lot is unloaded or outside of open hours", "UpdateOneCharacter", 73, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateTownAutonomy.cs");
					return;
				}
			}
		}
		if (characterData.CurrentTownAutonomyDurationIsBasedOnRequirement && characterData.RequirementForCurrentTownAutonomyDuration != null)
		{
			AssetLot lotByGUID2 = LotManager.Instance.GetLotByGUID(CharacterManager.Instance.GetLotForCharacter(assetCharacter));
			if (lotByGUID2 == null)
			{
				return;
			}
			if (!ContextEvaluationManager.Instance.Evaluate(characterData.RequirementForCurrentTownAutonomyDuration, new ContextData
			{
				CharacterGUID = assetCharacter.GUID,
				LotGUID = lotByGUID2.GUID
			}))
			{
				CharacterManager.Instance.ResetTownAutonomy(assetCharacter);
			}
		}
		foreach (AssetLot lot in LotManager.Instance.Lots)
		{
			LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(lot.GUID);
			lot.HasLotZone = lotPerimeterZoneObjectByGUID != null;
			if (lot.IsProxyLot && lotPerimeterZoneObjectByGUID != null)
			{
				lot.RealLotGUID = lotPerimeterZoneObjectByGUID.LotGUID;
			}
		}
		List<(ulong ruleGUID, ulong lotGUID, int score)> scoredChoices = new List<(ulong, ulong, int)>();
		bool automaticTrue = false;
		ContextData contextData = new ContextData
		{
			CharacterGUID = assetCharacter.GUID
		};
		CharacterRequirements characterRequirementSetting = Settings.Get<CharacterRequirements>();
		StringBuilder stringBuilder = null;
		if (Settings.Get<Loggers>().LogTownAutonomyUpdates)
		{
			stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Scoring All High Priority Rules");
		}
		TownAutonomyRule[] townAutonomyRules = autonomySetting.TownAutonomyRules;
		foreach (TownAutonomyRule townAutonomyRule in townAutonomyRules)
		{
			if (!townAutonomyRule.Enabled || !townAutonomyRule.MustRunIfNotAlreadyRunning || characterData.CurrentTownAutonomyRule == townAutonomyRule.GUID)
			{
				continue;
			}
			if (characterData.CurrentTownAutonomyRule != 0L)
			{
				TownAutonomyRule townAutonomyRuleByGUID = autonomySetting.GetTownAutonomyRuleByGUID(characterData.CurrentTownAutonomyRule);
				if (townAutonomyRuleByGUID != null && townAutonomyRuleByGUID.MustRunIfNotAlreadyRunning)
				{
					continue;
				}
			}
			foreach (AssetLot lot2 in LotManager.Instance.Lots)
			{
				contextData.LotGUID = lot2.GUID;
				ulong lotTypeGUID = lot2.Data.LotTypeGUID;
				if (!lot2.HasLotZone)
				{
					continue;
				}
				if (lot2.IsProxyLot)
				{
					contextData.LotGUID = lot2.RealLotGUID;
				}
				if (townAutonomyRule.RequiredCalendarEvent == 0L || CalendarEventManager.Instance.HasTicketForLotAndEvent(townAutonomyRule.RequiredCalendarEvent, lot2.GUID))
				{
					var (flag, num2) = AutonomyManager.Instance.GetScoreForOneRuleAndLot(characterData, townAutonomyRule, characterRequirementSetting, contextData, lotTypeGUID, autonomySetting);
					if (num2 > 0 || flag)
					{
						stringBuilder?.AppendLine($"Scoring high priority rule {townAutonomyRule.DisplayName} for lot {lot2.GUID} with a score of {num2} (automatic true = {flag})");
					}
					if (flag)
					{
						automaticTrue = true;
						scoredChoices.Clear();
						scoredChoices.Add((townAutonomyRule.GUID, lot2.GUID, 1000));
						break;
					}
					if (num2 > 0)
					{
						scoredChoices.Add((townAutonomyRule.GUID, lot2.GUID, num2));
					}
				}
			}
		}
		Logger<UpdateTownAutonomy>.GetLogger()?.LogCharacter(assetCharacter, stringBuilder?.ToString(), "UpdateOneCharacter", 160, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateTownAutonomy.cs");
		if (automaticTrue)
		{
			foreach (AssetCharacterDataInteraction item in characterData.CurrentInteractionsInQueue)
			{
				item.State = AssetCharacterDataInteractionState.ToBeCanceled;
			}
		}
		if (!automaticTrue && characterData.CurrentTownAutonomyWalkPath.Count > 0 && characterData.CurrentTownAutonomyRule != 0L)
		{
			Logger<UpdateTownAutonomy>.GetLogger()?.LogCharacter(assetCharacter, "On a walk, skipping", "UpdateOneCharacter", 169, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateTownAutonomy.cs");
			return;
		}
		if (!automaticTrue && ParaTime.TotalMinutes < characterData.EndOfCurrentTownAutonomyAction)
		{
			Logger<UpdateTownAutonomy>.GetLogger()?.LogCharacter(assetCharacter, "Currently performing town autonomy action, skipping", "UpdateOneCharacter", 175, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateTownAutonomy.cs");
			return;
		}
		SocialGroup socialGroup = assetCharacter.SocialGroup;
		if (!automaticTrue && socialGroup != null && socialGroup.CharactersInGroup.Count > 1)
		{
			Logger<UpdateTownAutonomy>.GetLogger()?.LogCharacter(assetCharacter, "In a group, skipping", "UpdateOneCharacter", 182, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateTownAutonomy.cs");
			return;
		}
		if (!ContextEvaluationManager.Instance.Evaluate(characterRequirementSetting.GetCharacterRequirementByGUID(autonomySetting.TownAutonomyBaseRequirement).ContextRequirements, contextData))
		{
			Logger<UpdateTownAutonomy>.GetLogger()?.LogCharacter(assetCharacter, "Does not meet basic requirements for town autonomy, skipping", "UpdateOneCharacter", 188, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateTownAutonomy.cs");
			return;
		}
		if (!automaticTrue)
		{
			if (Settings.Get<Loggers>().LogTownAutonomyUpdates)
			{
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("Scoring All Rules");
			}
			foreach (AssetLot lot3 in LotManager.Instance.Lots)
			{
				contextData.LotGUID = lot3.GUID;
				ulong lotTypeGUID2 = lot3.Data.LotTypeGUID;
				if (!lot3.HasLotZone)
				{
					continue;
				}
				townAutonomyRules = autonomySetting.TownAutonomyRules;
				foreach (TownAutonomyRule townAutonomyRule2 in townAutonomyRules)
				{
					if (townAutonomyRule2.Enabled && townAutonomyRule2.GUID != autonomySetting.TownAutonomyTakeWalkRule && townAutonomyRule2.GUID != autonomySetting.TownAutonomyGoToFakeHomeRule && !townAutonomyRule2.IsReference && (townAutonomyRule2.RequiredCalendarEvent == 0L || CalendarEventManager.Instance.HasTicketForLotAndEvent(townAutonomyRule2.RequiredCalendarEvent, lot3.GUID)))
					{
						var (flag2, num3) = AutonomyManager.Instance.GetScoreForOneRuleAndLot(characterData, townAutonomyRule2, characterRequirementSetting, contextData, lotTypeGUID2, autonomySetting);
						if (num3 > 0 || flag2)
						{
							stringBuilder?.AppendLine($"Scoring rule {townAutonomyRule2.DisplayName} for lot {lot3.GUID} with a score of {num3} (automatic true = {flag2})");
						}
						if (flag2)
						{
							automaticTrue = true;
							scoredChoices.Clear();
							scoredChoices.Add((townAutonomyRule2.GUID, lot3.GUID, 1000));
							break;
						}
						if (num3 > 0)
						{
							scoredChoices.Add((townAutonomyRule2.GUID, lot3.GUID, num3));
						}
					}
				}
				if (automaticTrue)
				{
					break;
				}
			}
			Logger<UpdateTownAutonomy>.GetLogger()?.LogCharacter(assetCharacter, stringBuilder?.ToString(), "UpdateOneCharacter", 238, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateTownAutonomy.cs");
		}
		if (!automaticTrue && autonomySetting.TownAutonomyGoToFakeHomeRule != 0L && SavedGameManager.Instance.CurrentSavedGame.IsTown)
		{
			CheckSpecialRule(autonomySetting.TownAutonomyGoToFakeHomeRule);
		}
		if (!automaticTrue && autonomySetting.TownAutonomyTakeWalkRule != 0L && SavedGameManager.Instance.CurrentSavedGame.IsTown)
		{
			CheckSpecialRule(autonomySetting.TownAutonomyTakeWalkRule);
		}
		characterData.LastUpdatedTownAutonomy = ParaTime.TotalMinutes;
		if (scoredChoices.Count == 0)
		{
			Logger<UpdateTownAutonomy>.GetLogger()?.LogCharacter(assetCharacter, "No good choices, skipping", "UpdateOneCharacter", 270, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateTownAutonomy.cs");
			return;
		}
		scoredChoices.Shuffle();
		scoredChoices.Sort(((ulong ruleGUID, ulong lotGUID, int score) a, (ulong ruleGUID, ulong lotGUID, int score) b) => b.score.CompareTo(a.score));
		List<(ulong, ulong, int)> range = scoredChoices.GetRange(0, Mathf.Min(scoredChoices.Count, autonomySetting.TownAutonomyPickFromTopChoices));
		List<(ulong, ulong)> list = new List<(ulong, ulong)>();
		if (range.Count == 1)
		{
			list.Add((range[0].Item1, range[0].Item2));
		}
		else
		{
			for (int num4 = 0; num4 < range.Count; num4++)
			{
				for (int num5 = 0; num5 < Mathf.Min(1, range[num4].Item3); num5++)
				{
					list.Add((range[num4].Item1, range[num4].Item2));
				}
			}
		}
		(ulong, ulong) tuple3 = list[Random.Range(0, list.Count)];
		TownAutonomyRule townAutonomyRuleByGUID2 = autonomySetting.GetTownAutonomyRuleByGUID(tuple3.Item1);
		Logger<UpdateTownAutonomy>.GetLogger()?.LogCharacter(assetCharacter, $"Rule selected: {townAutonomyRuleByGUID2.DisplayName} in lot {tuple3.Item2}", "UpdateOneCharacter", 293, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateTownAutonomy.cs");
		if (townAutonomyRuleByGUID2.RequiredCalendarEvent != 0L)
		{
			CalendarEventManager.Instance.ClaimTicketForEventAtLot(townAutonomyRuleByGUID2.RequiredCalendarEvent, tuple3.Item2);
		}
		AutonomyManager.Instance.InjectTownAutonomyToCharacter(assetCharacter, tuple3.Item1, tuple3.Item2, num);
		void CheckSpecialRule(ulong ruleGUID)
		{
			TownAutonomyRule townAutonomyRuleByGUID3 = autonomySetting.GetTownAutonomyRuleByGUID(ruleGUID);
			if (townAutonomyRuleByGUID3.Enabled)
			{
				var (flag3, num6) = AutonomyManager.Instance.GetScoreForOneRuleAndLot(characterData, townAutonomyRuleByGUID3, characterRequirementSetting, contextData, 0uL, autonomySetting);
				if (flag3)
				{
					automaticTrue = true;
					scoredChoices.Clear();
					scoredChoices.Add((ruleGUID, 0uL, 1000));
				}
				else if (num6 > 0)
				{
					scoredChoices.Add((ruleGUID, 0uL, num6));
				}
			}
		}
	}
}
