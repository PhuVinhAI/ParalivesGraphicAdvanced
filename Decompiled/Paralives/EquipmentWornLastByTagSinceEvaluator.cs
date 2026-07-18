using Setting;

public class EquipmentWornLastByTagSinceEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		Equipment equipment = Settings.Get<Equipment>();
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.EquipmentWorn)
			{
				UlongAndGuid[] tags = equipment.GetEquipmentByGUID(assetCharacterMemoryLogSaveData.Data.EquipmentGUID).Tags;
				for (int i = 0; i < tags.Length; i++)
				{
					if (tags[i] == requirement.EquipmentTag)
					{
						return (evaluatesTrue: true, progress: 1f);
					}
				}
			}
		}
		return (evaluatesTrue: false, progress: 0f);
	}
}
