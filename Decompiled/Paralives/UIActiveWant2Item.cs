using Paralives.UIAnimations;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIActiveWant2Item : UIListItemBase
{
	[Header("Containers")]
	public GameObject HasWant;

	public GameObject HasNoWant;

	[Header("Want References")]
	public ParaToggle PinButton;

	public GameObject DeleteButton;

	public TooltipOpenerSimple Tooltip;

	public Image WantIcon;

	public GameObject FreeIcon;

	public SmallCharacterThumbnailList CharacterList;

	[Header("Progress")]
	public GameObject ProgressBar;

	public Image ProgressFill;

	[Header("Time Limit")]
	public GameObject TimeLimitBar;

	public Image TimeLimitFill;

	[Header("Animations")]
	public Paralives.UIAnimations.AnimationUnit AppearAnimation;

	public Paralives.UIAnimations.AnimationUnit CompletedAnimation;

	public Paralives.UIAnimations.AnimationUnit FailedAnimation;

	public Paralives.UIAnimations.AnimationUnit CancelAnimation;

	private Want _wantData;

	private AssetCharacterWantData _want;

	private AssetCharacter _character;

	public void Init(AssetCharacterWantData want, Want wantData, AssetCharacter character)
	{
		HasWant.SetActive(want != null);
		HasNoWant.SetActive(want == null);
		if (want == null)
		{
			_want = null;
			Tooltip.TranslationKeyOfTextToShow = "UIWants_EmptySlot";
			return;
		}
		Wants wants = Settings.Get<Wants>();
		if (wantData.Icon != 0L)
		{
			WantIcon.sprite = AssetManager.Instance.GetSprite(wantData.Icon);
		}
		else
		{
			WantIcon.sprite = AssetManager.Instance.GetSprite(wants.DefaultWantIcon);
		}
		WantIcon.color = wants.ActiveWantIconColor;
		_want = want;
		_character = character;
		_wantData = wantData;
		Update();
	}

	private void Update()
	{
		if (_want == null)
		{
			Tooltip.TranslationKeyOfTextToShow = "UIWants_EmptySlot";
			return;
		}
		if (_want.Status == AssetCharacterWantStatus.Active)
		{
			CompletedAnimation.Stop();
			FailedAnimation.Stop();
			CancelAnimation.Stop();
		}
		if (_want.Status == AssetCharacterWantStatus.Active && !_want.HasPlayedAppearAnimation && ParaTime.TotalMinutes - _want.Timestamp < 1f && !FailedAnimation.IsPlaying())
		{
			AppearAnimation.Play();
			_want.HasPlayedAppearAnimation = true;
		}
		else if (_want.Status == AssetCharacterWantStatus.Cancelled && !CancelAnimation.IsPlaying())
		{
			CancelAnimation.Play();
		}
		else if (_want.Status == AssetCharacterWantStatus.Completed && !CompletedAnimation.IsPlaying())
		{
			CompletedAnimation.Play();
			if (!PersonalityManager.Instance.CharacterReachedMaxPersonalityLevel(_character))
			{
				UI.Get<UIFlyingRewards>(0).SpawnWantReward(base.transform.position);
			}
		}
		else if (_want.Status == AssetCharacterWantStatus.Failed && !FailedAnimation.IsPlaying())
		{
			FailedAnimation.Play();
		}
		PinButton.gameObject.SetActive(base.IsMouseHovered || _want.IsPinned);
		PinButton.SetIsOnNoCallback(_want.IsPinned);
		DeleteButton.SetActive(base.IsMouseHovered);
		FreeIcon.SetActive(_want.DoesNotCount);
		ProgressBar.SetActive(_want.Goal > 1f);
		ProgressFill.fillAmount = _want.Progress;
		bool flag = false;
		float fillAmount = 0f;
		float num = 0f;
		if (_wantData.CanBeFailed && _wantData.FailRequirement.Type == ContextRequirementType.TimeSince)
		{
			flag = true;
			num = _wantData.FailRequirement.MinutesValue - (ParaTime.TotalMinutes - _want.Timestamp);
			fillAmount = num / _wantData.FailRequirement.MinutesValue;
		}
		TimeLimitBar.SetActive(flag);
		TimeLimitFill.fillAmount = fillAmount;
		string text = WantsManager.Instance.GetWantFullName(_wantData, _want);
		if (_want.DoesNotCount)
		{
			text = text + "\n\n" + TranslationManager.Get("ThisWantDoesNotCountInTheMaximum");
		}
		if (flag)
		{
			text = text + "\n\n" + TranslationManager.Get("TimeLeftToCompleteWant") + " " + FormatService.GetElapsedTimeFromMinutes(num);
		}
		Tooltip.TranslationKeyOfTextToShow = string.Empty;
		Tooltip.TextToShow = text;
		CharacterList.UpdateCharacter(_want.CharacterTargetGUID);
	}

	public void PinWant()
	{
		if (_want.IsPinned)
		{
			Settings.Get<Audio>().LiveMode.AudioWantUnpin.Play();
		}
		else
		{
			Settings.Get<Audio>().LiveMode.AudioWantPin.Play();
		}
		WantsManager.Instance.TogglePinWant(_character, _want.WantGUID);
	}

	public void DeleteWant()
	{
		WantsManager.Instance.DeleteWant(_character, _want);
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateRequest(_want.WantGUID, "Want");
	}
}
