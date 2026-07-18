using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIInteractionSuccessRate : MonoBehaviour
{
	public UIElementHovered MainSuccessChance;

	public Image ImageBackground;

	public TextMeshProUGUI LabelSuccessRate;

	public TooltipOpenerSimple Tooltip;

	public Color ColorOfLowSuccessRate;

	public Color ColorOfMediumSuccessRate;

	public Color ColorOfHighSuccessRate;

	public Vector2 MediumRange;

	public void Show(float successRateBaseLevel, ulong[] successRateModifiers, ulong characterGUID, ulong otherCharacterGUID, ulong socialGroupGUID = 0uL)
	{
		(float, string)[] effectsAndReasons = SuccessRateManager.Instance.GetEffectsAndReasons(successRateModifiers, new SuccessRateData
		{
			CharacterGUID = characterGUID,
			OtherCharacterGUID = otherCharacterGUID,
			SocialGroupGUID = socialGroupGUID
		});
		float totalEffect = SuccessRateManager.Instance.GetTotalEffect(successRateBaseLevel, effectsAndReasons);
		LabelSuccessRate.text = totalEffect + "%";
		Tooltip.TextToShow = SuccessRateManager.Instance.GetSuccessDetailsToString(successRateBaseLevel, effectsAndReasons);
		if (totalEffect < MediumRange.x)
		{
			LabelSuccessRate.color = ColorOfLowSuccessRate;
		}
		else if (totalEffect < MediumRange.y)
		{
			LabelSuccessRate.color = ColorOfMediumSuccessRate;
		}
		else
		{
			LabelSuccessRate.color = ColorOfHighSuccessRate;
		}
		base.gameObject.SetActive(value: true);
	}

	public void Hide()
	{
		base.gameObject.SetActive(value: false);
	}
}
