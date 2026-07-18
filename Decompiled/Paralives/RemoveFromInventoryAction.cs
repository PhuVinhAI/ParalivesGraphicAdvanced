public class RemoveFromInventoryAction : UndoRedoAction
{
	public AssetLotDataItem Item;

	public override void Undo()
	{
		InventoryManager.Instance.AddToInventory(Item);
	}

	public override void Redo()
	{
		InventoryManager.Instance.RemoveFromInventory(Item);
	}
}
