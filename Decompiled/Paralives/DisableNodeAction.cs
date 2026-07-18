public class DisableNodeAction : UndoRedoAction
{
	public NodeObject Node;

	public override void Undo()
	{
		SetNodeActive(isActive: true);
	}

	public override void Redo()
	{
		SetNodeActive(isActive: false);
	}

	private void SetNodeActive(bool isActive)
	{
		if (Node != null)
		{
			Node.gameObject.SetActive(isActive);
		}
		SystemManager.Instance.RegisterMessage(new MessageDirtyZones());
	}
}
