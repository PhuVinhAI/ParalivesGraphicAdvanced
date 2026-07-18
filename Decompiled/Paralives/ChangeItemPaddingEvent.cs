public class ChangeItemPaddingEvent : ParaMessageSystem<MessageChangeItemPadding>
{
	public override void UpdateMessage(MessageChangeItemPadding message)
	{
		ItemObjectRoot itemSelected = PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).Player.ItemSelected;
		if (itemSelected == null)
		{
			return;
		}
		itemSelected.MeshReferences[message.MeshGUID].CurrentPadding = message.NewPadding;
		foreach (ItemMeshReference child in itemSelected.GetChildren<ItemMeshReference>())
		{
			ItemManager.Instance.DirtySizes.AddUnique(child.Item.CubeTransform);
			ItemManager.Instance.DirtyCubeTransforms.AddUnique(child.Item.CubeTransform);
		}
	}
}
