public class SetFirstNameAction : UndoRedoAction
{
	public string OldFirstName;

	public string NewFirstName;

	public override void Undo()
	{
		SetFirstName(OldFirstName);
	}

	public override void Redo()
	{
		SetFirstName(NewFirstName);
	}

	private void SetFirstName(string name)
	{
		UICharacterName uICharacterName = UI.Get<UICharacterCreator>(base.PlayerIndex).UICharacterName;
		uICharacterName.CurrentCharacterData.FirstName = name;
		UI.Get<UICharacterCreator>(base.PlayerIndex).SetCurrentCharacterName(uICharacterName.CurrentCharacter);
	}
}
