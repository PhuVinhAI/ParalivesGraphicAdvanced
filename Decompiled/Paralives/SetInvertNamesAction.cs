public class SetInvertNamesAction : UndoRedoAction
{
	public bool SetValue;

	public override void Undo()
	{
		SetInvertNames(SetValue);
	}

	public override void Redo()
	{
		SetInvertNames(!SetValue);
	}

	private void SetInvertNames(bool value)
	{
		UI.Get<UICharacterCreator>(base.PlayerIndex).UICharacterName.CurrentCharacterData.InvertFirstAndLastName = value;
	}
}
