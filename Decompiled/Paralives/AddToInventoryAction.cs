public class AddToInventoryAction : UndoRedoAction
{
	public AssetLotDataItem Item;

	public override void Undo()
	{
		InventoryManager.Instance.RemoveFromInventory(Item);
	}

	public override void Redo()
	{
		InventoryManager.Instance.AddToInventory(Item);
	}
}
