using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class GeneticsManager : MonoBehaviour
{
	public bool GenomeBlueprintIsDirty { get; set; }

	public static GeneticsManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
	}

	public Phenotype GetResultPhenotype(Trait trait, ulong[] allelesID)
	{
		Genetics genetics = Settings.Get<Genetics>();
		UlongAndGuid[] phenotypesReferences = trait.PhenotypesReferences;
		foreach (UlongAndGuid ulongAndGuid in phenotypesReferences)
		{
			Phenotype phenotypeByGUID = genetics.GetPhenotypeByGUID(ulongAndGuid);
			if (phenotypeByGUID.UsedAlleles.Length == 0)
			{
				continue;
			}
			bool flag = true;
			Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>();
			UsedAllele[] usedAlleles = phenotypeByGUID.UsedAlleles;
			foreach (UsedAllele usedAllele in usedAlleles)
			{
				if (usedAllele.IsForbidden)
				{
					if (Enumerable.Contains(allelesID, usedAllele.AlleleGUID))
					{
						flag = false;
						break;
					}
				}
				else if (dictionary.ContainsKey(usedAllele.AlleleGUID))
				{
					dictionary[usedAllele.AlleleGUID]++;
				}
				else
				{
					dictionary.Add(usedAllele.AlleleGUID, 1);
				}
			}
			foreach (KeyValuePair<ulong, int> requiredAllele in dictionary)
			{
				if (allelesID.Count((ulong a) => a == requiredAllele.Key) < requiredAllele.Value)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return phenotypeByGUID;
			}
		}
		return null;
	}

	private ulong GetWeightedBodyPreset(WeightedBodyPreset[] weightedBodyPresets)
	{
		if (weightedBodyPresets == null)
		{
			return 0uL;
		}
		int num = 0;
		WeightedBodyPreset[] array = weightedBodyPresets;
		foreach (WeightedBodyPreset weightedBodyPreset in array)
		{
			num += weightedBodyPreset.Weight;
		}
		int num2 = UnityEngine.Random.Range(1, 1 + num);
		UnityEngine.Random.InitState(ParaTime.DateTimeNowTicks);
		int num3 = 0;
		array = weightedBodyPresets;
		foreach (WeightedBodyPreset weightedBodyPreset2 in array)
		{
			num3 += weightedBodyPreset2.Weight;
			if (num2 <= num3)
			{
				return weightedBodyPreset2.BodyPreset;
			}
		}
		return 0uL;
	}

	public void PhenotypeToPAM(Genome genome, AssetCharacter assetCharacter, int playerIndex)
	{
		Logger<GeneticsManager>.GetLogger()?.LogMsg("PhenotypeToPAM for character " + CharacterManager.Instance.GetCharacterByGUID(assetCharacter.GUID).Data.FullName, "PhenotypeToPAM", 119, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\GeneticsManager.cs");
		Genetics genetics = Settings.Get<Genetics>();
		if (genome.ActiveSex.Sex == Sex.Female)
		{
			Logger<GeneticsManager>.GetLogger()?.LogMsg("Feminine body type", "PhenotypeToPAM", 125, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\GeneticsManager.cs");
			ulong weightedBodyPreset = GetWeightedBodyPreset(genetics.BodyPresetFeminine);
			PresetItem presetByGUID = Settings.Get<Preset>().GetPresetByGUID(weightedBodyPreset);
			if (presetByGUID == null)
			{
				Debug.LogError($"Couldn't find feminine preset with GUID {weightedBodyPreset}");
				return;
			}
			PresetManager.Instance.ApplyPresetItem(presetByGUID, assetCharacter, playerIndex);
		}
		else if (genome.ActiveSex.Sex == Sex.Male)
		{
			Logger<GeneticsManager>.GetLogger()?.LogMsg("Masculine body type", "PhenotypeToPAM", 137, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\GeneticsManager.cs");
			ulong weightedBodyPreset2 = GetWeightedBodyPreset(genetics.BodyPresetMasculine);
			PresetItem presetByGUID2 = Settings.Get<Preset>().GetPresetByGUID(weightedBodyPreset2);
			if (presetByGUID2 == null)
			{
				Debug.LogError($"Couldn't find masculine preset with GUID {weightedBodyPreset2}");
				return;
			}
			PresetManager.Instance.ApplyPresetItem(presetByGUID2, assetCharacter, playerIndex);
		}
		foreach (KeyValuePair<ulong, ulong> activePhenotype in genome.ActivePhenotypes)
		{
			Trait traitByGUID = genetics.GetTraitByGUID(activePhenotype.Key);
			Phenotype phenotypeByGUID = genetics.GetPhenotypeByGUID(activePhenotype.Value);
			Logger<GeneticsManager>.GetLogger()?.LogMsg($"Trait {traitByGUID.DisplayName} of type {traitByGUID.PhenotypeBehaviorType}, Phenotype {phenotypeByGUID.DisplayName}", "PhenotypeToPAM", 153, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\GeneticsManager.cs");
			switch (traitByGUID.PhenotypeBehaviorType)
			{
			case PhenotypeBehaviorType.GlobalColor:
				if (!assetCharacter.Visual.Data.HasComputedGlobalColorsFromGenetics)
				{
					PhenotypeToPAMColor(traitByGUID, phenotypeByGUID, assetCharacter);
				}
				break;
			case PhenotypeBehaviorType.Color:
				PhenotypeToPAMColor(traitByGUID, phenotypeByGUID, assetCharacter);
				break;
			case PhenotypeBehaviorType.Presence:
				PhenotypeToPAMPresence(traitByGUID, phenotypeByGUID, assetCharacter);
				break;
			case PhenotypeBehaviorType.Equipments:
				PhenotypeToPAMEquipment(traitByGUID, phenotypeByGUID, assetCharacter, genome.ActiveSex.Sex);
				break;
			}
		}
		Logger<GeneticsManager>.GetLogger()?.LogMsg($"Applied {genome.DeformationValues.Length} deformations", "PhenotypeToPAM", 173, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\GeneticsManager.cs");
		ActiveDeformation[] deformationValues = genome.DeformationValues;
		foreach (ActiveDeformation activeDeformation in deformationValues)
		{
			CharacterDeformationSliderManager.Instance.SetCharacterSlider(assetCharacter, activeDeformation.DeformationGUID, activeDeformation.ActiveValue);
		}
		Logger<GeneticsManager>.GetLogger()?.LogMsg($"Applied {genome.GeneticsFloatEquipments?.Length} float equipments", "PhenotypeToPAM", 178, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\GeneticsManager.cs");
		if (genome.GeneticsFloatEquipments != null)
		{
			ActiveEquipment[] geneticsFloatEquipments = genome.GeneticsFloatEquipments;
			foreach (ActiveEquipment activeEquipment in geneticsFloatEquipments)
			{
				if (activeEquipment.ActiveEquipmentGUID != 0L)
				{
					EquipmentManager.Instance.EquipOrUnequipEquipment(assetCharacter, activeEquipment.ActiveEquipmentGUID, toEquip: true, BodySides.Unspecified, 0uL, null, 0uL, -1, 0uL, 0uL, null, 0uL);
				}
			}
		}
		assetCharacter.Visual.IsSaveDirty = true;
		assetCharacter.Visual.Data.IsTextureDirty = true;
	}

	public void TraitsToPAM(Genome genome, AssetCharacterVisual assetCharacter)
	{
	}

	public void PhenotypeToPAMColor(Trait trait, Phenotype phenotype, AssetCharacter assetCharacter)
	{
		Logger<GeneticsManager>.GetLogger()?.LogMsg("PhenotypeToPAMColor " + phenotype.DisplayName + " model " + Settings.Get<CharacterModels>().GetModelByGUID(assetCharacter.GetCurrentCharacterModel().CharacterModelGUID).DisplayName + " trait " + trait.DisplayName, "PhenotypeToPAMColor", 197, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\GeneticsManager.cs");
		new List<SaveDataCharacterEquipment>(assetCharacter.GetCurrentCharacterModel().CurrentEquipment).AddRange(assetCharacter.Visual.Data.AutoEquipedEquipments);
		ulong[] swatchesGUIDOfPhenotype = Settings.Get<Genetics>().GetSwatchesGUIDOfPhenotype(phenotype.GUID);
		int num = UnityEngine.Random.Range(0, swatchesGUIDOfPhenotype.Length);
		UnityEngine.Random.InitState(ParaTime.DateTimeNowTicks);
		Color[] colors = SwatchManager.SwatchSettings.GetSwatchByGUID(swatchesGUIDOfPhenotype[num]).GetColors();
		Logger<GeneticsManager>.GetLogger()?.LogMsg($"Set swatch {num} (out of {swatchesGUIDOfPhenotype.Length}) GUID: {swatchesGUIDOfPhenotype[num]}", "PhenotypeToPAMColor", 208, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\GeneticsManager.cs");
		if (trait.PhenotypeBehaviorType == PhenotypeBehaviorType.GlobalColor)
		{
			if (trait.IsAsymmetric)
			{
				GlobalColorManager.Instance.SetGlobalColor(assetCharacter, trait.GlobalColorTag, colors, BodySides.Right, 0, 0, assetCharacter.Visual.GUID);
				GlobalColorManager.Instance.SetGlobalColor(assetCharacter, trait.GlobalColorTag, colors, BodySides.Left, 0, 0, assetCharacter.Visual.GUID);
			}
			else
			{
				GlobalColorManager.Instance.SetGlobalColor(assetCharacter, trait.GlobalColorTag, colors, BodySides.Unspecified, 0, 0, assetCharacter.Visual.GUID);
			}
		}
	}

	public void PhenotypeToPAMPresence(Trait trait, Phenotype phenotype, AssetCharacter assetCharacter)
	{
		Logger<GeneticsManager>.GetLogger()?.LogMsg("PhenotypeToPAMPresence " + phenotype.DisplayName, "PhenotypeToPAMPresence", 227, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\GeneticsManager.cs");
		Equipment equipment = Settings.Get<Equipment>();
		List<EquipmentItem> list = new List<EquipmentItem>();
		EquipmentItem[] equipmentItems = equipment.EquipmentItems;
		foreach (EquipmentItem equipmentItem in equipmentItems)
		{
			if (equipmentItem.GeneticsTags != null && equipmentItem.GeneticsTags.Contains(trait.AffectedEquipmentTag))
			{
				list.Add(equipmentItem);
			}
		}
		int index = UnityEngine.Random.Range(0, list.Count);
		UnityEngine.Random.InitState(ParaTime.DateTimeNowTicks);
		EquipmentManager.Instance.EquipOrUnequipEquipment(assetCharacter, list[index].GUID, phenotype.IsPresent, BodySides.Unspecified, 0uL, null, 0uL, -1, 0uL, 0uL, null, 0uL);
	}

	public void PhenotypeToPAMEquipment(Trait trait, Phenotype phenotype, AssetCharacter character, Sex sex)
	{
		Logger<GeneticsManager>.GetLogger()?.LogMsg("PhenotypeToPAMEquipment " + phenotype.DisplayName, "PhenotypeToPAMEquipment", 246, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\GeneticsManager.cs");
		Equipment equipment = Settings.Get<Equipment>();
		List<EquipmentItem> list = new List<EquipmentItem>();
		Genetics genetics = Settings.Get<Genetics>();
		ulong value = ((sex == Sex.Female) ? genetics.TagEquipmentFeminine : genetics.TagEquipmentMasculine);
		ulong value2 = ((sex == Sex.Female) ? genetics.TagEquipmentMasculine : genetics.TagEquipmentFeminine);
		EquipmentItem[] equipmentItems = equipment.EquipmentItems;
		foreach (EquipmentItem equipmentItem in equipmentItems)
		{
			if (equipmentItem.GeneticsTags != null && equipmentItem.GeneticsTags.Length != 0 && equipmentItem.CharacterModelGUID == character.Data.CurrentCharacterModelGUID)
			{
				bool num = equipmentItem.GeneticsTags.Contains(trait.AffectedEquipmentTag) && equipmentItem.GeneticsTags.Contains(phenotype.EquipmentTag);
				bool flag = sex == Sex.Custom || equipmentItem.Tags == null || equipmentItem.Tags.Contains(value) || !equipmentItem.Tags.Contains(value2);
				if (num && flag)
				{
					list.Add(equipmentItem);
				}
			}
		}
		if (list.Count == 0)
		{
			Logger<GeneticsManager>.GetLogger()?.LogMsg("PROBLEM: NO POSSIBLE ITEMS TO EQUIP FOR PHENOTYPE " + phenotype.DisplayName, "PhenotypeToPAMEquipment", 270, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\GeneticsManager.cs");
			return;
		}
		int num2 = UnityEngine.Random.Range(0, list.Count);
		UnityEngine.Random.InitState(ParaTime.DateTimeNowTicks);
		Logger<GeneticsManager>.GetLogger()?.LogMsg($"Equiped index {num2} out of {list.Count}: {list[num2].DisplayName}", "PhenotypeToPAMEquipment", 276, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\GeneticsManager.cs");
		EquipmentManager.Instance.EquipOrUnequipEquipment(character, list[num2].GUID, toEquip: true, BodySides.Unspecified, 0uL, null, 0uL, -1, 0uL, 0uL, null, 0uL);
	}

	public float RandomizeDeformationValueFromSex(float valueParent, Sex sexParent, Sex sexChild, FloatTraitRangesForAllSexes rangesForSex)
	{
		int floatTraitRangeIndexFromSex = GetFloatTraitRangeIndexFromSex(sexParent, valueParent, rangesForSex);
		if (floatTraitRangeIndexFromSex != -1)
		{
			Float2AndGuid[] array = new Float2AndGuid[rangesForSex.RangesF.Length];
			switch (sexChild)
			{
			case Sex.Female:
				array = rangesForSex.RangesF;
				break;
			case Sex.Male:
				array = rangesForSex.RangesM;
				break;
			case Sex.Custom:
			{
				for (int i = 0; i < rangesForSex.RangesF.Length; i++)
				{
					int num = 1 / rangesForSex.RangesF.Length;
					array[i] = new float2(i * num, i * num + num);
				}
				break;
			}
			}
			if (floatTraitRangeIndexFromSex < array.Length)
			{
				float result = UnityEngine.Random.Range(array[floatTraitRangeIndexFromSex].Value.x, array[floatTraitRangeIndexFromSex].Value.y);
				UnityEngine.Random.InitState(ParaTime.DateTimeNowTicks);
				return result;
			}
		}
		return 0f;
	}

	public float RandomizeDeformationValue(float valueParent, FloatTraitType floatTraitType)
	{
		float num = valueParent;
		float standardDeviation = floatTraitType.StandardDeviation;
		int i = 0;
		if (standardDeviation != 0f)
		{
			for (valueParent = -1f; i < 20 || valueParent < 0f || valueParent > 1f; i++)
			{
				float f = UnityEngine.Random.Range(0f, 1f);
				UnityEngine.Random.InitState(ParaTime.DateTimeNowTicks);
				float num2 = UnityEngine.Random.Range(0f, 1f);
				UnityEngine.Random.InitState(ParaTime.DateTimeNowTicks);
				float num3 = Mathf.Sqrt(-2f * Mathf.Log(f)) * Mathf.Sin((float)Math.PI * 2f * num2);
				valueParent = num + standardDeviation * num3;
			}
			if (valueParent < 0f)
			{
				valueParent = 0f;
			}
			if (valueParent > 1f)
			{
				valueParent = 1f;
			}
		}
		return valueParent;
	}

	public Dictionary<ulong, ulong> GetAllActivePhenotypes(ulong[] allelesID)
	{
		Genetics genetics = Settings.Get<Genetics>();
		Dictionary<ulong, ulong> dictionary = new Dictionary<ulong, ulong>();
		Trait[] traits = genetics.Traits;
		foreach (Trait trait in traits)
		{
			Phenotype resultPhenotype = GetResultPhenotype(trait, allelesID);
			if (resultPhenotype != null)
			{
				dictionary[trait.GUID] = resultPhenotype.GUID;
			}
		}
		return dictionary;
	}

	public void PhenotypeToGenes(Genome genome, Phenotype phenotype)
	{
		Logger<GeneticsManager>.GetLogger()?.LogMsg("PhenotypeToGenes " + phenotype.DisplayName, "PhenotypeToGenes", 369, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\GeneticsManager.cs");
		Genetics genetics = Settings.Get<Genetics>();
		if (genome.ActivePhenotypes.Values.Contains(phenotype.GUID))
		{
			return;
		}
		ulong[] array = new ulong[phenotype.UsedAlleles.Length];
		List<ulong> list = new List<ulong>();
		List<ulong> list2 = new List<ulong>();
		for (int i = 0; i < phenotype.UsedAlleles.Length; i++)
		{
			ulong item = (array[i] = phenotype.UsedAlleles[i].AlleleGUID);
			if (phenotype.UsedAlleles[i].IsForbidden)
			{
				list2.Add(item);
			}
			else
			{
				list.Add(item);
			}
		}
		Dictionary<ulong, List<ulong>> dictionary = new Dictionary<ulong, List<ulong>>();
		Dictionary<ulong, List<ulong>> dictionary2 = new Dictionary<ulong, List<ulong>>();
		ulong[] array2 = array;
		foreach (ulong num in array2)
		{
			Gene geneByAlleleGUID = genetics.GetGeneByAlleleGUID(num);
			if (!dictionary2.ContainsKey(geneByAlleleGUID.GUID))
			{
				dictionary2.Add(geneByAlleleGUID.GUID, new List<ulong>());
				ulong[] array3 = new ulong[geneByAlleleGUID.Alleles.Length];
				for (int k = 0; k < geneByAlleleGUID.Alleles.Length; k++)
				{
					array3[k] = geneByAlleleGUID.Alleles[k];
				}
				ulong[] array4 = array3;
				foreach (ulong item2 in array4)
				{
					if (!list2.Contains(item2))
					{
						dictionary2[geneByAlleleGUID.GUID].Add(item2);
					}
				}
			}
			if (!dictionary.ContainsKey(geneByAlleleGUID.GUID))
			{
				dictionary.Add(geneByAlleleGUID.GUID, new List<ulong>());
			}
			if (list.Contains(num))
			{
				dictionary[geneByAlleleGUID.GUID].Add(num);
			}
		}
		for (int m = 0; m < genome.Genes.Length; m++)
		{
			if (!dictionary2.ContainsKey(genome.Genes[m].GeneReferenceGUID))
			{
				continue;
			}
			for (int n = 0; n < 2; n++)
			{
				ulong geneReferenceGUID = genome.Genes[m].GeneReferenceGUID;
				if (dictionary.ContainsKey(geneReferenceGUID) && dictionary[geneReferenceGUID].Count > 0)
				{
					genome.ChangeActiveAllele(m, n, dictionary[geneReferenceGUID].First());
					dictionary[geneReferenceGUID].RemoveAt(0);
				}
				else
				{
					int index = UnityEngine.Random.Range(0, dictionary2[geneReferenceGUID].Count);
					UnityEngine.Random.InitState(ParaTime.DateTimeNowTicks);
					genome.ChangeActiveAllele(m, n, dictionary2[geneReferenceGUID].ElementAt(index));
				}
			}
		}
	}

	public ulong PAMPresenceToPhenotype(Trait trait, bool isChecked)
	{
		if (isChecked)
		{
			return trait.PhenotypesReferences[0];
		}
		return trait.PhenotypesReferences[1];
	}

	public ulong PAMEquipmentToPhenotype(ulong subEquipmentTag)
	{
		Genetics genetics = Settings.Get<Genetics>();
		Trait[] traits = genetics.Traits;
		foreach (Trait trait in traits)
		{
			if (trait.PhenotypeBehaviorType != PhenotypeBehaviorType.Equipments)
			{
				continue;
			}
			UlongAndGuid[] phenotypesReferences = trait.PhenotypesReferences;
			foreach (UlongAndGuid ulongAndGuid in phenotypesReferences)
			{
				Phenotype phenotypeByGUID = genetics.GetPhenotypeByGUID(ulongAndGuid);
				if (subEquipmentTag == phenotypeByGUID.EquipmentTag)
				{
					return ulongAndGuid;
				}
			}
		}
		return 0uL;
	}

	public ulong PAMColorToPhenotype(Color color, ulong traitID)
	{
		Genetics genetics = Settings.Get<Genetics>();
		Trait traitByGUID = genetics.GetTraitByGUID(traitID);
		ulong[] array = new ulong[traitByGUID.PhenotypesReferences.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = traitByGUID.PhenotypesReferences[i];
		}
		Dictionary<ulong, Color[]> presetPhenotypeColors = UIGeneticsColorUtils.CreatePalette(array);
		ClosestColor closestColor = UIGeneticsColorUtils.FindClosestColor(color, presetPhenotypeColors, ColorSpace.LAB);
		Phenotype phenotypeByGUID = genetics.GetPhenotypeByGUID(traitID, closestColor.PhenotypeID);
		Logger<GeneticsManager>.GetLogger()?.LogMsg($"PAMColorToPhenotype for {traitByGUID.DisplayName} Color Found: {closestColor.Color} Phenotype: {phenotypeByGUID.DisplayName}", "PAMColorToPhenotype", 486, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\GeneticsManager.cs");
		return phenotypeByGUID.GUID;
	}

	public void DebugPrintGenome(Genome genome)
	{
		Genetics genetics = Settings.Get<Genetics>();
		string text = "";
		ActiveGene[] genes = genome.Genes;
		foreach (ActiveGene activeGene in genes)
		{
			Gene geneByGUID = genetics.GetGeneByGUID(activeGene.GeneReferenceGUID);
			if (geneByGUID != null)
			{
				text = text + geneByGUID.DisplayName + "\n";
				List<string> list = new List<string>();
				ulong[] array = new ulong[6] { activeGene.Allele0, activeGene.Allele1, activeGene.Parent0Allele0, activeGene.Parent0Allele1, activeGene.Parent1Allele0, activeGene.Parent1Allele1 };
				foreach (ulong guid in array)
				{
					Allele alleleByGUID = genetics.GetAlleleByGUID(guid);
					list.Add(alleleByGUID.DisplayName);
				}
				text = text + "P0xP1: " + list[2] + "_" + list[3] + " x " + list[4] + "_" + list[5] + " => " + list[0] + "_" + list[1];
				text += " \n";
			}
		}
		Debug.Log(text);
	}

	public Genome CreateChildGenomeFromParents(AssetCharacter parent0, ulong parent0Gender, AssetCharacter parent1, ulong parent1gender, Sex childSex, bool forceRecreateParentsGenomeFromVisual)
	{
		Logger<GeneticsManager>.GetLogger()?.LogMsg($"CREATE CHILD [{childSex}] FROM: Parent 0 {parent0.Data.FullName} {Settings.Get<Genders>().GetGenderByGUID(parent0Gender)?.DisplayName} AND Parent 1 {parent1.Data.FullName} {Settings.Get<Genders>().GetGenderByGUID(parent1gender)?.DisplayName}", "CreateChildGenomeFromParents", 596, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\GeneticsManager.cs");
		Genome genome = parent0.GetCurrentSpecies().Genome;
		Genome genome2 = parent1.GetCurrentSpecies().Genome;
		if (!genome.IsGenomeValid() || forceRecreateParentsGenomeFromVisual)
		{
			parent0.GetCurrentSpecies().Genome = GetNewGenomeFromCharacter(parent0, parent0Gender, setParentAlleles: true);
		}
		if (!genome2.IsGenomeValid() || forceRecreateParentsGenomeFromVisual)
		{
			parent1.GetCurrentSpecies().Genome = GetNewGenomeFromCharacter(parent1, parent1gender, setParentAlleles: true);
		}
		return GetNewGenomeFromParentGenomes(parent0.GetCurrentSpecies().Genome, parent1.GetCurrentSpecies().Genome, childSex);
	}

	public bool IsGeneParticipatingToTrait(ulong geneGUID, ulong traitGUID)
	{
		Genetics genetics = Settings.Get<Genetics>();
		UlongAndGuid[] phenotypesReferences = genetics.GetTraitByGUID(traitGUID).PhenotypesReferences;
		foreach (UlongAndGuid ulongAndGuid in phenotypesReferences)
		{
			Phenotype phenotypeByGUID = genetics.GetPhenotypeByGUID(ulongAndGuid);
			if (!phenotypeByGUID.IsGenetic)
			{
				continue;
			}
			UsedAllele[] usedAlleles = phenotypeByGUID.UsedAlleles;
			foreach (UsedAllele usedAllele in usedAlleles)
			{
				Gene geneByAlleleGUID = genetics.GetGeneByAlleleGUID(usedAllele.AlleleGUID);
				if (geneByAlleleGUID != null && geneByAlleleGUID.GUID == geneGUID)
				{
					return true;
				}
			}
		}
		return false;
	}

	public Genome GetNewGenomeFromCharacter(AssetCharacter character, ulong gender, bool setParentAlleles)
	{
		Genome genome = new Genome();
		genome.SpeciesReferenceID = character.GetCurrentSpecies().SpeciesGUID;
		Genetics genetics = Settings.Get<Genetics>();
		Gene[] genesBySpeciesGUID = genetics.GetGenesBySpeciesGUID(genome.SpeciesReferenceID);
		List<ActiveGene> list = new List<ActiveGene>();
		Gene[] array = genesBySpeciesGUID;
		foreach (Gene gene in array)
		{
			for (int j = 0; j < gene.CopyNumber; j++)
			{
				list.Add(new ActiveGene
				{
					GeneReferenceGUID = gene.GUID
				});
			}
		}
		genome.ActivePhenotypes = GetPhenotypesFromCharacter(character);
		string text = "APPLIED: \n";
		foreach (KeyValuePair<ulong, ulong> activePhenotype in genome.ActivePhenotypes)
		{
			ulong key = activePhenotype.Key;
			ulong value = activePhenotype.Value;
			GeneticsAllelesPossibilities possibleAllelesFromPhenotype = GetPossibleAllelesFromPhenotype(value);
			text = text + "Trait " + genetics.GetTraitByGUID(key).DisplayName + " Phenotype " + genetics.GetPhenotypeByGUID(value).DisplayName + " \n";
			text += "Needed alleles: ";
			foreach (KeyValuePair<ulong, List<ulong>> neededAllele in possibleAllelesFromPhenotype.NeededAlleles)
			{
				foreach (ulong item in neededAllele.Value)
				{
					text = text + genetics.GetGeneByGUID(neededAllele.Key).DisplayName + " " + genetics.GetAlleleByGUID(item).DisplayName + " ";
				}
			}
			text += "\nOther alleles: ";
			foreach (KeyValuePair<ulong, List<ulong>> otherAllele in possibleAllelesFromPhenotype.OtherAlleles)
			{
				foreach (ulong item2 in otherAllele.Value)
				{
					text = text + genetics.GetGeneByGUID(otherAllele.Key).DisplayName + " " + genetics.GetAlleleByGUID(item2).DisplayName + " ";
				}
			}
			text += "\n";
			foreach (ActiveGene item3 in list)
			{
				if (!IsGeneParticipatingToTrait(item3.GeneReferenceGUID, key))
				{
					continue;
				}
				ulong geneReferenceGUID = item3.GeneReferenceGUID;
				List<ulong> list2 = (possibleAllelesFromPhenotype.OtherAlleles.ContainsKey(item3.GeneReferenceGUID) ? possibleAllelesFromPhenotype.OtherAlleles[item3.GeneReferenceGUID] : genetics.GetGeneByGUID(geneReferenceGUID).Alleles.GetEnumerable().ToList());
				for (int k = 0; k < 2; k++)
				{
					text += $"{k} NEEDED Contains key? {possibleAllelesFromPhenotype.NeededAlleles.ContainsKey(geneReferenceGUID)} (geneID = {genetics.GetGeneByGUID(geneReferenceGUID).DisplayName})\n";
					if (possibleAllelesFromPhenotype.NeededAlleles.ContainsKey(geneReferenceGUID) && possibleAllelesFromPhenotype.NeededAlleles[geneReferenceGUID].Count > 0)
					{
						item3.SetActiveAllele(k, possibleAllelesFromPhenotype.NeededAlleles[geneReferenceGUID][0]);
						text = text + "Set needed " + genetics.GetAlleleByGUID(possibleAllelesFromPhenotype.NeededAlleles[geneReferenceGUID][0]).DisplayName + " \n";
						possibleAllelesFromPhenotype.NeededAlleles[geneReferenceGUID].RemoveAt(0);
					}
					else
					{
						int index = UnityEngine.Random.Range(0, list2.Count);
						item3.SetActiveAllele(k, list2[index]);
						text = text + "Set other " + genetics.GetAlleleByGUID(list2[index]).DisplayName + " \n";
					}
				}
				if (setParentAlleles)
				{
					item3.SetParentAllelesFromCurrentAlleles();
				}
			}
			text += "\n";
		}
		Logger<GeneticsManager>.GetLogger()?.LogMsg(text, "GetNewGenomeFromCharacter", 725, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\GeneticsManager.cs");
		genome.Genes = list.ToArray();
		genome.DeformationValues = GetActiveDeformationsFromCharacter(character);
		genome.GeneticsFloatEquipments = GetActiveEquipmentFromCharacter(character);
		if (gender == genetics.GenderAssignedToFeminine)
		{
			genome.ActiveSex = new ActiveSex
			{
				Sex = Sex.Female
			};
		}
		else if (gender == genetics.GenderAssignedToMasculine)
		{
			genome.ActiveSex = new ActiveSex
			{
				Sex = Sex.Male
			};
		}
		else
		{
			genome.ActiveSex = new ActiveSex
			{
				Sex = Sex.Custom
			};
		}
		return genome;
	}

	public Genome GetNewGenomeFromParentGenomes(Genome parent0, Genome parent1, Sex childSex)
	{
		Genome genome = new Genome();
		genome.SpeciesReferenceID = parent0.SpeciesReferenceID;
		genome.ActiveSex = new ActiveSex
		{
			Sex = childSex,
			Parent0Sex = parent0.ActiveSex.Sex,
			Parent1Sex = parent1.ActiveSex.Sex
		};
		Gene[] genesBySpeciesGUID = Settings.Get<Genetics>().GetGenesBySpeciesGUID(genome.SpeciesReferenceID);
		List<ActiveGene> list = new List<ActiveGene>();
		Gene[] array = genesBySpeciesGUID;
		foreach (Gene gene in array)
		{
			for (int j = 0; j < gene.CopyNumber; j++)
			{
				ActiveGene activeGene = new ActiveGene
				{
					GeneReferenceGUID = gene.GUID
				};
				int num = -1;
				ActiveGene[] genes = parent0.Genes;
				foreach (ActiveGene activeGene2 in genes)
				{
					if (activeGene2.GeneReferenceGUID == gene.GUID)
					{
						num++;
						if (num == j)
						{
							activeGene.Parent0Allele0 = activeGene2.Allele0;
							activeGene.Parent0Allele1 = activeGene2.Allele1;
							break;
						}
					}
				}
				num = -1;
				genes = parent1.Genes;
				foreach (ActiveGene activeGene3 in genes)
				{
					if (activeGene3.GeneReferenceGUID == gene.GUID)
					{
						num++;
						if (num == j)
						{
							activeGene.Parent1Allele0 = activeGene3.Allele0;
							activeGene.Parent1Allele1 = activeGene3.Allele1;
							break;
						}
					}
				}
				activeGene.RandomizeAlleleValue(0, fromParents: true);
				activeGene.RandomizeAlleleValue(1, fromParents: true);
				list.Add(activeGene);
			}
		}
		genome.Genes = list.ToArray();
		ulong[] allelesID = list.Select((ActiveGene g) => g.Allele0).Concat(list.Select((ActiveGene g) => g.Allele1)).ToArray();
		genome.ActivePhenotypes = GetAllActivePhenotypes(allelesID);
		(genome.DeformationValues, genome.GeneticsFloatEquipments) = GetActiveDeformationsAndFloatEquipmentsFromParents(parent0, parent1, childSex);
		return genome;
	}

	public Dictionary<ulong, ulong> GetPhenotypesFromCharacter(AssetCharacter assetCharacter)
	{
		if (assetCharacter == null)
		{
			return null;
		}
		string text = "GET PHENOTYPES FROM " + assetCharacter.Data.FullName + "\n";
		Genetics genetics = Settings.Get<Genetics>();
		Dictionary<ulong, ulong> dictionary = new Dictionary<ulong, ulong>();
		List<SaveDataCharacterEquipment> list = new List<SaveDataCharacterEquipment>(assetCharacter.GetCurrentCharacterModel().CurrentEquipment);
		list.AddRange(assetCharacter.Visual.Data.AutoEquipedEquipments);
		Trait[] traits = genetics.Traits;
		foreach (Trait trait in traits)
		{
			text = text + "TRAIT " + trait.DisplayName + "\n";
			bool flag = false;
			foreach (SaveDataCharacterEquipment item in list)
			{
				EquipmentItem equipmentPieceByGUID = EquipmentManager.Instance.GetEquipmentPieceByGUID(item.EquipmentGUID);
				if (equipmentPieceByGUID == null || equipmentPieceByGUID.GeneticsTags == null || !equipmentPieceByGUID.GeneticsTags.Contains(trait.AffectedEquipmentTag))
				{
					continue;
				}
				switch (trait.PhenotypeBehaviorType)
				{
				case PhenotypeBehaviorType.GlobalColor:
				{
					Color[] globalColorColors = GlobalColorManager.Instance.GetGlobalColorColors(assetCharacter, trait.GlobalColorTag, BodySides.Unspecified);
					if (trait.IsAsymmetric)
					{
						globalColorColors = GlobalColorManager.Instance.GetGlobalColorColors(assetCharacter, trait.GlobalColorTag, BodySides.Left);
					}
					Color color = globalColorColors[0];
					ulong guid2 = PAMColorToPhenotype(color, trait.GUID);
					Phenotype phenotype2 = genetics.GetPhenotypeByGUID(guid2);
					if (!phenotype2.IsGenetic)
					{
						phenotype2 = GetRandomNaturalPhenotypeAmongTrait(trait);
					}
					dictionary.Add(trait.GUID, phenotype2.GUID);
					flag = true;
					text = text + "found: " + equipmentPieceByGUID.DisplayName + ", global color phenotype: " + phenotype2.DisplayName + " \n";
					break;
				}
				case PhenotypeBehaviorType.Presence:
				{
					bool isChecked = EquipmentManager.Instance.IsAnyEquippedByGeneticsTagGUID(assetCharacter, trait.AffectedEquipmentTag);
					ulong guid3 = PAMPresenceToPhenotype(trait, isChecked);
					Phenotype phenotype3 = genetics.GetPhenotypeByGUID(guid3);
					if (!phenotype3.IsGenetic)
					{
						phenotype3 = GetRandomNaturalPhenotypeAmongTrait(trait);
					}
					dictionary.Add(trait.GUID, phenotype3.GUID);
					flag = true;
					text = text + "found: " + equipmentPieceByGUID.DisplayName + ", presence phenotype: " + phenotype3.DisplayName + " \n";
					break;
				}
				case PhenotypeBehaviorType.Equipments:
				{
					UlongAndGuid[] phenotypesReferences = trait.PhenotypesReferences;
					foreach (UlongAndGuid ulongAndGuid in phenotypesReferences)
					{
						Phenotype phenotypeByGUID = genetics.GetPhenotypeByGUID(ulongAndGuid);
						if (EquipmentManager.Instance.IsAnyEquippedByGeneticsTagGUID(assetCharacter, phenotypeByGUID.EquipmentTag))
						{
							ulong guid = PAMEquipmentToPhenotype(phenotypeByGUID.EquipmentTag);
							Phenotype phenotype = genetics.GetPhenotypeByGUID(guid);
							if (!phenotype.IsGenetic)
							{
								phenotype = GetRandomNaturalPhenotypeAmongTrait(trait);
							}
							dictionary.Add(trait.GUID, phenotype.GUID);
							flag = true;
							text = text + "found: " + equipmentPieceByGUID.DisplayName + ", equipment phenotype: " + phenotype.DisplayName + " \n";
							break;
						}
					}
					break;
				}
				}
				if (flag)
				{
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			switch (trait.PhenotypeBehaviorType)
			{
			case PhenotypeBehaviorType.GlobalColor:
			case PhenotypeBehaviorType.Equipments:
			{
				int num = UnityEngine.Random.Range(0, trait.PhenotypesReferences.Length);
				dictionary.Add(trait.GUID, trait.PhenotypesReferences[num]);
				text = text + "Randomized for trait " + trait.DisplayName + "\n";
				break;
			}
			case PhenotypeBehaviorType.Presence:
			{
				UlongAndGuid[] phenotypesReferences = trait.PhenotypesReferences;
				foreach (UlongAndGuid ulongAndGuid2 in phenotypesReferences)
				{
					if (!genetics.GetPhenotypeByGUID(ulongAndGuid2).IsPresent)
					{
						dictionary.Add(trait.GUID, ulongAndGuid2);
					}
				}
				text = text + "Absence of trait " + trait.DisplayName + "\n";
				break;
			}
			}
		}
		Logger<GeneticsManager>.GetLogger()?.LogMsg(text, "GetPhenotypesFromCharacter", 944, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\GeneticsManager.cs");
		return dictionary;
	}

	public ulong[] GetGeneticsGroupsForFloatTraits()
	{
		DeformationSliders deformationSliders = Settings.Get<DeformationSliders>();
		List<ulong> list = new List<ulong>();
		DeformationSlider[] sliders = deformationSliders.Sliders;
		foreach (DeformationSlider deformationSlider in sliders)
		{
			if (deformationSlider.GeneticsGroup != 0L && !list.Contains(deformationSlider.GeneticsGroup))
			{
				list.Add(deformationSlider.GeneticsGroup);
			}
		}
		return list.ToArray();
	}

	public ActiveDeformation[] GetDeformationsOLD(bool isParentRestricted)
	{
		List<ActiveDeformation> list = new List<ActiveDeformation>();
		DeformationSlider[] sliders = Settings.Get<DeformationSliders>().Sliders;
		foreach (DeformationSlider deformationSlider in sliders)
		{
			if ((deformationSlider.GeneticsFloatTraitType != 0L && !deformationSlider.IsSexTraitGenetics) || (deformationSlider.GeneticsSexRanges != 0L && deformationSlider.IsSexTraitGenetics))
			{
				float parent0Value = UnityEngine.Random.Range(0f, 1f);
				UnityEngine.Random.InitState(ParaTime.DateTimeNowTicks);
				float parent1Value = UnityEngine.Random.Range(0f, 1f);
				UnityEngine.Random.InitState(ParaTime.DateTimeNowTicks);
				ActiveDeformation activeDeformation = new ActiveDeformation
				{
					DeformationGUID = deformationSlider.GUID,
					IsSexTrait = deformationSlider.IsSexTraitGenetics,
					SexRanges = deformationSlider.GeneticsSexRanges,
					TraitTypeGUID = deformationSlider.GeneticsFloatTraitType,
					Parent0Value = parent0Value,
					Parent1Value = parent1Value
				};
				activeDeformation.RandomizeActiveValue(UnityEngine.Random.Range(0, 2), Sex.Custom, Sex.Custom, isParentRestricted, isParentRestricted);
				UnityEngine.Random.InitState(ParaTime.DateTimeNowTicks);
				list.Add(activeDeformation);
			}
		}
		return list.ToArray();
	}

	public ActiveDeformation[] GetActiveDeformationsFromCharacter(AssetCharacter assetCharacter)
	{
		List<ActiveDeformation> list = new List<ActiveDeformation>();
		DeformationSlider[] sliders = Settings.Get<DeformationSliders>().Sliders;
		foreach (DeformationSlider deformationSlider in sliders)
		{
			if ((deformationSlider.GeneticsFloatTraitType != 0L && !deformationSlider.IsSexTraitGenetics) || (deformationSlider.GeneticsSexRanges != 0L && deformationSlider.IsSexTraitGenetics))
			{
				ActiveDeformation item = new ActiveDeformation
				{
					DeformationGUID = deformationSlider.GUID,
					IsSexTrait = deformationSlider.IsSexTraitGenetics,
					SexRanges = deformationSlider.GeneticsSexRanges,
					TraitTypeGUID = deformationSlider.GeneticsFloatTraitType,
					ActiveValue = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(assetCharacter, deformationSlider.GUID)
				};
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public (ActiveDeformation[] deformations, ActiveEquipment[] equipments) GetActiveDeformationsAndFloatEquipmentsFromParents(Genome parent0, Genome parent1, Sex childSex)
	{
		List<ActiveDeformation> list = new List<ActiveDeformation>();
		DeformationSlider[] sliders = Settings.Get<DeformationSliders>().Sliders;
		int num = 0;
		DeformationSlider[] array = sliders;
		foreach (DeformationSlider deformationSlider in array)
		{
			if ((deformationSlider.GeneticsFloatTraitType != 0L && !deformationSlider.IsSexTraitGenetics) || (deformationSlider.GeneticsSexRanges != 0L && deformationSlider.IsSexTraitGenetics))
			{
				ActiveDeformation item = new ActiveDeformation
				{
					DeformationGUID = deformationSlider.GUID,
					IsSexTrait = deformationSlider.IsSexTraitGenetics,
					SexRanges = deformationSlider.GeneticsSexRanges,
					TraitTypeGUID = deformationSlider.GeneticsFloatTraitType,
					Parent0Value = parent0.DeformationValues[num].ActiveValue,
					Parent1Value = parent1.DeformationValues[num].ActiveValue
				};
				list.Add(item);
				num++;
			}
		}
		Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>();
		DeformationSliders deformationSliders = Settings.Get<DeformationSliders>();
		for (int j = 0; j < list.Count; j++)
		{
			ActiveDeformation activeDeformation = list[j];
			DeformationSlider deformationSliderByGUID = deformationSliders.GetDeformationSliderByGUID(activeDeformation.DeformationGUID);
			int num2 = UnityEngine.Random.Range(0, 2);
			if (deformationSliderByGUID.GeneticsGroup != 0L && !dictionary.ContainsKey(deformationSliderByGUID.GeneticsGroup))
			{
				dictionary.Add(deformationSliderByGUID.GeneticsGroup, num2);
			}
			int num3 = ((deformationSliderByGUID.GeneticsGroup == 0L) ? num2 : dictionary[deformationSliderByGUID.GeneticsGroup]);
			Sex sexParent = ((num3 == 0) ? parent0.ActiveSex.Sex : parent1.ActiveSex.Sex);
			activeDeformation.RandomizeActiveValue(num3, sexParent, childSex, isParent0Restricted: true, isParent1Restricted: true);
		}
		ulong[] geneticsGroupsForFloatTraits = GetGeneticsGroupsForFloatTraits();
		ActiveEquipment[] array2 = new ActiveEquipment[geneticsGroupsForFloatTraits.Length];
		for (int k = 0; k < geneticsGroupsForFloatTraits.Length; k++)
		{
			array2[k] = new ActiveEquipment
			{
				GeneticsTag = geneticsGroupsForFloatTraits[k],
				Parent0EquipmentGUID = parent0.GeneticsFloatEquipments[k].ActiveEquipmentGUID,
				Parent1EquipmentGUID = parent1.GeneticsFloatEquipments[k].ActiveEquipmentGUID
			};
			if (dictionary.ContainsKey(array2[k].GeneticsTag))
			{
				array2[k].ActiveEquipmentGUID = ((dictionary[array2[k].GeneticsTag] == 0) ? array2[k].Parent0EquipmentGUID : array2[k].Parent1EquipmentGUID);
			}
		}
		return (deformations: list.ToArray(), equipments: array2);
	}

	public ActiveEquipment[] GetActiveEquipmentFromCharacter(AssetCharacter assetCharacter)
	{
		ulong[] geneticsGroupsForFloatTraits = GetGeneticsGroupsForFloatTraits();
		List<SaveDataCharacterEquipment> list = new List<SaveDataCharacterEquipment>(assetCharacter.GetCurrentCharacterModel().CurrentEquipment);
		list.AddRange(assetCharacter.Visual.Data.AutoEquipedEquipments);
		ActiveEquipment[] array = new ActiveEquipment[geneticsGroupsForFloatTraits.Length];
		for (int i = 0; i < geneticsGroupsForFloatTraits.Length; i++)
		{
			ulong num = geneticsGroupsForFloatTraits[i];
			ActiveEquipment activeEquipment = new ActiveEquipment
			{
				GeneticsTag = num
			};
			foreach (SaveDataCharacterEquipment item in list)
			{
				EquipmentItem equipmentPieceByGUID = EquipmentManager.Instance.GetEquipmentPieceByGUID(item.EquipmentGUID);
				if (equipmentPieceByGUID != null && equipmentPieceByGUID.GeneticsTags != null && equipmentPieceByGUID.GeneticsTags.Contains(num))
				{
					activeEquipment.ActiveEquipmentGUID = equipmentPieceByGUID.GUID;
				}
			}
			array[i] = activeEquipment;
		}
		return array;
	}

	public GeneticsAllelesPossibilities GetPossibleAllelesFromPhenotype(ulong phenotypeGUID)
	{
		Genetics genetics = Settings.Get<Genetics>();
		Phenotype phenotypeByGUID = genetics.GetPhenotypeByGUID(phenotypeGUID);
		ulong[] array = new ulong[phenotypeByGUID.UsedAlleles.Length];
		List<ulong> list = new List<ulong>();
		List<ulong> list2 = new List<ulong>();
		for (int i = 0; i < phenotypeByGUID.UsedAlleles.Length; i++)
		{
			ulong item = (array[i] = phenotypeByGUID.UsedAlleles[i].AlleleGUID);
			if (phenotypeByGUID.UsedAlleles[i].IsForbidden)
			{
				list2.Add(item);
			}
			else
			{
				list.Add(item);
			}
		}
		Dictionary<ulong, List<ulong>> dictionary = new Dictionary<ulong, List<ulong>>();
		Dictionary<ulong, List<ulong>> dictionary2 = new Dictionary<ulong, List<ulong>>();
		ulong[] array2 = array;
		foreach (ulong num in array2)
		{
			Gene geneByAlleleGUID = genetics.GetGeneByAlleleGUID(num);
			if (!dictionary2.ContainsKey(geneByAlleleGUID.GUID))
			{
				dictionary2.Add(geneByAlleleGUID.GUID, new List<ulong>());
				ulong[] array3 = new ulong[geneByAlleleGUID.Alleles.Length];
				for (int k = 0; k < geneByAlleleGUID.Alleles.Length; k++)
				{
					array3[k] = geneByAlleleGUID.Alleles[k];
				}
				ulong[] array4 = array3;
				foreach (ulong item2 in array4)
				{
					if (!list2.Contains(item2))
					{
						dictionary2[geneByAlleleGUID.GUID].Add(item2);
					}
				}
			}
			if (!dictionary.ContainsKey(geneByAlleleGUID.GUID))
			{
				dictionary.Add(geneByAlleleGUID.GUID, new List<ulong>());
			}
			if (list.Contains(num))
			{
				dictionary[geneByAlleleGUID.GUID].Add(num);
			}
		}
		return new GeneticsAllelesPossibilities
		{
			PhenotypeGUID = phenotypeGUID,
			NeededAlleles = dictionary,
			OtherAlleles = dictionary2
		};
	}

	private Phenotype GetRandomNaturalPhenotypeAmongTrait(Trait trait)
	{
		List<Phenotype> list = new List<Phenotype>();
		Genetics genetics = Settings.Get<Genetics>();
		UlongAndGuid[] phenotypesReferences = trait.PhenotypesReferences;
		foreach (UlongAndGuid ulongAndGuid in phenotypesReferences)
		{
			Phenotype phenotypeByGUID = genetics.GetPhenotypeByGUID(ulongAndGuid);
			if (phenotypeByGUID.IsGenetic)
			{
				list.Add(phenotypeByGUID);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		return list[UnityEngine.Random.Range(0, list.Count)];
	}

	public List<List<Allele>> AllelesCombination(List<List<Allele>>[] geneList)
	{
		List<List<Allele>> list = geneList[0];
		for (int i = 1; i < geneList.Length; i++)
		{
			List<List<Allele>> obj = geneList[i];
			List<List<Allele>> list2 = new List<List<Allele>>();
			foreach (List<Allele> item2 in obj)
			{
				foreach (List<Allele> item3 in list)
				{
					List<Allele> item = item3.Concat(item2).ToList();
					list2.Add(item);
				}
			}
			list = list2;
		}
		return list;
	}

	public string ShowFloatDistributionOfFloatTraitType(FloatTraitType floatTraitType, float parent0Value, float parent1Value, int iterationsNumber = 1000, int rangesCount = 20)
	{
		string text = "";
		for (int i = 0; i < 2; i++)
		{
			text = text + "Parent " + i;
			int[] array = new int[rangesCount];
			float valueParent = ((i == 0) ? parent0Value : parent1Value);
			for (int j = 0; j < iterationsNumber; j++)
			{
				int num = Mathf.FloorToInt(RandomizeDeformationValue(valueParent, floatTraitType) * (float)rangesCount);
				if (num >= rangesCount)
				{
					array[rangesCount - 1]++;
				}
				else
				{
					array[num]++;
				}
			}
			float num2 = 1f / (float)rangesCount;
			for (int k = 0; k < array.Length; k++)
			{
				int num3 = array[k] * 100 / iterationsNumber;
				text = text + "\n" + ((float)k * num2).ToString("0.00") + "-" + ((float)k * num2 + num2).ToString("0.00") + ": " + num3;
				for (int l = 0; l < num3; l++)
				{
					text += "*";
				}
			}
		}
		Debug.Log(text);
		return text;
	}

	public string ShowParentsStats(List<Allele> Parent0Alleles, List<Allele> Parent1Alleles, Trait trait)
	{
		List<List<Allele[]>> list = new List<List<Allele[]>>();
		List<Allele[]> list2 = new List<Allele[]>();
		foreach (Allele Parent0Allele in Parent0Alleles)
		{
			foreach (Allele Parent1Allele in Parent1Alleles)
			{
				list2.Add(new Allele[2] { Parent0Allele, Parent1Allele });
			}
		}
		list.Add(list2);
		return GetParentStatsFromAllAlleles(list, trait);
	}

	public string ShowParentsStats(Genome genome, Trait trait)
	{
		Genetics genetics = Settings.Get<Genetics>();
		List<List<Allele[]>> list = new List<List<Allele[]>>();
		ulong[] genesParticipatingInTrait = genetics.GetGenesParticipatingInTrait(trait);
		for (int i = 0; i < genome.Genes.Length; i++)
		{
			ActiveGene activeGene = genome.Genes[i];
			if (!Enumerable.Contains(genesParticipatingInTrait, activeGene.GeneReferenceGUID))
			{
				continue;
			}
			List<Allele> obj = new List<Allele>
			{
				genetics.GetAlleleByGUID(activeGene.Parent0Allele0),
				genetics.GetAlleleByGUID(activeGene.Parent0Allele1)
			};
			List<Allele> list2 = new List<Allele>
			{
				genetics.GetAlleleByGUID(activeGene.Parent1Allele0),
				genetics.GetAlleleByGUID(activeGene.Parent1Allele1)
			};
			List<Allele[]> list3 = new List<Allele[]>();
			foreach (Allele item in obj)
			{
				foreach (Allele item2 in list2)
				{
					list3.Add(new Allele[2] { item, item2 });
				}
			}
			list.Add(list3);
		}
		return GetParentStatsFromAllAlleles(list, trait);
	}

	private string GetParentStatsFromAllAlleles(List<List<Allele[]>> allAlleles, Trait trait)
	{
		string text = "";
		Genetics genetics = Settings.Get<Genetics>();
		Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>();
		UlongAndGuid[] phenotypesReferences = trait.PhenotypesReferences;
		foreach (UlongAndGuid ulongAndGuid in phenotypesReferences)
		{
			Phenotype phenotypeByGUID = genetics.GetPhenotypeByGUID(ulongAndGuid);
			if (phenotypeByGUID.IsGenetic)
			{
				dictionary.Add(phenotypeByGUID.GUID, 0);
			}
		}
		if (allAlleles.Count != 0)
		{
			CreateCombinations(allAlleles, dictionary, trait);
			int num = dictionary.Values.Sum();
			foreach (KeyValuePair<ulong, int> item in dictionary)
			{
				int num2 = Mathf.RoundToInt(100f * (float)item.Value / (float)num);
				text = text + "\n" + genetics.GetPhenotypeByGUID(item.Key).DisplayName + " " + num2 + " %";
			}
		}
		return text;
	}

	private void CreateCombinations(List<List<Allele[]>> alleles, Dictionary<ulong, int> phenotypeCounting, Trait trait)
	{
		foreach (Allele[] item in alleles[0])
		{
			List<Allele[]> list = new List<Allele[]>();
			list.Add(item);
			CreateCombinationsRecursively(alleles, list, 1, phenotypeCounting, trait);
		}
	}

	private void CreateCombinationsRecursively(List<List<Allele[]>> alleles, List<Allele[]> allelesCombinaison, int currentIndex, Dictionary<ulong, int> phenotypeCounting, Trait trait)
	{
		if (currentIndex >= alleles.Count)
		{
			List<ulong> list = new List<ulong>();
			foreach (Allele[] item in allelesCombinaison)
			{
				foreach (Allele allele in item)
				{
					list.Add(allele.GUID);
				}
			}
			Phenotype resultPhenotype = Instance.GetResultPhenotype(trait, list.ToArray());
			phenotypeCounting[resultPhenotype.GUID]++;
			return;
		}
		foreach (Allele[] item2 in alleles[currentIndex])
		{
			List<Allele[]> list2 = new List<Allele[]>();
			list2.AddRange(allelesCombinaison);
			list2.Add(item2);
			CreateCombinationsRecursively(alleles, list2, currentIndex + 1, phenotypeCounting, trait);
		}
	}

	private int GetFloatTraitRangeIndexFromSex(Sex sex, float value, FloatTraitRangesForAllSexes rangesForAllSexes)
	{
		Float2AndGuid[] array = new Float2AndGuid[rangesForAllSexes.RangesF.Length];
		switch (sex)
		{
		case Sex.Female:
			array = rangesForAllSexes.RangesF;
			break;
		case Sex.Male:
			array = rangesForAllSexes.RangesM;
			break;
		case Sex.Custom:
		{
			for (int i = 0; i < rangesForAllSexes.RangesF.Length; i++)
			{
				int num = 1 / rangesForAllSexes.RangesF.Length;
				array[i] = new float2(i * num, i * num + num);
			}
			break;
		}
		}
		for (int j = 0; j < array.Length; j++)
		{
			if (value >= array[j].Value.x && value <= array[j].Value.y)
			{
				return j;
			}
		}
		return UnityEngine.Random.Range(0, array.Length);
	}
}
