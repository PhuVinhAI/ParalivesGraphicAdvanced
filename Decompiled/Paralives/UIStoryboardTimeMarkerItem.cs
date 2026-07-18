using TMPro;
using UnityEngine;

public class UIStoryboardTimeMarkerItem : UIListItemBase
{
	[Header("References")]
	public TextMeshProUGUI LabelTime;

	public RectTransform RectTransform;

	private float _lastTimeInSeconds = -1f;

	public void Init(UIStoryboards uiStoryboards, float timeInSeconds)
	{
		if (timeInSeconds != _lastTimeInSeconds)
		{
			LabelTime.text = timeInSeconds.ToString();
			_lastTimeInSeconds = timeInSeconds;
		}
		RectTransform.sizeDelta = new Vector2(uiStoryboards.PixelsPerUnit, RectTransform.sizeDelta.y);
	}
}
