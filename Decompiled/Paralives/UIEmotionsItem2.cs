using System.Collections.Generic;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIEmotionsItem2 : UIListItemBase
{
	[Header("References")]
	public RectTransform Rect;

	public Transform EmotionTransform;

	public Image Background;

	public GameObject EmotionSpriteObject;

	public Image EmotionSprite;

	public TranslatedText Label;

	public TextMeshProUGUI ValueLabel;

	public CanvasGroup CanvasGroup;

	[Header("Tooltips")]
	public TooltipOpenerNumericBreakdown BreakdownTooltip;

	public TooltipOpenerSimple SimpleTooltip;

	[Header("Wants")]
	public GameObject WantsAvailableNotification;

	public GameObject PickAReactionObject;

	private Emotion _emotion;

	private StatusEffect _statusEffect;

	private UIEmotions2 _ui;

	private (float, string)[] _effectsAndReasons;

	private int _value;

	private List<AssetCharacterOfferedWant> _wantsOffered;

	private AssetCharacter _character;

	public void InitEmotion(UIEmotions2 ui, (float, string)[] effectsAndReasons, Emotion emotion, int value, bool main, bool greyedOut, List<AssetCharacterOfferedWant> wantsOffered, AssetCharacter character)
	{
		SimpleTooltip.enabled = false;
		BreakdownTooltip.enabled = true;
		_character = character;
		_wantsOffered = wantsOffered;
		_statusEffect = null;
		_value = value;
		_ui = ui;
		_effectsAndReasons = effectsAndReasons;
		Emotions emotions = Settings.Get<Emotions>();
		bool num = _emotion == null || emotion.GUID != _emotion.GUID;
		_emotion = emotion;
		if (num)
		{
			EmotionTransform.localEulerAngles = new Vector3(0f, 0f, Random.Range(emotions.RandomEmotionAngleRange.x, emotions.RandomEmotionAngleRange.y));
			EmotionSprite.sprite = AssetManager.Instance.GetSprite(emotion.Icon);
		}
		Label.Key = "Emotion_" + emotion.DisplayName;
		if (greyedOut)
		{
			Background.color = Color.grey;
		}
		else if (emotion.OverridesBackgroundColor)
		{
			Background.color = emotion.BackgroundColor;
		}
		else
		{
			Background.color = (emotion.IsPositiveEmotion ? emotions.PositiveEmotionColor : emotions.NegativeEmotionColor);
		}
		Rect.sizeDelta = (main ? new Vector2(128f, 156f) : new Vector2(84f, 100f));
		ValueLabel.text = value.ToString();
		WantsAvailableNotification.SetActive(_wantsOffered.Count > 0);
		Update();
	}

	public void InitStatusEffect(UIEmotions2 ui, string tooltipText, StatusEffect statusEffect, bool greyedOut, bool main = false)
	{
		SimpleTooltip.enabled = true;
		BreakdownTooltip.enabled = false;
		_character = null;
		if (_wantsOffered != null)
		{
			_wantsOffered.Clear();
		}
		_emotion = null;
		_ui = ui;
		Emotions emotions = Settings.Get<Emotions>();
		bool num = _statusEffect == null || statusEffect.GUID != _statusEffect.GUID;
		_statusEffect = statusEffect;
		if (num)
		{
			EmotionTransform.localEulerAngles = new Vector3(0f, 0f, Random.Range(emotions.RandomEmotionAngleRange.x, emotions.RandomEmotionAngleRange.y));
			EmotionSprite.sprite = AssetManager.Instance.GetSprite(statusEffect.Icon);
		}
		Label.Key = "StatusEffect_" + statusEffect.DisplayName;
		SimpleTooltip.TextToShow = tooltipText;
		SimpleTooltip.RefreshTooltip();
		if (greyedOut)
		{
			Background.color = Color.grey;
		}
		else if (statusEffect.EmotionDisplay == EmotionDisplays.HasCustomBackground)
		{
			Background.color = statusEffect.BackgroundColor;
		}
		else
		{
			Background.color = ((statusEffect.EmotionDisplay == EmotionDisplays.DisplayedAsPositiveEmotion) ? emotions.PositiveEmotionColor : emotions.NegativeEmotionColor);
		}
		Rect.sizeDelta = (main ? new Vector2(128f, 156f) : new Vector2(84f, 100f));
		ValueLabel.text = "";
		WantsAvailableNotification.SetActive(value: false);
	}

	protected override void OnClick()
	{
		if (WantsAvailableNotification.activeInHierarchy)
		{
			EmotionsTutorialManager.Instance.StopTutorial();
			UI.Get<UIOfferedWants>(0).Init(Rect, _wantsOffered, _character);
		}
	}

	public override void OnF12SearchReferences()
	{
		if (_emotion != null)
		{
			SettingSearchManager.Instance.CreateRequest(_emotion.GUID, "Emotion");
		}
		if (_statusEffect != null)
		{
			SettingSearchManager.Instance.CreateRequest(_statusEffect.GUID, "Status Effect");
		}
	}

	protected override void OnHoverGained()
	{
		if (WantsAvailableNotification.activeInHierarchy)
		{
			PickAReactionObject.SetActive(value: true);
		}
		_ui.HoverCards(isHovered: true);
	}

	protected override void OnHoverLost()
	{
		PickAReactionObject.SetActive(value: false);
		_ui.HoverCards(isHovered: false);
	}

	private void Update()
	{
		if (!BreakdownTooltip.IsTooltipVisible || _emotion == null)
		{
			return;
		}
		UITooltipNumericBreakdown uITooltipNumericBreakdown = BreakdownTooltip.UITooltipNumericBreakdown;
		uITooltipNumericBreakdown.RefreshHeader($"{_value}", UITooltipNumericBreakdownColorThemeType.Blue);
		uITooltipNumericBreakdown.TranslatedTextTitle.Key = "Emotion_" + _emotion.DisplayName;
		int index = 0;
		(float, string)[] effectsAndReasons = _effectsAndReasons;
		for (int i = 0; i < effectsAndReasons.Length; i++)
		{
			(float, string) tuple = effectsAndReasons[i];
			int num = Mathf.RoundToInt(tuple.Item1);
			UITooltipNumericBreakdownColorThemeType amountTheme = UITooltipNumericBreakdownColorThemeType.Neutral;
			if (num > 0)
			{
				amountTheme = UITooltipNumericBreakdownColorThemeType.Green;
			}
			if (num < 0)
			{
				amountTheme = UITooltipNumericBreakdownColorThemeType.Red;
			}
			uITooltipNumericBreakdown.UIListBreakdownItems.GetItemAtIndex<UITooltipNumericBreakdownItem>(index++).Init(uITooltipNumericBreakdown, num, tuple.Item2, amountTheme);
		}
		uITooltipNumericBreakdown.UIListBreakdownItems.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		uITooltipNumericBreakdown.TooltipPlacement.Place(BreakdownTooltip.RectTransform, 0f, 0f, 15f, BreakdownTooltip.IsVertical);
	}
}
