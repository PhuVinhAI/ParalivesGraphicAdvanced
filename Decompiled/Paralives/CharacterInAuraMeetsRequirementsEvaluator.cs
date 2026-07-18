using Setting;

public class CharacterInAuraMeetsRequirementsEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.MultipleRequirements == null)
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null || character.Data == null || character.Data.MemoryLogSaveData == null)
		{
			return false;
		}
		ulong otherCharacterGUID = data.OtherCharacterGUID;
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.EndTime == ParaTime.TotalMinutes && assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.SomeoneIsInMyAura && (requirement.Aura == 0L || assetCharacterMemoryLogSaveData.Data.AuraGUID == requirement.Aura) && (otherCharacterGUID == 0L || assetCharacterMemoryLogSaveData.Data.OtherCharacterGUID == otherCharacterGUID))
			{
				data.CharacterGUID = assetCharacterMemoryLogSaveData.Data.OtherCharacterGUID;
				data.OtherCharacterGUID = character.GUID;
				ContextRequirement[] multipleRequirements = requirement.MultipleRequirements;
				foreach (ContextRequirement requirement2 in multipleRequirements)
				{
					if (!ContextEvaluationManager.Instance.Evaluate(requirement2, data))
					{
						return false;
					}
				}
				return true;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "[Any Aura]";
		if (requirement.Aura != 0L)
		{
			text = "[NULL]";
			Aura auraByGUID = Settings.Get<Auras>().GetAuraByGUID(requirement.Aura);
			if (auraByGUID != null)
			{
				text = auraByGUID.DisplayName;
			}
		}
		return "Character in " + text + " that this Para is currently emitting meets requirements";
	}
}
