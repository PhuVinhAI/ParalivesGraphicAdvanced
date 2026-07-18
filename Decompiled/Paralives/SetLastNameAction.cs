public class SetLastNameAction : UndoRedoAction
{
	public string OldLastName;

	public string NewLastName;

	public override void Undo()
	{
		SetLastName(OldLastName);
	}

	public override void Redo()
	{
		SetLastName(NewLastName);
	}

	private void SetLastName(string name)
	{
		UICharacterName uICharacterName = UI.Get<UICharacterCreator>(base.PlayerIndex).UICharacterName;
		uICharacterName.CurrentCharacterData.LastName = name;
		UI.Get<UICharacterCreator>(base.PlayerIndex).SetCurrentCharacterName(uICharacterName.CurrentCharacter);
	}
}
