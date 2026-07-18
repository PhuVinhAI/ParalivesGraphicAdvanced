public class SetSliderAction : UndoRedoAction
{
	public ulong AssetCharacterGUID;

	public float Difference;

	public ulong SliderGUID;

	public override void Undo()
	{
		SetSliderValue(0f - Difference);
	}

	public override void Redo()
	{
		SetSliderValue(Difference);
	}

	private void SetSliderValue(float differenceValue)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(AssetCharacterGUID);
		float characterSliderValue = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(characterByGUID, SliderGUID);
		CharacterDeformationSliderManager.Instance.SetCharacterSlider(characterByGUID, SliderGUID, characterSliderValue + differenceValue);
	}
}
