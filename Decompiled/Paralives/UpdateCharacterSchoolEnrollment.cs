using System.Collections.Generic;
using Setting;

public class UpdateCharacterSchoolEnrollment : ParaSystemBase
{
	public override void Update()
	{
		Player player = PlayerManager.Instance.HybridPlayer1.Player;
		if (ParaTime.IsPaused || player.IsInIntro || player.State == GameStates.CharacterCreator)
		{
			return;
		}
		Occupations occupations = Settings.Get<Occupations>();
		if (occupations.SchoolIsMandatoryForLifestages == null)
		{
			return;
		}
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			if (assetCharacter.Data.IsDeadOrTakenAway || assetCharacter.IsDummy || assetCharacter.DoNotLoadVisual)
			{
				continue;
			}
			LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(assetCharacter);
			UlongAndGuid[] schoolIsMandatoryForLifestages = occupations.SchoolIsMandatoryForLifestages;
			foreach (UlongAndGuid ulongAndGuid in schoolIsMandatoryForLifestages)
			{
				if (currentLifeStageOfCharacter.GUID != ulongAndGuid)
				{
					continue;
				}
				bool flag = false;
				foreach (AssetCharacterOccupationData occupation in assetCharacter.Data.Occupations)
				{
					Occupation occupationByGUID = occupations.GetOccupationByGUID(occupation.Occupation);
					if (occupationByGUID != null && occupationByGUID.Type != SchoolJobTypes.Job && occupationByGUID.AppropriateLifestages.Contains(ulongAndGuid) && occupation.IsActive)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					Occupation defaultSchoolForLifeStage = occupations.GetDefaultSchoolForLifeStage(ulongAndGuid);
					OccupationsManager.Instance.EnrollToOccupation(assetCharacter, defaultSchoolForLifeStage.GUID);
				}
			}
			List<int> list = new List<int>();
			int num = -1;
			foreach (AssetCharacterOccupationData occupation2 in assetCharacter.Data.Occupations)
			{
				num++;
				Occupation occupationByGUID2 = occupations.GetOccupationByGUID(occupation2.Occupation);
				if (occupationByGUID2 == null || !occupation2.IsActive || OccupationsManager.Instance.ShouldBeWorkingNow(assetCharacter, num) || occupationByGUID2.Type == SchoolJobTypes.Job)
				{
					continue;
				}
				bool flag2 = true;
				schoolIsMandatoryForLifestages = occupationByGUID2.AppropriateLifestages;
				for (int j = 0; j < schoolIsMandatoryForLifestages.Length; j++)
				{
					if (schoolIsMandatoryForLifestages[j] == currentLifeStageOfCharacter.GUID)
					{
						flag2 = false;
						break;
					}
				}
				if (flag2)
				{
					list.Add(num);
				}
			}
			foreach (int item in list)
			{
				OccupationsManager.Instance.UnenrollToOccupation(assetCharacter, item);
			}
		}
	}
}
