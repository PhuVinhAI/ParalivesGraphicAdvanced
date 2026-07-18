public class UISelectedTextButton : UISelectedElement
{
	public delegate void UISelectedTextEdited(string newText, ulong textGUID, int playerIndex);

	private string _currentText;

	private ulong _textGUID;

	private int _playerIndex;

	public event UISelectedTextEdited OnUISelectedTextEdited;

	public UISelectedTextButton(UISelectedTextEdited textEditDelegate, string currentText, ulong textGUID)
	{
		_currentText = currentText;
		_textGUID = textGUID;
		OnUISelectedTextEdited += textEditDelegate;
	}

	public override bool HasDelegate()
	{
		return this.OnUISelectedTextEdited != null;
	}

	public override void ElementInteraction(int playerIndex)
	{
		UI.Get<UIForm>(playerIndex).Show("Edit", new UIFormItemData
		{
			InputFieldText = _currentText,
			SetAction = OnUITextChanged,
			Multiline = true
		});
		_playerIndex = playerIndex;
	}

	private void OnUITextChanged(int field, string newText)
	{
		this.OnUISelectedTextEdited?.Invoke(newText, _textGUID, _playerIndex);
	}
}
