using System.Collections.Generic;
using UnityEngine;

public class UIInspectorSplitViewPanels : MonoBehaviour
{
	public UIList UIListOfPanels;

	private void Start()
	{
	}

	public Transform GetSplitViewPanelContent(int hierarchyLevel)
	{
		return GetSplitViewPanel(hierarchyLevel).Content;
	}

	private UIInspectorSplitViewPanelsItem GetSplitViewPanel(int hierarchyLevel)
	{
		for (int i = 0; i <= hierarchyLevel; i++)
		{
			UIInspectorSplitViewPanelsItem itemAtIndex = UIListOfPanels.GetItemAtIndex<UIInspectorSplitViewPanelsItem>(i);
			if (i == hierarchyLevel)
			{
				return itemAtIndex;
			}
		}
		return null;
	}

	public void UpdateVisiblePanels(int highestSplitViewPanelIndexUsed, object rootInspectedObject, Dictionary<int, string> splitViewPanelNames)
	{
		for (int i = 0; i <= highestSplitViewPanelIndexUsed; i++)
		{
			UIInspectorSplitViewPanelsItem itemAtIndex = UIListOfPanels.GetItemAtIndex<UIInspectorSplitViewPanelsItem>(i);
			itemAtIndex.ImageBorder.color = ((i > 0 && i == highestSplitViewPanelIndexUsed) ? itemAtIndex.ImageBorderColorWhenLastPanel : itemAtIndex.ImageBorderColorDefault);
			if (i == 0 && rootInspectedObject != null && itemAtIndex.LabelPanelName.text.Length == 0)
			{
				itemAtIndex.LabelPanelName.text = UIInspectorComponentVisual.GetComponentNameWithoutNamespace(rootInspectedObject.GetType());
			}
			else if (i > 0)
			{
				itemAtIndex.LabelPanelName.text = (splitViewPanelNames.ContainsKey(i) ? splitViewPanelNames[i] : string.Empty);
			}
		}
		UIListOfPanels.DeactivateAndPoolAllItemsAtIndexAndAfter(highestSplitViewPanelIndexUsed + 1);
	}
}
