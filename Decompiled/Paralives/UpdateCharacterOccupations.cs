using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateCharacterOccupations : ParaSystemBase
{
	public override void Update()
	{
		if (ParaTime.IsPaused)
		{
			return;
		}
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			if (assetCharacter.Data.IsDeadOrTakenAway || assetCharacter.IsDummy || assetCharacter.DoNotLoadVisual || assetCharacter.Data.Occupations == null || assetCharacter.Data.Occupations.Count == 0)
			{
				continue;
			}
			WantsManager.Instance.RemovePastOccupationWants(assetCharacter);
			if (assetCharacter.Data.OccupationIndexToGoTo == -1)
			{
				OccupationsManager.Instance.SetOccupationToGoTo(assetCharacter);
			}
			else if (!OccupationsManager.Instance.ShouldBeWorkingNow(assetCharacter, assetCharacter.Data.OccupationIndexToGoTo))
			{
				if (assetCharacter.IsInHousehold && assetCharacter.Data.CurrentOccupationIndex == -1)
				{
					OccupationsManager.Instance.IncrementNumberOfStrikes(assetCharacter, assetCharacter.Data.OccupationIndexToGoTo, 1, skippingWork: true);
				}
				assetCharacter.Data.OccupationIndexToGoTo = -1;
			}
			bool flag = assetCharacter.Data.OccupationIndexToGoTo != -1;
			if (assetCharacter.Data.CurrentOccupationIndex != -1 && !flag)
			{
				OccupationsManager.Instance.EndWorkDay(assetCharacter, assetCharacter.Data.CurrentOccupationIndex);
				OccupationsManager.Instance.SetScheduledOccupation(assetCharacter);
			}
			if (assetCharacter.Data.CurrentOccupationIndex != -1)
			{
				MemoryManager.Instance.WriteMemory(assetCharacter, MemoryLogType.IsAtOccupation, new MemoryData
				{
					OccupationGUID = OccupationsManager.Instance.GetOccupationByIndex(assetCharacter, assetCharacter.Data.CurrentOccupationIndex).GUID,
					OccupationIndex = assetCharacter.Data.CurrentOccupationIndex
				});
			}
			if (assetCharacter.Data.CurrentOccupationIndex == -1 && assetCharacter.Data.CurrentlyAffectedOccupationIndex != -1 && ParaTime.TotalMinutes > assetCharacter.Data.TimeLeftCurrentlyAffectedOccupation + 5f)
			{
				assetCharacter.Data.TimeLeftCurrentlyAffectedOccupation = 0f;
				assetCharacter.Data.CurrentlyAffectedOccupationIndex = -1;
			}
			if (assetCharacter.IsInHousehold)
			{
				OccupationsManager.Instance.UpdateJobPerformance(assetCharacter);
			}
			for (int j = 0; j < assetCharacter.Data.Occupations.Count; j++)
			{
				AssetCharacterOccupationData assetCharacterOccupationData = assetCharacter.Data.Occupations[j];
				if (!assetCharacterOccupationData.IsActive)
				{
					continue;
				}
				MemoryManager.Instance.WriteMemory(assetCharacter, MemoryLogType.HasAnyActiveOccupation, new MemoryData
				{
					OccupationIndex = j
				});
				foreach (AssetCharacterOccupationUnlockableData extra in assetCharacterOccupationData.Extras)
				{
					MemoryManager.Instance.WriteMemory(assetCharacter, MemoryLogType.HasOccupationUnlockable, new MemoryData
					{
						OccupationIndex = j,
						OccupationUnlockableGUID = extra.OccupationUnlockable
					});
				}
				if (assetCharacterOccupationData.LastDayUpdated == -1)
				{
					assetCharacterOccupationData.LastDayUpdated = ParaTime.Day;
				}
				else if (assetCharacterOccupationData.LastDayUpdated != ParaTime.Day)
				{
					List<NextSkippedDay> list = new List<NextSkippedDay>();
					foreach (NextSkippedDay nextSkippedDay in assetCharacterOccupationData.NextSkippedDays)
					{
						if (nextSkippedDay.NextDay - 1 >= 0)
						{
							list.Add(new NextSkippedDay
							{
								NextDay = nextSkippedDay.NextDay - 1,
								IsPaid = nextSkippedDay.IsPaid
							});
						}
					}
					assetCharacterOccupationData.NextSkippedDays = list;
					assetCharacterOccupationData.LastDayUpdated = ParaTime.Day;
					assetCharacterOccupationData.HasEndedWorkedDay = false;
					assetCharacter.IsSaveDirty = true;
				}
				bool flag2 = ParaTime.Day == Mathf.FloorToInt(assetCharacterOccupationData.StartTimestamp / 1440f);
				bool flag3 = assetCharacterOccupationData.NextSkippedDays.Count > 0 && assetCharacterOccupationData.NextSkippedDays[0].NextDay == 0;
				bool isPaid = assetCharacterOccupationData.NextSkippedDays.Count > 0 && assetCharacterOccupationData.NextSkippedDays[0].IsPaid;
				if (!flag2 && flag3)
				{
					MemoryManager.Instance.WriteMemory(assetCharacter, MemoryLogType.IsOnVacation, new MemoryData());
				}
				OccupiedHours item = OccupationsManager.Instance.GetScheduleModifiedWithExtras(assetCharacter, j).scheduleHours;
				Occupation occupationByGUID = Settings.Get<Occupations>().GetOccupationByGUID(assetCharacterOccupationData.Occupation);
				if (occupationByGUID != null)
				{
					float num = item.StartTime + item.Duration + occupationByGUID.TravelDuration;
					if (ParaTime.MinutesOfDay >= num && !flag2 && flag3 && !assetCharacterOccupationData.HasEndedWorkedDay)
					{
						OccupationsManager.Instance.EndWorkDay(assetCharacter, j, isVacationDay: true, isPaid);
						assetCharacterOccupationData.HasEndedWorkedDay = true;
					}
				}
			}
		}
	}
}
