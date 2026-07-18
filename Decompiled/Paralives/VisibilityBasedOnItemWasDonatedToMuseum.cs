using System.Collections.Generic;
using System.Text;
using Setting;

public class VisibilityBasedOnItemWasDonatedToMuseum : ItemObjectComponent
{
	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("VisibilityBasedOnItemWasDonatedToMuseum:");
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
	}

	public void InitializeComponent(ulong lotGUID)
	{
		RefreshVisibility(lotGUID);
	}

	public void RefreshVisibility(ulong lotGUID = 0uL)
	{
		if (lotGUID == 0L)
		{
			lotGUID = base.Item.Root.LotPlacedOnGUID;
		}
		if (lotGUID == 0L)
		{
			return;
		}
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(lotGUID);
		if (lotByGUID != null)
		{
			LotType lotTypeByGUID = Settings.Get<LotTypes>().GetLotTypeByGUID(lotByGUID.Data.LotTypeGUID);
			if (lotTypeByGUID != null && lotTypeByGUID.MakesCollectibleInvisible)
			{
				ItemManager.Instance.MuseumItems.AddUnique(this);
				base.Item.Root.InvisibleBecauseOfMuseumDonation = !DonationsManager.Instance.IsItemDonatedToMuseum(base.Item.Root.CatalogueGUID) && !DonationsManager.Instance.ShowCollectibleItems;
				ItemManager.Instance.DirtyVisibilities.Add(base.Item.Root);
			}
		}
	}
}
