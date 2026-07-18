using Paralives.UIAnimations;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UITimeSpeedItem : UIListItemBase
{
	[Header("References")]
	public Image ImageTimeSpeedIcon;

	public Paralives.UIAnimations.AnimationUnit AnimationWhenSelected;

	public Paralives.UIAnimations.AnimationUnit AnimationWhenTimeSpeedIsAltered;

	public TooltipOpenerSimple TooltipOpener;

	private UITime _uiTime;

	private TimeSpeed _timeSpeed;

	private int _timeSpeedIndex;

	private float _lastSpeedMultiplier = -1f;

	public void Init(UITime uiTime, TimeSpeed timeSpeed, int timeSpeedIndex)
	{
		_uiTime = uiTime;
		_timeSpeed = timeSpeed;
		_timeSpeedIndex = timeSpeedIndex;
		bool flag = (base.IsOn = _timeSpeedIndex == ParaTime.TimeSpeedIndex);
		bool flag3 = flag && ParaTime.TimeMultiplier > ParaTime.TimeMultiplierWithoutAlterations;
		if (flag3 && !AnimationWhenTimeSpeedIsAltered.IsPlaying())
		{
			AnimationWhenTimeSpeedIsAltered.Play();
		}
		else if (!flag3 && AnimationWhenTimeSpeedIsAltered.IsPlaying())
		{
			AnimationWhenTimeSpeedIsAltered.Stop();
		}
		if (timeSpeed.SpeedMultiplier != _lastSpeedMultiplier)
		{
			string text = TranslationManager.Get("/{TimeSpeed" + timeSpeedIndex + "}");
			TooltipOpener.SetTranslationParameters(timeSpeed.SpeedMultiplier.ToString(), text);
			ImageTimeSpeedIcon.sprite = AssetManager.Instance.GetSprite(timeSpeed.IconTexture);
			_lastSpeedMultiplier = timeSpeed.SpeedMultiplier;
		}
		if (ParaTime.TimeSpeedIndex == timeSpeedIndex && _uiTime.LastTimeSpeed != timeSpeedIndex)
		{
			AnimationWhenSelected.Play();
		}
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
		ParaTime.SetTimeSpeed(_timeSpeedIndex);
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateDirectRequest(_timeSpeed.GUID, base.OnF12SearchCompleted);
	}
}
