public class SetHasMiddleNameAction : UndoRedoAction
{
	public bool SetValue;

	public override void Undo()
	{
		SetHasMiddleName(SetValue);
	}

	public override void Redo()
	{
		SetHasMiddleName(!SetValue);
	}

	private void SetHasMiddleName(bool value)
	{
		UI.Get<UICharacterCreator>(base.PlayerIndex).UICharacterName.CurrentCharacterData.HasMiddleName = value;
	}
}
