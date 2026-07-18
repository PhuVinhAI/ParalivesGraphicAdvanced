using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UICredits : UIWindow
{
	[Header("References")]
	public UIList UIList;

	public ScrollRect ScrollRect;

	public RectTransform ContentRectTransform;

	private float _currentScrollProgressInPixels;

	private bool _isPaused;

	private int _timeSpeedIndex;

	protected override void OnShow()
	{
		_currentScrollProgressInPixels = 0f;
		Credit[] allCredits = Settings.Get<Credits>().AllCredits;
		foreach (Credit credit in allCredits)
		{
			if (credit.Type == CreditType.NamesFromTextFileLoadPerLine)
			{
				AssetText assetText = (AssetText)AssetManager.Instance.GetAsset(credit.TextFile);
				string[] array = assetText.Text.Split('\n');
				for (int j = 0; j < array.Length; j += credit.NumberOfLinesPerUIItem)
				{
					UIList.CreateItem<UICreditsItem>().Init(credit, array, j);
				}
				assetText.Unload();
			}
			else
			{
				UIList.CreateItem<UICreditsItem>().Init(credit);
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(ContentRectTransform);
	}

	private void Update()
	{
		if (base.IsVisible)
		{
			Credits credits = Settings.Get<Credits>();
			Timing timing = Settings.Get<Timing>();
			if (!_isPaused)
			{
				_currentScrollProgressInPixels += Time.unscaledDeltaTime * credits.ScrollSpeedInPixelsPerSecond * timing.TimeSpeeds[_timeSpeedIndex].SpeedMultiplierWhenScrollingCredits;
				ScrollRect.verticalNormalizedPosition = Mathf.Clamp(1f - _currentScrollProgressInPixels / ContentRectTransform.sizeDelta.y, 0f, 1f);
				ScrollRect.horizontalNormalizedPosition = 0f;
			}
			HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(0);
			if (hybridPlayer.ButtonPauseTime.Down)
			{
				TogglePaused();
			}
			else if (hybridPlayer.ButtonTimeSpeed0.Down)
			{
				SetTimeSpeed(0);
			}
			else if (hybridPlayer.ButtonTimeSpeed1.Down)
			{
				SetTimeSpeed(1);
			}
			else if (hybridPlayer.ButtonTimeSpeed2.Down)
			{
				SetTimeSpeed(2);
			}
		}
		void SetTimeSpeed(int timeSpeedIndex)
		{
			_timeSpeedIndex = timeSpeedIndex;
			_isPaused = false;
			Timing timing2 = Settings.Get<Timing>();
			if (_timeSpeedIndex < timing2.TimeSpeeds.Length)
			{
				timing2.TimeSpeeds[_timeSpeedIndex].AudioToPlay.Play();
			}
		}
		void TogglePaused()
		{
			_isPaused = !_isPaused;
			if (_isPaused)
			{
				Settings.Get<Audio>().TimeAndCamera.AudioTimePause.Play();
			}
			else
			{
				Settings.Get<Audio>().TimeAndCamera.AudioTimePlay.Play();
			}
		}
	}

	public override void Back()
	{
		Hide();
	}

	protected override void OnHidden()
	{
		UIList.DestroyAllItems();
	}
}
