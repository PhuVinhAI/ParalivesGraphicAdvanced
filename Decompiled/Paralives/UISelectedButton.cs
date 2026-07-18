public class UISelectedButton : UISelectedElement
{
	public delegate void UISelectedButtonClicked(int PlayerIndex);

	public event UISelectedButtonClicked OnUISelectedButtonClicked;

	public UISelectedButton(UISelectedButtonClicked clickDelegate)
	{
		OnUISelectedButtonClicked += clickDelegate;
	}

	public override bool HasDelegate()
	{
		return this.OnUISelectedButtonClicked != null;
	}

	public override void ElementInteraction(int playerIndex)
	{
		this.OnUISelectedButtonClicked?.Invoke(playerIndex);
	}
}
