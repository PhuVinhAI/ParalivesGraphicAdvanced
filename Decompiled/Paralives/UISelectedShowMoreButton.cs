using System.Collections.Generic;

public class UISelectedShowMoreButton : UISelectedElement
{
	public List<UIContextMenuItemData> ShowMoreItems;

	public override bool HasDelegate()
	{
		return ShowMoreItems.Count > 0;
	}

	public override void ElementInteraction(int playerIndex)
	{
		UI.Get<UIContextMenuWidget>(playerIndex).Show(ButtonRect, ShowMoreItems.ToArray());
	}
}
