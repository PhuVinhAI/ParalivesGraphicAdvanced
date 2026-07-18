using Setting;
using UnityEngine;

public class UIUpcomingEventsItem : UIListItemBase
{
	public CharacterThumbnail CharacterThumbnail;

	public TranslatedText Label;

	public TranslatedText LabelGoToWork;

	public GameObject TextObject;

	public GameObject ButtonObject;

	private SchoolJobTypes _type;

	private bool _isRabbithole;

	private AssetCharacter _character;

	public void RefreshDaycare(AssetCharacter character)
	{
		CharacterThumbnail.InitCharacter(character);
		ButtonObject.SetActive(value: false);
		Label.SetParameters(character.Data.FullName);
		Label.Key = "UIUpcomingEvents_AtDaycare";
	}

	public void Refresh(AssetCharacter character, float minutesUntilStart, float endTime, SchoolJobTypes type, bool isAlreadyAtWork, bool isRabbithole)
	{
		_type = type;
		_isRabbithole = isRabbithole;
		_character = character;
		CharacterThumbnail.InitCharacter(character);
		if (minutesUntilStart < 0f)
		{
			string elapsedTimeFromMinutes = FormatService.GetElapsedTimeFromMinutes(endTime - ParaTime.MinutesOfDay);
			Label.SetParameters(character.Data.FullName, elapsedTimeFromMinutes ?? "");
			Label.Key = ((type == SchoolJobTypes.Job) ? "UIUpcomingEvents_CharacterWorkStarted" : "UIUpcomingEvents_CharacterSchoolStarted");
		}
		else
		{
			string elapsedTimeFromMinutes2 = FormatService.GetElapsedTimeFromMinutes(minutesUntilStart);
			Label.SetParameters(character.Data.FullName, elapsedTimeFromMinutes2 ?? "");
			Label.Key = ((type == SchoolJobTypes.Job) ? "UIUpcomingEvents_CharacterWorksIn" : "UIUpcomingEvents_CharacterGoesToSchoolIn");
		}
		bool flag = minutesUntilStart < 0f && !isAlreadyAtWork;
		TextObject.SetActive(!flag);
		LabelGoToWork.Key = ((_type == SchoolJobTypes.Job) ? "UIUpcomingEvents_GoToWork" : "UIUpcomingEvents_GoToSchool");
		ButtonObject.SetActive(flag);
	}

	public void OnClickGoToWork()
	{
		Occupations occupations = Settings.Get<Occupations>();
		ulong num = ((_type != SchoolJobTypes.Job) ? occupations.GoToSchoolRabbitholeInteraction : (_isRabbithole ? occupations.GoToWorkRabbitholeInteraction : occupations.GoToWorkActiveInteraction));
		foreach (AssetCharacterDataInteraction item in _character.Data.CurrentInteractionsInQueue)
		{
			if (item.InteractionSettingGUID == num)
			{
				return;
			}
		}
		InteractionToInject interactionToInject = new InteractionToInject
		{
			InjectedInteraction = num,
			Priority = InjectionPriority.AfterCurrentActionOrCancelCurrentActionIfCancellable,
			TargetPosition = TargetPositionOfInjectedInteraction.OccupationToGoTo
		};
		InteractionManager.Instance.InjectInteraction(_character, interactionToInject, null, isIdleAutonomous: false, isForcedAutonomous: false, 0uL, 0uL);
	}
}
