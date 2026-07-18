using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateCharacterEquipmentFromGenome : ParaSystemBase
{
	public override void Update()
	{
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			AssetCharacterVisualData data = character.Visual.Data;
			if (data != null && character.IsVisualLoaded)
			{
				SaveDataCharacterSpecies currentSpecies = character.GetCurrentSpecies();
				if (currentSpecies != null && data.LastGenomeToEquipmentDirtyIndex != currentSpecies.Genome.LastGenomeToEquipmentDirtyIndex)
				{
					character.Visual.IsSaveDirty = true;
					data.LastGenomeToEquipmentDirtyIndex = currentSpecies.Genome.LastGenomeToEquipmentDirtyIndex;
				}
			}
		}
	}

	private void UpdateEquippedEquipmentFromGenome(AssetCharacterVisual character)
	{
	}

	private void UpdateEquipmentColorFromGenome(AssetCharacter character)
	{
		Genetics genetics = Settings.Get<Genetics>();
		foreach (KeyValuePair<ulong, ulong> activePhenotype in character.GetCurrentSpecies().Genome.ActivePhenotypes)
		{
			ulong key = activePhenotype.Key;
			ulong value = activePhenotype.Value;
			Trait traitByGUID = genetics.GetTraitByGUID(key);
			if (traitByGUID.PhenotypeBehaviorType != PhenotypeBehaviorType.Color)
			{
				continue;
			}
			Phenotype phenotypeByGUID = genetics.GetPhenotypeByGUID(key, value);
			foreach (SaveDataCharacterEquipment item in character.GetCurrentCharacterModel().CurrentEquipment)
			{
				ulong equipmentGUID = item.EquipmentGUID;
				EquipmentItem equipmentPieceByGUID = EquipmentManager.Instance.GetEquipmentPieceByGUID(equipmentGUID);
				if (equipmentPieceByGUID != null && equipmentPieceByGUID.GeneticsTags.Contains(traitByGUID.AffectedEquipmentTag))
				{
					Color color = Color.white;
					if (phenotypeByGUID.DisplayName == "Black")
					{
						color = Color.black;
					}
					else if (phenotypeByGUID.DisplayName == "Brown")
					{
						color = new Color(32f / 51f, 16f / 51f, 0f);
					}
					else if (phenotypeByGUID.DisplayName == "Blue")
					{
						color = Color.blue;
					}
					else if (phenotypeByGUID.DisplayName == "Green")
					{
						color = Color.green;
					}
					else if (phenotypeByGUID.DisplayName == "Blond")
					{
						color = Color.yellow;
					}
					item.Colors = new Color[1] { color };
					character.Visual.Data.IsTextureDirty = true;
					EquipmentManager.Instance.SetEquipmentDirty(character, equipmentGUID);
				}
			}
		}
	}
}
