public class SetHasFirstNameAction : UndoRedoAction
{
	public bool SetValue;

	public override void Undo()
	{
		SetHasFirstName(SetValue);
	}

	public override void Redo()
	{
		SetHasFirstName(!SetValue);
	}

	private void SetHasFirstName(bool value)
	{
		UI.Get<UICharacterCreator>(base.PlayerIndex).UICharacterName.CurrentCharacterData.HasFirstName = value;
	}
}
