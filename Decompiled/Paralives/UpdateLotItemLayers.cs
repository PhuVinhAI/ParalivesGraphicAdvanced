using Setting;

public class UpdateLotItemLayers : ParaSystemBase
{
	public override void Update()
	{
		LotItemLayers lotItemLayers = Settings.Get<LotItemLayers>();
		LotItemLayer[] allLotItemLayers = lotItemLayers.AllLotItemLayers;
		ContextData data = default(ContextData);
		LotItemLayer[] array = allLotItemLayers;
		foreach (LotItemLayer lotItemLayer in array)
		{
			if (!lotItemLayer.Enabled || !LotManager.Instance.LotsWithLotItemLayers.ContainsKey(lotItemLayer.GUID))
			{
				continue;
			}
			bool flag = LotManager.Instance.ActiveLotItemLayers.Contains(lotItemLayer.GUID);
			bool flag2 = lotItemLayers.AlwaysViewAllLotLayerItems || ContextEvaluationManager.Instance.Evaluate(lotItemLayer.VisibilityRequirements, data);
			if (!flag && flag2)
			{
				Logger<UpdateLotItemLayers>.GetLogger()?.LogMsg("Enabling " + lotItemLayer.DisplayName, "Update", 23, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\LiveMode\\UpdateLotItemLayers.cs");
				LotManager.Instance.ActiveLotItemLayers.Add(lotItemLayer.GUID);
				foreach (AssetLot item in LotManager.Instance.LotsWithLotItemLayers[lotItemLayer.GUID])
				{
					GameLoadingManager.Instance.CreateRequest(item, lotItemLayer.GUID);
				}
			}
			if (!flag || flag2)
			{
				continue;
			}
			Logger<UpdateLotItemLayers>.GetLogger()?.LogMsg("Disabling " + lotItemLayer.DisplayName, "Update", 31, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\LiveMode\\UpdateLotItemLayers.cs");
			LotManager.Instance.ActiveLotItemLayers.Remove(lotItemLayer.GUID);
			foreach (AssetLot item2 in LotManager.Instance.LotsWithLotItemLayers[lotItemLayer.GUID])
			{
				for (int num = item2.LotItems.Count - 1; num >= 0; num--)
				{
					ItemObjectRoot itemObjectRoot = item2.LotItems[num];
					if (itemObjectRoot.LotLayer == lotItemLayer.GUID)
					{
						foreach (AssetCharacter character in CharacterManager.Instance.Characters)
						{
							foreach (AssetCharacterDataInteraction item3 in character.Data.CurrentInteractionsInQueue)
							{
								if (item3.ItemInstanceID == itemObjectRoot.InstanceID)
								{
									item3.State = AssetCharacterDataInteractionState.ToBeCanceled;
								}
							}
						}
						PathfindingManager.Instance.DirtyObjectLists.AddDirty(itemObjectRoot.GetWorldBoundingBox());
						item2.UnloadedItems.Add(ItemManager.Instance.RootToAsset(itemObjectRoot));
						ItemManager.Instance.DestroyItem(itemObjectRoot);
					}
				}
				LotManager.Instance.DirtyPathfindingForLot(item2.GUID);
			}
		}
	}
}
