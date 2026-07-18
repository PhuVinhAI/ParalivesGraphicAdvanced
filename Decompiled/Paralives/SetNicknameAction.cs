public class SetNicknameAction : UndoRedoAction
{
	public string OldNickname;

	public string NewNickname;

	public override void Undo()
	{
		SetNickname(OldNickname);
	}

	public override void Redo()
	{
		SetNickname(NewNickname);
	}

	private void SetNickname(string name)
	{
		UI.Get<UICharacterCreator>(base.PlayerIndex).UICharacterName.CurrentCharacterData.NickName = name;
	}
}
