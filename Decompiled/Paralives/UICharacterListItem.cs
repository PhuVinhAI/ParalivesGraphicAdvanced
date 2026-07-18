using Paralives.UIAnimations;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICharacterListItem : UIListItemBase
{
	[Header("References")]
	public RectTransform Rect;

	public TextMeshProUGUI LabelName;

	public CharacterThumbnail Thumbnail;

	public GameObject DeleteButton;

	public GameObject CameraFollowTargetButton;

	public GameObject GreyedOut;

	public ParaButtonAnimationRectTransformSize AnimateSize;

	public ParaButtonAnimationRectTransformSize AnimateSize2;

	[Header("Togetherness")]
	public RectTransform TogethernessContainer;

	public GameObject SuccessChanceContainer;

	public TextMeshProUGUI SuccessChanceLabel;

	public TooltipOpenerNumericBreakdown SuccessChanceTooltip;

	public AnimationPulseScale CanBeSelectedAnimation;

	[Header("Main Emotion")]
	public GameObject MainEmotionObject;

	public Image MainEmotionIcon;

	public TooltipOpenerNumericBreakdown MainEmotionBreakdownTooltip;

	public AnimationPulseScale MainEmotionChangeAnimation;

	protected UICharacters _ui;

	private string _successChanceTogetherCardName;

	private float _successChance;

	private float _successChanceBase;

	private (float, string)[] _successChanceEffectsAndReasons;

	private Emotion _emotion;

	private float _emotionValue;

	private (float, string)[] _emotionEffectsAndReasons;

	private ulong _previousMainEmotion;

	public int PlayerIndex { get; set; }

	public ulong CharacterGUID { get; set; }

	public float WidthOnTogethernessStart { get; set; } = -1f;

	public virtual bool UpdateItem(AssetCharacter character, UICharacters ui)
	{
		return false;
	}

	public void InitSuccessChance(ulong cardGUID, float value, float baseChance, (float, string)[] effectsAndReasons)
	{
		SuccessChanceLabel.text = $"{value}%";
		_successChance = value;
		_successChanceTogetherCardName = "TogetherCard_" + Settings.Get<Together>().GetCardByGUID(cardGUID).DisplayName;
		_successChanceBase = baseChance;
		_successChanceEffectsAndReasons = effectsAndReasons;
	}

	public void InitEmotion(Emotion emotion, float value, (float, string)[] effectsAndReasons)
	{
		_emotion = emotion;
		_emotionValue = value;
		_emotionEffectsAndReasons = effectsAndReasons;
	}

	private void Update()
	{
		LabelName.color = Thumbnail.BackgroundImage.color;
		if (SuccessChanceTooltip.IsTooltipVisible)
		{
			UITooltipNumericBreakdown uITooltipNumericBreakdown = SuccessChanceTooltip.UITooltipNumericBreakdown;
			uITooltipNumericBreakdown.RefreshHeader($"{_successChance}%", UITooltipNumericBreakdownColorThemeType.Blue);
			uITooltipNumericBreakdown.TranslatedTextTitle.Key = _successChanceTogetherCardName;
			uITooltipNumericBreakdown.UIListBreakdownItems.GetItemAtIndex<UITooltipNumericBreakdownItem>(0).Init(uITooltipNumericBreakdown, Mathf.RoundToInt(_successChanceBase), "UISuccessChance_Base", UITooltipNumericBreakdownColorThemeType.Neutral);
			int index = 1;
			(float, string)[] successChanceEffectsAndReasons = _successChanceEffectsAndReasons;
			for (int i = 0; i < successChanceEffectsAndReasons.Length; i++)
			{
				(float, string) tuple = successChanceEffectsAndReasons[i];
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
			uITooltipNumericBreakdown.TooltipPlacement.Place(SuccessChanceTooltip.RectTransform);
		}
		if (MainEmotionBreakdownTooltip.IsTooltipVisible)
		{
			UITooltipNumericBreakdown uITooltipNumericBreakdown2 = MainEmotionBreakdownTooltip.UITooltipNumericBreakdown;
			uITooltipNumericBreakdown2.RefreshHeader($"{_emotionValue}", UITooltipNumericBreakdownColorThemeType.Blue);
			uITooltipNumericBreakdown2.TranslatedTextTitle.Key = "Emotion_" + _emotion.DisplayName;
			int index2 = 0;
			(float, string)[] successChanceEffectsAndReasons = _emotionEffectsAndReasons;
			for (int i = 0; i < successChanceEffectsAndReasons.Length; i++)
			{
				(float, string) tuple2 = successChanceEffectsAndReasons[i];
				int num2 = Mathf.RoundToInt(tuple2.Item1);
				UITooltipNumericBreakdownColorThemeType amountTheme2 = UITooltipNumericBreakdownColorThemeType.Neutral;
				if (num2 > 0)
				{
					amountTheme2 = UITooltipNumericBreakdownColorThemeType.Green;
				}
				if (num2 < 0)
				{
					amountTheme2 = UITooltipNumericBreakdownColorThemeType.Red;
				}
				uITooltipNumericBreakdown2.UIListBreakdownItems.GetItemAtIndex<UITooltipNumericBreakdownItem>(index2++).Init(uITooltipNumericBreakdown2, num2, tuple2.Item2, amountTheme2);
			}
			uITooltipNumericBreakdown2.UIListBreakdownItems.DeactivateAndPoolAllItemsAtIndexAndAfter(index2);
			uITooltipNumericBreakdown2.TooltipPlacement.Place(MainEmotionBreakdownTooltip.RectTransform, 0f, 0f, 15f, MainEmotionBreakdownTooltip.IsVertical);
		}
		if (!MainEmotionObject.activeInHierarchy)
		{
			return;
		}
		if (_ui == null || (!_ui.IsTogetherCardsMode && !_ui.IsShowingOutcomes))
		{
			MainEmotionObject.SetActive(value: false);
			return;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(CharacterGUID);
		ulong mainEmotion = EmotionManager.Instance.GetMainEmotion(characterByGUID);
		if (_previousMainEmotion != mainEmotion)
		{
			_previousMainEmotion = mainEmotion;
			if (!MainEmotionChangeAnimation.IsPlaying())
			{
				MainEmotionChangeAnimation.Play();
			}
		}
		Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(mainEmotion);
		MainEmotionIcon.sprite = AssetManager.Instance.GetSprite(emotionByGUID.Icon);
		var (num3, _, _, _, effectsAndReasons) = EmotionManager.Instance.GetAllDataForBreakdownTooltip(emotionByGUID, characterByGUID);
		InitEmotion(emotionByGUID, num3, effectsAndReasons);
	}
}
