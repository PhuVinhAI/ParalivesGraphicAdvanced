using System;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UISuccessChanceWheel : UIWindow
{
	[Header("References")]
	public RectTransform RectTransformUIWindow;

	public RectTransform SuccessChanceFilling;

	public Image ImageSuccessChanceFilling;

	public RectTransform Cursor;

	public RectTransformPlacement RectTransformPlacement;

	public UIContainer PanelTextualResults;

	public TranslatedText LabelTextualResults;

	[Header("SmallStakes")]
	public float SmallStakeAnimationDuration;

	public float SmallStakeNumberOfSpins;

	public AnimationCurve SmallStakeCursorSpeedCurve;

	public float SmallStakeResultDisplayDuration;

	public Vector2 SmallStakeUIWindowSize;

	[Header("BigStakes")]
	public float BigStakeAnimationDuration;

	public float BigStakeNumberOfSpins;

	public AnimationCurve BigStakeCursorSpeedCurve;

	public float BigStakeResultDisplayDuration;

	public Vector2 BigStakeStakeUIWindowSize;

	private bool _isSuccess;

	private bool _areStakesBig;

	private float _rolledValue;

	private float _neededValue;

	private float _timer;

	private bool _playedSuccessOrFailAudio;

	private Action _callbackOnFinish;

	public void Show(RectTransform sourceRectTransform, float rolledValue, float neededValue, bool AreStakesBig, Action callbackOnFinish)
	{
		_isSuccess = rolledValue <= neededValue;
		_rolledValue = rolledValue;
		_neededValue = neededValue;
		_areStakesBig = AreStakesBig;
		ImageSuccessChanceFilling.fillAmount = neededValue;
		SuccessChanceFilling.localEulerAngles = new Vector3(0f, 0f, neededValue * 360f * 0.5f);
		LabelTextualResults.Key = (_isSuccess ? "UIResultItem_Success" : "UIResultItem_Failure");
		_timer = 0f;
		_playedSuccessOrFailAudio = false;
		_callbackOnFinish = callbackOnFinish;
		if (AreStakesBig)
		{
			Settings.Get<Audio>().LiveMode.AudioTogetherCardsWheelSpinBig.Play();
		}
		else
		{
			Settings.Get<Audio>().LiveMode.AudioTogetherCardsWheelSpinSmall.Play();
		}
		RectTransformUIWindow.sizeDelta = (_areStakesBig ? BigStakeStakeUIWindowSize : SmallStakeUIWindowSize);
		RectTransformPlacement.Place(sourceRectTransform);
		base.Show();
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		float num = (_areStakesBig ? BigStakeAnimationDuration : SmallStakeAnimationDuration);
		float num2 = (_areStakesBig ? BigStakeNumberOfSpins : SmallStakeNumberOfSpins);
		AnimationCurve obj = (_areStakesBig ? BigStakeCursorSpeedCurve : SmallStakeCursorSpeedCurve);
		float num3 = (_areStakesBig ? BigStakeResultDisplayDuration : SmallStakeResultDisplayDuration);
		_timer += Time.unscaledDeltaTime;
		float time = Mathf.Clamp(_timer / num, 0f, 1f);
		float num4 = obj.Evaluate(time) * num2 * 360f;
		float num5 = _neededValue * 360f * 0.5f - _rolledValue * 360f;
		Cursor.localEulerAngles = new Vector3(0f, 0f, num5 + num4);
		PanelTextualResults.IsVisible = _timer >= num;
		if (_timer >= num && !_playedSuccessOrFailAudio)
		{
			_playedSuccessOrFailAudio = true;
			if (_isSuccess)
			{
				Settings.Get<Audio>().LiveMode.AudioTogetherCardsWheelSuccess.Play();
			}
			else
			{
				Settings.Get<Audio>().LiveMode.AudioTogetherCardsWheelFail.Play();
			}
		}
		if (_timer >= num + num3)
		{
			Hide();
			_callbackOnFinish?.Invoke();
		}
	}
}
