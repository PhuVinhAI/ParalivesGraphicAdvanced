public class EnableNodeAction : UndoRedoAction
{
	public NodeObject Node;

	public override void Undo()
	{
		SetNodeActive(isActive: false);
	}

	public override void Redo()
	{
		SetNodeActive(isActive: true);
	}

	private void SetNodeActive(bool isActive)
	{
		Node.gameObject.SetActive(isActive);
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
	}
}
