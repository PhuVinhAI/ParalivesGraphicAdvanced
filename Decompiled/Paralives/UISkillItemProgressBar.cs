using UnityEngine;
using UnityEngine.UI;

public class UISkillItemProgressBar : MonoBehaviour
{
	[Header("References")]
	public UIList Arrows;

	public Slider SliderProgressBar;

	public Slider BurstFillSlider;

	public TooltipOpenerNumericBreakdown NumericBreakdownTooltip;

	public GameObject NotProgressingLabel;

	public CharacterThumbnail Thumbnail;

	[Header("Arrows")]
	public Vector2 UnitsSize = new Vector2(12f, 12f);

	public Vector2 TenthsSize = new Vector2(18f, 18f);

	public Color UnitsColor = Color.white;

	public Color TenthsColor = Color.yellow;

	public void UpdateBar(float progress, bool isLeveling, float levelingSpeed, ulong character, bool showThumbnail)
	{
		Thumbnail.gameObject.SetActive(character != 0 && showThumbnail);
		if (character != 0 && showThumbnail)
		{
			Thumbnail.InitCharacter(character);
		}
		SliderProgressBar.value = progress;
		int num = 0;
		levelingSpeed = Mathf.CeilToInt(levelingSpeed);
		int num2 = Mathf.FloorToInt(levelingSpeed / 10f);
		float num3 = levelingSpeed % 10f;
		for (int i = 0; (float)i < num3; i++)
		{
			UISkillItemProgressArrow itemAtIndex = Arrows.GetItemAtIndex<UISkillItemProgressArrow>(num);
			itemAtIndex.Animation.StartDelay = (float)i * 0.2f;
			itemAtIndex.Rect.sizeDelta = UnitsSize;
			itemAtIndex.ArrowImage.color = UnitsColor;
			num++;
		}
		for (int j = 0; j < num2; j++)
		{
			UISkillItemProgressArrow itemAtIndex2 = Arrows.GetItemAtIndex<UISkillItemProgressArrow>(num);
			itemAtIndex2.Rect.sizeDelta = TenthsSize;
			itemAtIndex2.Animation.StartDelay = (num3 + (float)j) * 0.2f;
			itemAtIndex2.ArrowImage.color = TenthsColor;
			num++;
		}
		Arrows.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
		NotProgressingLabel.SetActive(isLeveling && levelingSpeed <= 0f);
	}

	public void UpdateBurst(float progress)
	{
		if (!ParaTime.IsPausedByPlayer)
		{
			BurstFillSlider.value = progress;
		}
	}
}
