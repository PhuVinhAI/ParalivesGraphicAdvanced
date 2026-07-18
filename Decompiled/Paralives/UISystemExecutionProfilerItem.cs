using TMPro;
using UnityEngine;

public class UISystemExecutionProfilerItem : UIListItemBase
{
	[Header("References")]
	public TextMeshProUGUI LabelName;

	public TextMeshProUGUI LabelExecutionTime;

	public void Init(string name, string formattedExecutionTime)
	{
		LabelName.text = name;
		LabelExecutionTime.text = formattedExecutionTime;
	}
}
