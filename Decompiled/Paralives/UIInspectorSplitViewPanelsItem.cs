using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIInspectorSplitViewPanelsItem : UIListItemBase
{
	[Header("References")]
	public Transform Content;

	public Image ImageBorder;

	public Color ImageBorderColorDefault;

	public Color ImageBorderColorWhenLastPanel;

	public TextMeshProUGUI LabelPanelName;

	public UIField FieldBeingInspected;
}
