using Setting;
using UnityEngine;

public class UIOccupationsChangeSchedule : UIWindow
{
	public UIParaDropdown DropdownDays;

	public UIParaDropdown DropdownHours;

	public GameObject ButtonValidate;

	public TranslatedText LabelButtonValidate;

	public TranslatedText ConflictMessage;

	private AssetCharacter _character;

	private UIOccupations _uiOccupations;

	private UIOccupationOffers _uiOccupationOffers;

	private bool _shouldInit;

	private (int indexDays, int indexHours) _defaultDropdownIndexes;

	private int _occupationIndex;

	private Occupation _occupation;

	private AssetCharacterOccupationData _occupationData;

	private ulong _currentCharacterGenderGUID;

	private int _startingRank;

	public void InitFromChangeSchedule(UIOccupations uiOccupations, AssetCharacterOccupationData occupationData, AssetCharacter character)
	{
		_character = character;
		_currentCharacterGenderGUID = PersonalityManager.Instance.GetGenderFromPronouns(_character);
		_uiOccupations = uiOccupations;
		_shouldInit = true;
		_occupationIndex = uiOccupations.SelectedOccupationIndex;
		_occupation = OccupationsManager.Instance.GetOccupationByIndex(character, _occupationIndex);
		_occupationData = occupationData;
	}

	public void InitFromChooseScheduleFirstTime(UIOccupationOffers uiOccupationOffers, AssetCharacter character, Occupation occupation, (int indexDays, int indexHours) defaultDropdownIndexes, int startingRank)
	{
		_character = character;
		_currentCharacterGenderGUID = PersonalityManager.Instance.GetGenderFromPronouns(_character);
		_shouldInit = true;
		_defaultDropdownIndexes = defaultDropdownIndexes;
		_occupationIndex = -1;
		_occupation = occupation;
		_uiOccupationOffers = uiOccupationOffers;
		_startingRank = startingRank;
	}

	public void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		OccupationScheduleType scheduleTypeByGUID = Settings.Get<Occupations>().GetScheduleTypeByGUID(_occupation.Schedule);
		var (list, list2) = OccupationsManager.Instance.GetStringsListsOfSchedule(_character, _occupation, DropdownDays.GetValue(), DropdownHours.GetValue(), _occupationIndex);
		DropdownHours.UpdateOptions(list);
		DropdownDays.UpdateOptions(list2);
		if (_shouldInit)
		{
			if (_occupationIndex == -1)
			{
				DropdownHours.SetValue(_defaultDropdownIndexes.indexHours);
				DropdownDays.SetValue(_defaultDropdownIndexes.indexDays);
			}
			else
			{
				int value = 0;
				for (int i = 0; i < list.Count; i++)
				{
					OccupiedHours occupiedHours = scheduleTypeByGUID.PossibleOccupiedHours[i];
					if (occupiedHours.StartTime == _occupationData.ChosenScheduleHours.StartTime && occupiedHours.Duration == _occupationData.ChosenScheduleHours.Duration)
					{
						value = i;
					}
				}
				DropdownHours.SetValue(value);
				value = 0;
				for (int j = 0; j < list2.Count; j++)
				{
					if (scheduleTypeByGUID.PossibleOccupiedDays[j].Equals(_occupationData.ChosenScheduledDays))
					{
						value = j;
					}
				}
				DropdownDays.SetValue(value);
			}
			_shouldInit = false;
		}
		int[] indexesOfOccupationsConflictingWithGivenSchedule = OccupationsManager.Instance.GetIndexesOfOccupationsConflictingWithGivenSchedule(_character, scheduleTypeByGUID.PossibleOccupiedDays[DropdownDays.GetValue()], scheduleTypeByGUID.PossibleOccupiedHours[DropdownHours.GetValue()], _occupationIndex);
		bool flag = indexesOfOccupationsConflictingWithGivenSchedule.Length != 0;
		ConflictMessage.gameObject.SetActive(flag);
		if (flag)
		{
			Occupation occupationByIndex = OccupationsManager.Instance.GetOccupationByIndex(_character, indexesOfOccupationsConflictingWithGivenSchedule[0]);
			ConflictMessage.SetParameters(TranslationManager.Get("OccupationName_" + occupationByIndex.DisplayName, _currentCharacterGenderGUID));
		}
		ButtonValidate.SetActive(indexesOfOccupationsConflictingWithGivenSchedule.Length == 0);
	}

	public void OnClickChange()
	{
		if (_occupationIndex == -1)
		{
			OccupationScheduleType scheduleTypeByGUID = Settings.Get<Occupations>().GetScheduleTypeByGUID(_occupation.Schedule);
			EnumAndGuid<ScheduleDaysOfWeek> enumAndGuid = scheduleTypeByGUID.PossibleOccupiedDays[DropdownDays.GetValue()];
			OccupiedHours selectedWorkHours = scheduleTypeByGUID.PossibleOccupiedHours[DropdownHours.GetValue()];
			OccupationsManager.Instance.EnrollToOccupation(_character, _occupation.GUID, enumAndGuid, selectedWorkHours, _startingRank);
			if (_uiOccupationOffers != null)
			{
				_uiOccupationOffers.Hide();
			}
		}
		else
		{
			Occupations occupations = Settings.Get<Occupations>();
			AssetCharacterOccupationData assetCharacterOccupationData = _character.Data.Occupations[_occupationIndex];
			Occupation occupationByGUID = occupations.GetOccupationByGUID(assetCharacterOccupationData.Occupation);
			OccupationScheduleType scheduleTypeByGUID2 = occupations.GetScheduleTypeByGUID(occupationByGUID.Schedule);
			_character.Data.Occupations[_occupationIndex].ChosenScheduledDays = scheduleTypeByGUID2.PossibleOccupiedDays[DropdownDays.GetValue()];
			_character.Data.Occupations[_occupationIndex].ChosenScheduleHours = scheduleTypeByGUID2.PossibleOccupiedHours[DropdownHours.GetValue()];
			_character.Data.Occupations[_occupationIndex].TimeLastChangedSchedule = ParaTime.TotalMinutes;
			_character.IsSaveDirty = true;
			if (_uiOccupations != null)
			{
				_uiOccupations.PanelUpgradeSelection.Hide();
			}
		}
		Hide();
	}

	public void OnClickQuit()
	{
		Hide();
	}

	public override void Back()
	{
		Hide();
	}

	public void OnDropdownClicked()
	{
		Settings.Get<Audio>().LiveMode.AudioInteractionMenuSubmenuOpen.Play();
	}
}
