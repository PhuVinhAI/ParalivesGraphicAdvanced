using Setting;

public class ReplaceItemProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemObjectRoot itemRoot = GetItemRoot(outcome, data);
		if (itemRoot == null)
		{
			return _errorResult;
		}
		int itemBasePrice = ItemManager.Instance.GetItemBasePrice(itemRoot.CatalogueGUID, itemRoot.SkinTagGUID);
		if (MoneyManager.Instance.CanPurchase(itemBasePrice))
		{
			if (HouseholdManager.Instance.HasCurrentHousehold)
			{
				foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
				{
					MemoryManager.Instance.WriteMemory(AssetManager.Instance.GetCharacter(character), MemoryLogType.LotItemPurchased, new MemoryData
					{
						ItemGUID = itemRoot.CatalogueGUID,
						ItemInstanceID = itemRoot.InstanceID,
						LotGUID = itemRoot.LotPlacedOnGUID
					});
				}
			}
			MoneyManager.Instance.ChangeMoney(-itemBasePrice, data.PlayerIndex, "Process", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\OutcomeManager.cs", 3455);
			ItemStates itemStates = Settings.Get<ItemStates>();
			if (itemRoot.StateValues.ContainsKey(itemStates.ItemStateOnFire))
			{
				itemRoot.StateValues.Remove(itemStates.ItemStateOnFire);
			}
			if (itemRoot.IsBurnt)
			{
				itemRoot.StateValues.Remove(itemStates.ItemStateBurnt);
				foreach (ItemStateValue defaultStateValue in itemRoot.DefaultStateValues)
				{
					if (Settings.Get<Fire>().StatesToResetOnBurn.Contains(defaultStateValue.State))
					{
						itemRoot.StateValues[defaultStateValue.State] = defaultStateValue.DefaultValue;
					}
				}
			}
			else
			{
				itemRoot.StateValues.Clear();
				foreach (ItemStateValue defaultStateValue2 in itemRoot.DefaultStateValues)
				{
					itemRoot.StateValues.Add(defaultStateValue2.State, defaultStateValue2.DefaultValue);
				}
			}
			foreach (ItemMeshReference child in itemRoot.GetChildren<ItemMeshReference>())
			{
				ItemManager.Instance.DirtyMaterials.Add(child);
			}
			Settings.Get<Audio>().BuildMode.AudioItemPlacement.Play();
		}
		else
		{
			UI.Get<UIFloatingText>(data.PlayerIndex).ShowAtWorldPosition(Settings.Get<FloatingText>().ProfileError, TranslationManager.Get("BuildModeError_NotEnoughToReplaceItem"), itemRoot.CubeTransform.LocalPosition);
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Replace item";
	}
}
