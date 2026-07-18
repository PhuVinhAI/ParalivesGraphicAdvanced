using System;
using System.Collections.Generic;
using Setting;

[Serializable]
public class AssetCharacterOccupationData
{
	public ulong Occupation;

	public int Level = 1;

	public float StartTimestamp;

	public float EndTimestamp;

	public ScheduleDaysOfWeek ChosenScheduledDays;

	public OccupiedHours ChosenScheduleHours = new OccupiedHours
	{
		StartTime = 0f,
		Duration = 0f
	};

	public float TimeLastChangedSchedule;

	public StartingSkillLevelForOccupation[] StartingUsefulSkillsLevels;

	public int PendingUpgradeCount;

	public int UpgradesCompletedCount;

	public int CurrentPendingUpgradeLastGeneratedAtCount;

	public List<AssetCharacterOccupationUnlockableData> Extras = new List<AssetCharacterOccupationUnlockableData>();

	public List<ulong> PendingRandomizedUpgrades = new List<ulong>();

	public int JobPerformance;

	public List<float> TimestampsOfStrikes = new List<float>();

	public int NumberOfVacationDaysAvailable;

	public List<NextSkippedDay> NextSkippedDays = new List<NextSkippedDay>();

	public int LastDayUpdated = -1;

	public bool HasEndedWorkedDay;

	public int VacationDaysAccruedIn;

	public bool IsActive => EndTimestamp == 0f;

	public int NumberOfStrikes => TimestampsOfStrikes.Count;
}
