using Setting;

public class UISelectedSkinSelection : UISelectedElement
{
	public delegate void UISelectedNewSkinSelected(Skin skin, int playerIndex);

	private int _playerIndex;

	private ItemObjectRoot _currentRoot;

	public event UISelectedNewSkinSelected OnUISelectedNewSkinSelected;

	public UISelectedSkinSelection(UISelectedNewSkinSelected skinSelectedDelegate, ItemObjectRoot currentRoot, int playerIndex)
	{
		_currentRoot = currentRoot;
		_playerIndex = playerIndex;
		OnUISelectedNewSkinSelected += skinSelectedDelegate;
	}

	public override bool HasDelegate()
	{
		return this.OnUISelectedNewSkinSelected != null;
	}

	public override void ElementInteraction(int playerIndex)
	{
		Settings.Get<Audio>().BuildMode.AudioSelectItem.Play();
		UI.Get<UIContextMenuWidget>(playerIndex).Show(items: _currentRoot.GetValidSkinsAsContextMenuItems(OnSkinChange), rect: ButtonRect);
	}

	private void OnSkinChange(Skin skin)
	{
		if (_currentRoot.CurrentSkinGUID != skin.GUID)
		{
			this.OnUISelectedNewSkinSelected?.Invoke(skin, _playerIndex);
		}
	}
}
