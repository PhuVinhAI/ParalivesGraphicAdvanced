public class UISelectedButtonUpDown : UISelectedElement
{
	public delegate void UISelectedButtonUpClicked(int PlayerIndex);

	public delegate void UISelectedButtonDownClicked(int PlayerIndex);

	public event UISelectedButtonUpClicked OnUISelectedButtonUpClicked;

	public event UISelectedButtonDownClicked OnUISelectedButtonDownClicked;

	public UISelectedButtonUpDown(UISelectedButtonUpClicked upClickDelegate, UISelectedButtonDownClicked downClickedDelegate)
	{
		OnUISelectedButtonUpClicked += upClickDelegate;
		OnUISelectedButtonDownClicked += downClickedDelegate;
	}

	public override bool HasDelegate()
	{
		if (this.OnUISelectedButtonUpClicked != null)
		{
			return this.OnUISelectedButtonDownClicked != null;
		}
		return false;
	}

	public override void ElementInteraction(int playerIndex, int index)
	{
		switch (index)
		{
		case 0:
			this.OnUISelectedButtonUpClicked?.Invoke(playerIndex);
			break;
		case 1:
			this.OnUISelectedButtonDownClicked?.Invoke(playerIndex);
			break;
		}
	}
}
