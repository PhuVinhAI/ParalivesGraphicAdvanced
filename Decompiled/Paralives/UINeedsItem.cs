using System.Collections.Generic;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UINeedsItem : UIListItemBase
{
	[Header("References")]
	public Image NeedIcon;

	public Image Panel;

	public UIList FillList;

	public TooltipOpenerNumericBreakdown TooltipBreakdown;

	public TooltipOpenerSimple TooltipSimple;

	public Focusable ReliefPanel;

	public GameObject RelievingIndicator;

	public CanvasGroup Canvas;

	public GameObject NeedIgnoredLabel;

	public RectTransform Rect;

	[Header("Abilities")]
	public GameObject NeedAbilityButton;

	public TextMeshProUGUI WantsOfferedLabel;

	private List<AssetCharacterOfferedWant> _wantsOffered = new List<AssetCharacterOfferedWant>();

	private AssetCharacter _character;

	private List<StatusEffectReturnValues> _statusesAffectingCap = new List<StatusEffectReturnValues>();

	private Need _need;

	private ulong _greyedOutStatusEffectGUID;

	private float _max;

	public void InitializeNeed(AssetCharacter character, Need need, float value, float max, bool isRelieving, Needs needSetting, ulong greyedOutByStatusEffectGUID, List<StatusEffectReturnValues> statusesAffectingCap, List<AssetCharacterOfferedWant> offeredWants)
	{
		_max = max;
		_need = need;
		_statusesAffectingCap = statusesAffectingCap;
		_greyedOutStatusEffectGUID = greyedOutByStatusEffectGUID;
		_character = character;
		NeedIcon.sprite = AssetManager.Instance.GetSprite(NeedManager.Instance.GetNeedIcon(need, character));
		bool flag = greyedOutByStatusEffectGUID != 0;
		Canvas.alpha = (flag ? 0.35f : 1f);
		NeedIgnoredLabel.SetActive(flag);
		float num = value;
		value = ((!need.ActivatedByDefault) ? ((float)Mathf.FloorToInt(value)) : ((!isRelieving || !(value > 1f)) ? ((float)Mathf.CeilToInt(value)) : ((float)Mathf.FloorToInt(value))));
		for (int i = 1; (float)i <= max; i++)
		{
			UINeedsItemFillIcon itemAtIndex = FillList.GetItemAtIndex<UINeedsItemFillIcon>(i - 1);
			Color color = needSetting.NormalColor;
			if (flag)
			{
				color = needSetting.GreyedOutColor;
			}
			else if (value < (float)i)
			{
				color = Color.clear;
			}
			else if (num < (float)needSetting.CriticalTreshold && !need.ShowVertically)
			{
				color = needSetting.CriticalColor;
			}
			else if (num < (float)needSetting.WarningTreshold && !need.ShowVertically)
			{
				color = needSetting.WarningColor;
			}
			itemAtIndex.Fill.color = color;
		}
		FillList.DeactivateAndPoolAllItemsAtIndexAndAfter((int)max);
		if (flag)
		{
			NeedIgnoredLabel.transform.SetAsLastSibling();
		}
		Panel.color = (flag ? needSetting.GreyedOutColor : new Color(0.28f, 0.41f, 0.51f));
		RelievingIndicator.SetActive(isRelieving);
		NeedAbilityButton.SetActive(offeredWants.Count > 0);
		if (offeredWants.Count > 0)
		{
			string text = "";
			for (int j = 0; j < offeredWants.Count; j++)
			{
				text += "!";
			}
			WantsOfferedLabel.text = text;
			_wantsOffered = offeredWants;
		}
	}

	public void ShowWantsOffered()
	{
		UI.Get<UIOfferedWants>(0).Init(Rect, _wantsOffered, _character);
	}

	private void Update()
	{
		bool num = _greyedOutStatusEffectGUID != 0;
		string text = UITooltipGenericSimple.FormatGenericSimpleTooltipTitle(TranslationManager.Get("Need_" + _need.DisplayName)) + "\n\n" + NeedManager.Instance.GetNeedDescription(_need, _character);
		if (num)
		{
			text = text + "\n\n" + TranslationManager.Get("UINeeds_IgnoredBecauseTooltip") + " " + TranslationManager.Get("StatusEffect_" + Settings.Get<StatusEffects>().GetStatusEffectByGUID(_greyedOutStatusEffectGUID).DisplayName);
		}
		TooltipBreakdown.TextToShow = text;
		TooltipBreakdown.enabled = _statusesAffectingCap.Count > 0 && !ReliefPanel.IsMouseHovered;
		TooltipSimple.TextToShow = text;
		TooltipSimple.enabled = _statusesAffectingCap.Count == 0 && !ReliefPanel.IsMouseHovered;
		if (!TooltipBreakdown.IsTooltipVisible)
		{
			return;
		}
		UITooltipNumericBreakdown uITooltipNumericBreakdown = TooltipBreakdown.UITooltipNumericBreakdown;
		BrainLogic brainLogic = Settings.Get<BrainLogic>();
		uITooltipNumericBreakdown.RefreshHeader($"{_max}", (_max > (float)_need.MaxCap) ? UITooltipNumericBreakdownColorThemeType.Blue : UITooltipNumericBreakdownColorThemeType.Red);
		uITooltipNumericBreakdown.TranslatedTextTitle.Key = "UINeeds_MaximumCapTooltip";
		int index = 0;
		uITooltipNumericBreakdown.UIListBreakdownItems.GetItemAtIndex<UITooltipNumericBreakdownItem>(index++).Init(uITooltipNumericBreakdown, _need.MaxCap, "UINeeds_BaseMaximumTooltip", UITooltipNumericBreakdownColorThemeType.Neutral);
		foreach (StatusEffectReturnValues item in _statusesAffectingCap)
		{
			BrainTriggerAndLogic brainTriggerAndLogicByGUID = brainLogic.GetBrainTriggerAndLogicByGUID(item.BrainLogic);
			if (brainTriggerAndLogicByGUID != null)
			{
				int num2 = Mathf.RoundToInt(item.Value);
				UITooltipNumericBreakdownColorThemeType amountTheme = UITooltipNumericBreakdownColorThemeType.Neutral;
				if (num2 > 0)
				{
					amountTheme = UITooltipNumericBreakdownColorThemeType.Green;
				}
				if (num2 < 0)
				{
					amountTheme = UITooltipNumericBreakdownColorThemeType.Red;
				}
				uITooltipNumericBreakdown.UIListBreakdownItems.GetItemAtIndex<UITooltipNumericBreakdownItem>(index++).Init(uITooltipNumericBreakdown, num2, "BrainLogic_" + brainTriggerAndLogicByGUID.DisplayName, amountTheme);
			}
		}
		uITooltipNumericBreakdown.UIListBreakdownItems.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		uITooltipNumericBreakdown.TooltipPlacement.Place(TooltipBreakdown.RectTransform);
	}
}
