using Setting;

public class InjectInteractionSkinToItemProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ulong skinGUID = data.Interaction.SkinGUID;
		if (skinGUID == 0L)
		{
			return _errorResult;
		}
		if (outcome.ItemTarget == ItemTargetType.ClickedItem && data.ItemInstanceID == 0)
		{
			return _errorResult;
		}
		Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(skinGUID);
		if (skinByGUID == null)
		{
			return _errorResult;
		}
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null)
		{
			return _errorResult;
		}
		itemRoot.SetupSkin(skinByGUID);
		foreach (ItemMeshReference child in itemRoot.GetChildren<ItemMeshReference>())
		{
			ItemManager.Instance.DirtyMaterials.Add(child);
		}
		return _normalResult;
	}
}
