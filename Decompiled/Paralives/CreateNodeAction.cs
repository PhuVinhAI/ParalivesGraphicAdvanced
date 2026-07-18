using UnityEngine;

public class CreateNodeAction : UndoRedoAction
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

	public override void Cleanup()
	{
		NodeManager.Instance.AllNodes.Remove(Node);
		NodeManager.Instance.RemoveNodeFromLot(Node);
		Object.Destroy(Node.gameObject);
	}
}
