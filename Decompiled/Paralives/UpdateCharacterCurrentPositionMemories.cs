using Setting;

public class UpdateCharacterCurrentPositionMemories : ParaSystemBase
{
	public override void Update()
	{
		if (ParaTime.IsPaused)
		{
			return;
		}
		MemoryManager instance = MemoryManager.Instance;
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (!character.IsDummy && !character.Data.IsDeadOrTakenAway && character.IsVisualLoaded && !character.DoNotLoadVisual)
			{
				LotPerimeterZoneObject onLotPerimeterZone = character.Data.OnLotPerimeterZone;
				if (onLotPerimeterZone == null)
				{
					instance.WriteMemory(character, MemoryLogType.IsAtLotType, new MemoryData
					{
						LotTypeGUID = 0uL
					});
				}
				else
				{
					instance.WriteMemory(character, MemoryLogType.IsAtLotType, new MemoryData
					{
						LotTypeGUID = onLotPerimeterZone.GetLotTypeGUID()
					});
				}
				bool flag = character.Data.IsOnTerrain || character.Data.OnZoneWallObject == null;
				instance.WriteMemory(character, MemoryLogType.IsInside, new MemoryData
				{
					IsTrue = !flag
				});
			}
		}
	}
}
