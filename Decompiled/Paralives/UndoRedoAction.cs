public abstract class UndoRedoAction
{
	public int ActionID { get; set; } = -1;

	public int PlayerIndex { get; private set; } = -1;

	public int MoneyChange { get; set; }

	public int GameFrame { get; set; }

	public abstract void Undo();

	public abstract void Redo();

	public virtual void Cleanup()
	{
	}

	public void SetPlayerIndex(int playerIndex)
	{
		PlayerIndex = playerIndex;
	}
}
