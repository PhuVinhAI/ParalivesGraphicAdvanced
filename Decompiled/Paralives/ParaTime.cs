using Setting;
using UnityEngine;

public class ParaTime
{
	public static float TotalMinutes;

	public static float LastTotalMinutes;

	public static int DateTimeNowTicks = 0;

	public static float DayNightRatio;

	public static float DeltaTime { get; set; }

	public static float DeltaMinute { get; set; }

	public static float TimeMultiplier { get; set; }

	public static float TimeMultiplierWithoutAlterations { get; set; }

	public static float MinutesOfDay => TotalMinutes % 1440f;

	public static int Day => Mathf.FloorToInt(TotalMinutes / 1440f);

	public static int LastDay => Mathf.FloorToInt(LastTotalMinutes / 1440f);

	public static int DayOfWeek => GetDayOfTheWeekIndex(TotalMinutes);

	public static int TimeSpeedIndex { get; set; }

	public static bool IsPausedByPlayer { get; set; }

	public static bool IsPausedByUI { get; set; } = true;

	public static bool IsPaused
	{
		get
		{
			if (!IsPausedByPlayer)
			{
				return IsPausedByUI;
			}
			return true;
		}
	}

	public static float PauseStartTime { get; set; } = 0f;

	public static float PauseTimeDuration { get; set; } = 0f;

	public static string GetFormattedTime()
	{
		return FormatService.GetTimeOfDay(MinutesOfDay, Settings.Get<GeneralOptions>().Hour24Mode);
	}

	public static string GetFormattedTime(float time)
	{
		return FormatService.GetTimeOfDay(time, Settings.Get<GeneralOptions>().Hour24Mode);
	}

	public static int GetTotalDayIndex(float totalMinutes)
	{
		return Mathf.FloorToInt(totalMinutes / 1440f);
	}

	public static int GetTotalWeekIndex(float totalMinutes)
	{
		return Mathf.FloorToInt(GetTotalDayIndex(totalMinutes) / 7);
	}

	public static int GetDayOfTheWeekIndex(float totalMinutes)
	{
		return GetTotalDayIndex(totalMinutes) % 7;
	}

	public static void SetTimeSpeed(int timeSpeedIndex)
	{
		IsPausedByPlayer = false;
		TimeSpeedIndex = timeSpeedIndex;
		Timing timing = Settings.Get<Timing>();
		if (TimeSpeedIndex < timing.TimeSpeeds.Length)
		{
			timing.TimeSpeeds[TimeSpeedIndex].AudioToPlay.Play();
		}
	}

	public static int GetDayOfYear(int totalMinutes)
	{
		Timing timing = Settings.Get<Timing>();
		return GetTotalDayIndex(totalMinutes) % (timing.Months.Length * (timing.NumberOfWeeksInAMonth * 7));
	}

	public static int GetDayOfMonth(int totalMinutes)
	{
		return GetTotalDayIndex(totalMinutes) % (Settings.Get<Timing>().NumberOfWeeksInAMonth * 7) + 1;
	}

	public static int GetMonthIndex(int totalMinutes)
	{
		Timing timing = Settings.Get<Timing>();
		return Mathf.FloorToInt(GetTotalDayIndex(totalMinutes) / (timing.NumberOfWeeksInAMonth * 7));
	}

	public static int GetMonthIndexInCurrentYear(int totalMinutes)
	{
		Timing timing = Settings.Get<Timing>();
		return GetMonthIndex(totalMinutes) % timing.Months.Length;
	}

	public static int GetYear(float totalMinutes)
	{
		Timing timing = Settings.Get<Timing>();
		return timing.StartYear + Mathf.FloorToInt(GetTotalDayIndex(totalMinutes) / (timing.Months.Length * (timing.NumberOfWeeksInAMonth * 7)));
	}
}
