using Unity.Mathematics;

public class UISelectedFloat3Slider : UISelectedElement
{
	public delegate void UISelectedFloat3SliderChanged(ulong meshGUID, float3 value, int playerIndex);

	public delegate void UISelectedFloat3FinishedChanges(ulong meshGUID, int playerIndex);

	private ItemMeshInstance _meshData;

	private int _playerIndex;

	public event UISelectedFloat3SliderChanged OnUISelectedFloat3SliderChanged;

	public event UISelectedFloat3FinishedChanges OnUISelectedFloat3SliderFinishedChanges;

	public UISelectedFloat3Slider(UISelectedFloat3SliderChanged sliderChanged, UISelectedFloat3FinishedChanges finishedChanges, ItemMeshInstance meshData)
	{
		_meshData = meshData;
		OnUISelectedFloat3SliderChanged += sliderChanged;
		OnUISelectedFloat3SliderFinishedChanges += finishedChanges;
	}

	public override bool HasDelegate()
	{
		if (this.OnUISelectedFloat3SliderChanged != null)
		{
			return this.OnUISelectedFloat3SliderFinishedChanges != null;
		}
		return false;
	}

	public override void ElementInteraction(int playerIndex)
	{
		_playerIndex = playerIndex;
		UI.Get<UIFloat3Slider>(playerIndex).Show(_meshData.PaddingMin, _meshData.PaddingMax, _meshData.CurrentPadding, _meshData.CanUnlock, ButtonRect, OnValueChanged, OnFinishedChanges);
	}

	private void OnValueChanged(float3 newValue)
	{
		this.OnUISelectedFloat3SliderChanged?.Invoke(_meshData.GUID, newValue, _playerIndex);
	}

	private void OnFinishedChanges()
	{
		this.OnUISelectedFloat3SliderFinishedChanges?.Invoke(_meshData.GUID, _playerIndex);
		UI.Get<UISelected>(_playerIndex).ClearObject();
	}
}
