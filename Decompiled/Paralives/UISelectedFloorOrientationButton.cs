using Setting;

public class UISelectedFloorOrientationButton : UISelectedElement
{
	public delegate void UISelectedFloorOrientationChanged(float value, int playerIndex);

	public delegate void UISelectedFloorOrientationFinishedChanges(int playerIndex);

	private int _playerIndex;

	private float _orientation;

	private float[] _allOrientations;

	public event UISelectedFloorOrientationChanged OnUISelectedFloorOrientationChanged;

	public event UISelectedFloorOrientationFinishedChanges OnUISelectedFloorOrientationFinishedChanges;

	public UISelectedFloorOrientationButton(UISelectedFloorOrientationChanged orientationChanged, UISelectedFloorOrientationFinishedChanges finishedChanges, float currentOrientation, float[] allOrientations)
	{
		_orientation = currentOrientation;
		_allOrientations = allOrientations;
		OnUISelectedFloorOrientationChanged += orientationChanged;
		OnUISelectedFloorOrientationFinishedChanges += finishedChanges;
	}

	public override bool HasDelegate()
	{
		if (this.OnUISelectedFloorOrientationChanged != null)
		{
			return this.OnUISelectedFloorOrientationFinishedChanges != null;
		}
		return false;
	}

	public override void ElementInteraction(int playerIndex)
	{
		_playerIndex = playerIndex;
		UI.Get<UIFloorOrientation>(playerIndex).Show(_orientation, _allOrientations, ButtonRect, OnValueChanged, OnFinishedChanges);
	}

	private void OnValueChanged(float newValue)
	{
		Settings.Get<Audio>().BuildMode.AudioFloorTextureRotate.Play(new AudioUserActionData
		{
			Float = newValue / 360f
		});
		this.OnUISelectedFloorOrientationChanged?.Invoke(newValue, _playerIndex);
	}

	private void OnFinishedChanges()
	{
		this.OnUISelectedFloorOrientationFinishedChanges?.Invoke(_playerIndex);
		UI.Get<UISelected>(_playerIndex).ClearObject();
	}
}
