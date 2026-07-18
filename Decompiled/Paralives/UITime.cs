using Paralives.UIAnimations;
using Setting;
using TMPro;
using UnityEngine;

public class UITime : UIWindow
{
	[Header("Time")]
	public TextMeshProUGUI LabelTime;

	public TextMeshProUGUI LabelDate;

	public ParaButton ButtonTimeBoost;

	public ParaToggle TogglePause;

	public UIList UIListSpeedItems;

	public GameObject ImagePausedBorder;

	public Paralives.UIAnimations.AnimationUnit AnimationWhenTimePaused;

	public Paralives.UIAnimations.AnimationUnit AnimationWhenSpecialTimeBoostButtonJustPressed;

	public Paralives.UIAnimations.AnimationUnit AnimationWhenSpecialTimeBoostButtonPressedDown;

	public TooltipOpenerSimple TimeTooltip;

	private int _lastMinute = -1;

	private bool _lastIsSpecialTimeBoostButtonPressed;

	public bool LastIsPaused { get; private set; }

	public int LastTimeSpeed { get; private set; } = -1;

	private void Update()
	{
		if (base.IsVisible && GameLoadingManager.State == State.Game)
		{
			Timing timing = Settings.Get<Timing>();
			int num = (int)ParaTime.MinutesOfDay;
			if (num != _lastMinute)
			{
				LabelTime.text = ParaTime.GetFormattedTime();
				_lastMinute = num;
			}
			LabelDate.text = FormatService.GetDate(ParaTime.TotalMinutes, includeDayAndMonth: false, includeYear: false);
			TimeTooltip.TextToShow = FormatService.GetDate(ParaTime.TotalMinutes, includeDayAndMonth: true, includeYear: true);
			ImagePausedBorder.SetActive(ParaTime.IsPaused);
			TogglePause.IsOn = ParaTime.IsPaused;
			int index = 0;
			TimeSpeed[] timeSpeeds = timing.TimeSpeeds;
			foreach (TimeSpeed timeSpeed in timeSpeeds)
			{
				UIListSpeedItems.GetItemAtIndex<UITimeSpeedItem>(index).Init(this, timeSpeed, index++);
			}
			UIListSpeedItems.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
			timing.GetSpeedAlterationByGUID(timing.AlterationUsedBySpecialTimeSpeedBoostButton).ActivatedByCode = ButtonTimeBoost.IsPressed;
			if (ButtonTimeBoost.IsPressed && !_lastIsSpecialTimeBoostButtonPressed)
			{
				Settings.Get<Audio>().TimeAndCamera.AudioTimeUltraFast.Play();
				AnimationWhenSpecialTimeBoostButtonJustPressed.Play();
			}
			if (ButtonTimeBoost.IsPressed && ParaTime.IsPausedByPlayer)
			{
				ParaTime.IsPausedByPlayer = false;
			}
			bool flag = ParaTime.TimeMultiplier > ParaTime.TimeMultiplierWithoutAlterations;
			if (flag && !AnimationWhenSpecialTimeBoostButtonPressedDown.IsPlaying())
			{
				AnimationWhenSpecialTimeBoostButtonPressedDown.Play();
			}
			else if (!flag && AnimationWhenSpecialTimeBoostButtonPressedDown.IsPlaying())
			{
				AnimationWhenSpecialTimeBoostButtonPressedDown.Stop();
			}
			_lastIsSpecialTimeBoostButtonPressed = ButtonTimeBoost.IsPressed;
			if (ParaTime.IsPaused && !LastIsPaused)
			{
				AnimationWhenTimePaused.Play();
			}
			LastIsPaused = ParaTime.IsPaused;
			LastTimeSpeed = ParaTime.TimeSpeedIndex;
		}
	}

	public void OpenCalendar()
	{
	}
}
