using TMPro;
using UnityEngine;

public class UIDonateToMuseumRewardCountMarkerItem : UIListItemBase
{
	[Header("References")]
	public RectTransform RectTransform;

	public TextMeshProUGUI LabelCount;

	private int _lastRewardCount = -1;

	public void Init(int rewardCount)
	{
		if (rewardCount != _lastRewardCount)
		{
			LabelCount.text = rewardCount.ToString();
			_lastRewardCount = rewardCount;
		}
	}
}
