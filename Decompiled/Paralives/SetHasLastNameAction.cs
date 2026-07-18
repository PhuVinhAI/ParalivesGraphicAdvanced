public class SetHasLastNameAction : UndoRedoAction
{
	public bool SetValue;

	public override void Undo()
	{
		SetHasLastName(SetValue);
	}

	public override void Redo()
	{
		SetHasLastName(!SetValue);
	}

	private void SetHasLastName(bool value)
	{
		UI.Get<UICharacterCreator>(base.PlayerIndex).UICharacterName.CurrentCharacterData.HasLastName = value;
	}
}
