using System.Collections.Generic;
using Setting;

public class UpdateCharacterHouseholdMemories : ParaSystemBase
{
	public override void LateUpdate()
	{
		if (ParaTime.IsPaused || PlayerManager.Instance.HybridPlayer1.Player.IsInIntro || !HouseholdManager.Instance.HasCurrentHousehold || HouseholdManager.Instance.CurrentHousehold.JustCameOutOfTheIntro)
		{
			return;
		}
		MemoryManager instance = MemoryManager.Instance;
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		List<AssetLot> currentPlayerHouseholdLots = HouseholdManager.Instance.CurrentPlayerHouseholdLots;
		foreach (ulong character2 in currentHousehold.Data.Characters)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(character2);
			instance.WriteMemory(character, MemoryLogType.HouseholdMoneyBalance, new MemoryData
			{
				Value = currentHousehold.Data.Money
			});
			foreach (AssetLot item in currentPlayerHouseholdLots)
			{
				if (item != null)
				{
					ulong gUID = item.GUID;
					int lotValue = LotManager.Instance.GetLotValue(item, forceUseCached: true);
					instance.WriteMemory(character, MemoryLogType.LotValue, new MemoryData
					{
						LotGUID = gUID,
						Value = lotValue
					});
					instance.WriteMemory(character, MemoryLogType.LivesAtLot, new MemoryData
					{
						LotGUID = gUID
					});
					if (FireManager.Instance.CheckLotOnFire(gUID))
					{
						instance.WriteMemory(character, MemoryLogType.LotHadFire, new MemoryData
						{
							LotGUID = gUID
						});
					}
				}
			}
		}
	}
}
