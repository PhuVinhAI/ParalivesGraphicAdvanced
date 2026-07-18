public class SetMiddleNameAction : UndoRedoAction
{
	public string OldMiddleName;

	public string NewMiddleName;

	public override void Undo()
	{
		SetMiddleName(OldMiddleName);
	}

	public override void Redo()
	{
		SetMiddleName(NewMiddleName);
	}

	private void SetMiddleName(string name)
	{
		UI.Get<UICharacterCreator>(base.PlayerIndex).UICharacterName.CurrentCharacterData.MiddleName = name;
	}
}
