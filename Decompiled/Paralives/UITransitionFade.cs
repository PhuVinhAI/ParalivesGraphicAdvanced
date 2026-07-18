using System;
using UnityEngine;

public class UITransitionFade : UIWindow
{
	public CanvasGroup CanvasGroup;

	public float FadeInDuration;

	public float FadeOutDuration;

	public float StayDuration;

	private bool _toBlack = true;

	private float _timer;

	private float _frameCountToSkip;

	private float _stayTimer;

	public Action ActionFadedIn { get; set; }

	public Action ActionFadedOut { get; set; }

	public override void Show()
	{
		_toBlack = true;
		_timer = 0f;
		_frameCountToSkip = 0f;
		base.Show();
	}

	private void Update()
	{
		if (_toBlack && _timer > FadeInDuration)
		{
			_timer = 0f;
			_toBlack = false;
			_stayTimer = StayDuration;
			_frameCountToSkip = 4f;
			DoActionFadeIn();
		}
		else if (!_toBlack && _timer > FadeOutDuration && base.IsVisible)
		{
			StayDuration = 0f;
			DoActionFadeOut();
			Hide();
			PauseTimeWhenShown = false;
		}
		if (_frameCountToSkip > 0f)
		{
			_frameCountToSkip -= 1f;
		}
		else if (_stayTimer > 0f)
		{
			_stayTimer -= Time.unscaledDeltaTime;
		}
		else
		{
			_timer += Time.unscaledDeltaTime;
		}
		float alpha = (_toBlack ? (_timer / FadeInDuration) : (1f - _timer / FadeOutDuration));
		CanvasGroup.alpha = alpha;
	}

	protected override void LateUpdate()
	{
		base.LateUpdate();
		if (base.IsVisible)
		{
			base.transform.SetAsLastSibling();
		}
	}

	private void DoActionFadeIn()
	{
		ActionFadedIn?.Invoke();
		ActionFadedIn = null;
	}

	private void DoActionFadeOut()
	{
		ActionFadedOut?.Invoke();
		ActionFadedOut = null;
	}
}
