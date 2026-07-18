using System;
using GameSettings;
using Setting;
using UnityEngine;

public class AdvanceTime : ParaSystemBase
{
	public override void Update()
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			return;
		}
		Timing timing = Settings.Get<Timing>();
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		ParaTime.DateTimeNowTicks = (int)DateTime.Now.Ticks;
		float num = 0f;
		if (ParaTime.PauseTimeDuration != 0f)
		{
			num = ParaTime.PauseTimeDuration;
			ParaTime.PauseTimeDuration = 0f;
		}
		unscaledDeltaTime -= num;
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(0);
		ParaTime.IsPausedByUI = hybridPlayer.UIManager.HasWindowForcingTimePause() || hybridPlayer.Player.HasPauseOverride();
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		float timeMultiplierWithoutAlterations = 0f;
		if (!ParaTime.IsPaused)
		{
			TimeSpeed timeSpeed = timing.TimeSpeeds[ParaTime.TimeSpeedIndex];
			timeMultiplierWithoutAlterations = timeSpeed.SpeedMultiplier;
			num4 = timeSpeed.SpeedMultiplier;
			TimeSpeedAlteration[] timeSpeedAlterations = timing.TimeSpeedAlterations;
			foreach (TimeSpeedAlteration timeSpeedAlteration in timeSpeedAlterations)
			{
				bool flag = false;
				UlongAndGuid[] affectedTimeSpeeds = timeSpeedAlteration.AffectedTimeSpeeds;
				for (int j = 0; j < affectedTimeSpeeds.Length; j++)
				{
					if (affectedTimeSpeeds[j] == timeSpeed.GUID)
					{
						flag = true;
					}
				}
				if (!flag || (timeSpeedAlteration.RequiresToBeActivatedByCode && !timeSpeedAlteration.ActivatedByCode))
				{
					continue;
				}
				bool flag2 = true;
				if (timeSpeedAlteration.Requirements != null)
				{
					ContextData data = default(ContextData);
					for (int k = 0; k < timeSpeedAlteration.Requirements.Length; k++)
					{
						if (!ContextEvaluationManager.Instance.Evaluate(timeSpeedAlteration.Requirements[k], data))
						{
							flag2 = false;
							break;
						}
					}
				}
				if (flag2)
				{
					if (timeSpeedAlteration.AlterationType == TimeSpeedAlterationTypes.Override)
					{
						num4 = timeSpeedAlteration.Value;
					}
					else if (timeSpeedAlteration.AlterationType == TimeSpeedAlterationTypes.Add)
					{
						num4 += timeSpeedAlteration.Value;
					}
					else if (timeSpeedAlteration.AlterationType == TimeSpeedAlterationTypes.Remove)
					{
						num4 -= timeSpeedAlteration.Value;
					}
					else if (timeSpeedAlteration.AlterationType == TimeSpeedAlterationTypes.Multiply)
					{
						num4 *= timeSpeedAlteration.Value;
					}
				}
			}
			num2 = unscaledDeltaTime * num4;
			num3 = num2 * Mathf.Max(0.01666f, StorytellerManager.Instance.CurrentStoryteller.MinutesPerRealLifeSeconds);
			ParaTime.LastTotalMinutes = ParaTime.TotalMinutes;
		}
		if (!hybridPlayer.Player.IsInIntro)
		{
			ParaTime.DeltaTime = num2;
			ParaTime.DeltaMinute = num3;
			ParaTime.TotalMinutes += num3;
			ParaTime.TimeMultiplier = num4;
			ParaTime.TimeMultiplierWithoutAlterations = timeMultiplierWithoutAlterations;
		}
		Time.timeScale = num4;
		if (StoryboardManager.Instance.IsCurrentlyPlayingStoryboards)
		{
			Time.timeScale = StoryboardManager.Instance.CurrentlyPlayingStoryboardTimeSpeed;
		}
		UpdateStats(Settings.Instance.Stats);
		if (HouseholdManager.Instance.HasCurrentHousehold)
		{
			AssetSavedGameStats assetSavedGameStats = SavedGameManager.Instance.CurrentSavedGame.AssetSavedGameStats;
			UpdateStats(assetSavedGameStats.Data);
			assetSavedGameStats.IsSaveDirty = true;
			AssetSavedGameStats stats = HouseholdManager.Instance.CurrentHousehold.Stats;
			UpdateStats(stats.Data);
			stats.IsSaveDirty = true;
		}
		GeneralOptions generalOptions = Settings.Get<GeneralOptions>();
		if (generalOptions.EnableAutoSave && !SavedGameManager.Instance.CurrentSavedGame.DoNotAutoSave && GameSavingManager.Instance.PendingRequestCount + GameSavingManager.Instance.RunningRequestCount == 0)
		{
			AutoSaves autoSaves = Settings.Get<AutoSaves>();
			float interval = autoSaves.GetInterval(generalOptions.AutosaveFrequency);
			SavedGameManager.Instance.AutoSaveTimer += Time.unscaledDeltaTime;
			if (autoSaves.PrintAutoSaveTimer)
			{
				Debug.Log("Autosave timer: " + SavedGameManager.Instance.AutoSaveTimer + "/" + interval);
			}
			if (SavedGameManager.Instance.AutoSaveTimer >= interval)
			{
				if (hybridPlayer.Player.CanSave() == Player.SaveStatus.CanSave)
				{
					GameSavingManager.Instance.CreateRequest(fromAutoSave: true, isCopyingSaveAsDefaultTown: false);
				}
				else
				{
					SavedGameManager.Instance.AutoSaveTimer -= 60f;
				}
			}
		}
		else
		{
			SavedGameManager.Instance.AutoSaveTimer = 0f;
		}
		Shader.SetGlobalFloat("_UnscaledTime", Time.unscaledTime);
	}

	private void UpdateStats(Stats stats)
	{
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		stats.SecondsPlayedTotal += unscaledDeltaTime;
		switch (PlayerManager.Instance.Players[0].State)
		{
		case GameStates.CharacterCreator:
			stats.SecondsPlayedCharacterCreator += unscaledDeltaTime;
			break;
		case GameStates.LiveMode:
			stats.SecondsPlayedCharacterLive += unscaledDeltaTime;
			break;
		default:
			stats.SecondsPlayedCharacterBuild += unscaledDeltaTime;
			break;
		}
	}
}
