using System;

public class UISelectedToggle : UISelectedElement
{
	public delegate void UISelectedToggleChanged(ulong meshGUID, bool value, int playerIndex);

	public Func<int, bool> ShouldBeOnForPlayer;

	private int _playerIndex;

	public bool IsOn { get; set; }

	public event UISelectedToggleChanged OnUISelectedToggleChanged;

	public UISelectedToggle(UISelectedToggleChanged sliderChanged, bool initialValue, Func<int, bool> shouldBeOnForPlayer)
	{
		IsOn = initialValue;
		OnUISelectedToggleChanged += sliderChanged;
		ShouldBeOnForPlayer = shouldBeOnForPlayer;
	}

	public override bool HasDelegate()
	{
		return this.OnUISelectedToggleChanged != null;
	}

	public override void ElementInteraction(int playerIndex)
	{
		_playerIndex = playerIndex;
		IsOn = !IsOn;
		this.OnUISelectedToggleChanged?.Invoke(0uL, IsOn, _playerIndex);
	}
}
