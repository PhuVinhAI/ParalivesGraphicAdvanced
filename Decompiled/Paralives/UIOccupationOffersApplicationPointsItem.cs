using TMPro;
using UnityEngine;

public class UIOccupationOffersApplicationPointsItem : UIListItemBase
{
	public TranslatedText LabelName;

	public TextMeshProUGUI LabelNameTMP;

	public TextMeshProUGUI LabelPoints;

	public Color ColorHasPoints;

	public Color ColorNoPoints;

	public void Refresh(string key, string[] parameters, string points)
	{
		LabelName.Key = key;
		LabelName.SetParameters(parameters);
		LabelPoints.text = points;
		LabelNameTMP.color = ((points == "-") ? ColorNoPoints : ColorHasPoints);
		LabelPoints.color = ((points == "-") ? ColorNoPoints : ColorHasPoints);
	}
}
