public class SetHasNicknameAction : UndoRedoAction
{
	public bool SetValue;

	public override void Undo()
	{
		SetHasNickname(SetValue);
	}

	public override void Redo()
	{
		SetHasNickname(!SetValue);
	}

	private void SetHasNickname(bool value)
	{
		UI.Get<UICharacterCreator>(base.PlayerIndex).UICharacterName.CurrentCharacterData.HasNickName = value;
	}
}
