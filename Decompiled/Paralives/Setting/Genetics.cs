using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class Genetics : SettingBase
{
	public Trait[] Traits;

	public Phenotype[] AllPhenotypes;

	public FloatTraitType[] FloatTraitTypes;

	public Gene[] Genes;

	public Allele[] AllAlleles;

	public GeneticsTag[] AllTags;

	public FloatTraitRangesForAllSexes[] AllFloatTraitRanges;

	public WeightedBodyPreset[] BodyPresetFeminine;

	public WeightedBodyPreset[] BodyPresetMasculine;

	[SettingItemReference(typeof(Genders), "AllGenders", true)]
	public ulong GenderAssignedToFeminine;

	[SettingItemReference(typeof(Genders), "AllGenders", true)]
	public ulong GenderAssignedToMasculine;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public ulong TagEquipmentFeminine;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public ulong TagEquipmentMasculine;

	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public UlongAndGuid[] TagsOfEquipmentsToGetFromRandomizedPremade;

	[SettingItemReference(typeof(LifeStages), "AllLifeStages", true)]
	public ulong DefaultLifestageOfChildCreatedInPAM;

	[Header("Test Genome")]
	[InspectorColor("#6CBDBD")]
	public TestGenome TestedGenome;

	[InspectorColor("#6CBDBD")]
	public Action ActionApplyVisualBasedOnGenome;

	[InspectorColor("#6CBDBD")]
	public Action ActionGetGenomeBasedOnVisual;

	[InspectorColor("#6CBDBD")]
	public Action ActionSetGenome;

	[InspectorColor("#6CBDBD")]
	public TestGenome TestGenomeParent0;

	[InspectorColor("#6CBDBD")]
	public TestGenome TestGenomeParent1;

	[Header("Test statistics for traits from parents")]
	[InspectorColor("#6CBDBD")]
	public bool TestFloatTrait;

	[InspectorColor("#6CBDBD")]
	[VisibilityBasedOnBoolField("TestFloatTrait", false)]
	[SettingItemReference(typeof(Genetics), "Traits", true)]
	public ulong TraitToTestStats;

	[InspectorColor("#6CBDBD")]
	[VisibilityBasedOnBoolField("TestFloatTrait", false)]
	public Action ActionChangeTraitStats;

	[InspectorColor("#6CBDBD")]
	[VisibilityBasedOnBoolField("TestFloatTrait", false)]
	public ActiveGeneInControlPanel[] GenesToTestStats0;

	[InspectorColor("#6CBDBD")]
	[VisibilityBasedOnBoolField("TestFloatTrait", false)]
	public ActiveGeneInControlPanel[] GenesToTestStats1;

	[InspectorColor("#6CBDBD")]
	[VisibilityBasedOnBoolField("TestFloatTrait", true)]
	[SettingItemReference(typeof(Genetics), "FloatTraitTypes", true)]
	public ulong FloatTraitTypeToTestStats;

	[InspectorColor("#6CBDBD")]
	[VisibilityBasedOnBoolField("TestFloatTrait", true)]
	public float2 DeformationsToTestStats;

	[InspectorColor("#6CBDBD")]
	public Action ActionTestTraitStats;

	[Header("Test Color Algorithm")]
	[InspectorColor("#6CBDBD")]
	[SettingItemReference(typeof(Genetics), "Traits", true)]
	public ulong TraitToTestColor;

	[InspectorColor("#6CBDBD")]
	public Color ColorToTest;

	[InspectorColor("#6CBDBD")]
	public ColorAlgorithmTestResult ClosestColorLAB = new ColorAlgorithmTestResult
	{
		Color = Color.black
	};

	[InspectorColor("#6CBDBD")]
	public ColorAlgorithmTestResult ClosestColorRGB = new ColorAlgorithmTestResult
	{
		Color = Color.black
	};

	[InspectorColor("#6CBDBD")]
	public ColorAlgorithmTestResult ClosestColorHSV = new ColorAlgorithmTestResult
	{
		Color = Color.black
	};

	public override void OnCompiled()
	{
		TestedGenome = null;
	}

	public override void UpdateWhenDirty()
	{
		UpdateColorAlgorithmTest();
	}

	public override void Start()
	{
	}

	private void UpdateColorAlgorithmTest()
	{
		Trait traitByGUID = GetTraitByGUID(TraitToTestColor);
		if (traitByGUID == null || (traitByGUID.PhenotypeBehaviorType != PhenotypeBehaviorType.Color && traitByGUID.PhenotypeBehaviorType != PhenotypeBehaviorType.GlobalColor))
		{
			return;
		}
		Dictionary<ulong, Color[]> presetPhenotypeColors = UIGeneticsColorUtils.CreatePalette(traitByGUID.PhenotypesReferences.ToUlongArray());
		ClosestColor closestColor = UIGeneticsColorUtils.FindClosestColor(ColorToTest, presetPhenotypeColors, ColorSpace.LAB);
		ClosestColor closestColor2 = UIGeneticsColorUtils.FindClosestColor(ColorToTest, presetPhenotypeColors, ColorSpace.RGB);
		ClosestColor closestColor3 = UIGeneticsColorUtils.FindClosestColor(ColorToTest, presetPhenotypeColors, ColorSpace.HSV);
		ClosestColorLAB.Color = closestColor.Color;
		ClosestColorRGB.Color = closestColor2.Color;
		ClosestColorHSV.Color = closestColor3.Color;
		UlongAndGuid[] phenotypesReferences = traitByGUID.PhenotypesReferences;
		foreach (UlongAndGuid ulongAndGuid in phenotypesReferences)
		{
			Phenotype phenotypeByGUID = GetPhenotypeByGUID(ulongAndGuid);
			if (ulongAndGuid == closestColor.PhenotypeID)
			{
				ClosestColorLAB.PhenotypeName = phenotypeByGUID.DisplayName;
			}
			if (ulongAndGuid == closestColor2.PhenotypeID)
			{
				ClosestColorRGB.PhenotypeName = phenotypeByGUID.DisplayName;
			}
			if (ulongAndGuid == closestColor3.PhenotypeID)
			{
				ClosestColorHSV.PhenotypeName = phenotypeByGUID.DisplayName;
			}
		}
	}

	private void InitActions()
	{
		ActionApplyVisualBasedOnGenome = delegate
		{
		};
		ActionGetGenomeBasedOnVisual = delegate
		{
		};
		ActionSetGenome = delegate
		{
		};
		ActionChangeTraitStats = delegate
		{
		};
		ActionTestTraitStats = delegate
		{
			string text = "";
			string text2 = "";
			if (TestFloatTrait)
			{
				FloatTraitType floatTraitTypeByGUID = GetFloatTraitTypeByGUID(FloatTraitTypeToTestStats);
				if (floatTraitTypeByGUID == null)
				{
					return;
				}
				text = GeneticsManager.Instance.ShowFloatDistributionOfFloatTraitType(floatTraitTypeByGUID, DeformationsToTestStats[0], DeformationsToTestStats[1]);
				text2 = floatTraitTypeByGUID.DisplayName;
			}
			else
			{
				Trait traitByGUID = GetTraitByGUID(TraitToTestStats);
				if (traitByGUID == null)
				{
					return;
				}
				List<Allele> list = new List<Allele>();
				List<Allele> list2 = new List<Allele>();
				ActiveGeneInControlPanel[] genesToTestStats = GenesToTestStats0;
				foreach (ActiveGeneInControlPanel activeGeneInControlPanel in genesToTestStats)
				{
					list.Add(GetAlleleByGUID(activeGeneInControlPanel.Allele0));
					list.Add(GetAlleleByGUID(activeGeneInControlPanel.Allele1));
				}
				genesToTestStats = GenesToTestStats1;
				foreach (ActiveGeneInControlPanel activeGeneInControlPanel2 in genesToTestStats)
				{
					list2.Add(GetAlleleByGUID(activeGeneInControlPanel2.Allele0));
					list2.Add(GetAlleleByGUID(activeGeneInControlPanel2.Allele1));
				}
				text = GeneticsManager.Instance.ShowParentsStats(list, list2, traitByGUID);
				text2 = traitByGUID.DisplayName;
			}
			UI.Get<UIPrompt>().ShowOk(text2, text, null, 0uL);
		};
		Trait[] traits = Traits;
		foreach (Trait trait in traits)
		{
			trait.ActionShowPunnetSquare = delegate
			{
				UI.Get<UIGeneticsPunnetTest>().ShowTrait(trait);
			};
		}
	}

	private void InitTestGenome()
	{
	}

	private TestGenome UpdateTestGenomeFromData(Genome dataGenome)
	{
		List<ActiveGeneInControlPanel> list = new List<ActiveGeneInControlPanel>();
		ActiveGene[] genes = dataGenome.Genes;
		foreach (ActiveGene activeGene in genes)
		{
			if (GetGeneByGUID(activeGene.GeneReferenceGUID) != null)
			{
				list.Add(new ActiveGeneInControlPanel
				{
					GeneGUID = activeGene.GeneReferenceGUID,
					Allele0 = activeGene.Allele0,
					Allele1 = activeGene.Allele1
				});
			}
		}
		return new TestGenome
		{
			Genes = list.ToArray()
		};
	}

	public Trait GetTraitByGUID(ulong guid)
	{
		Trait[] traits = Traits;
		foreach (Trait trait in traits)
		{
			if (trait.GUID == guid)
			{
				return trait;
			}
		}
		return null;
	}

	public Trait GetTraitByPhenotypeGUID(ulong phenotypeGuid)
	{
		Trait[] traits = Traits;
		foreach (Trait trait in traits)
		{
			UlongAndGuid[] phenotypesReferences = trait.PhenotypesReferences;
			for (int j = 0; j < phenotypesReferences.Length; j++)
			{
				if (phenotypesReferences[j] == phenotypeGuid)
				{
					return trait;
				}
			}
		}
		return null;
	}

	public Phenotype GetPhenotypeByGUID(ulong guid)
	{
		Phenotype[] allPhenotypes = AllPhenotypes;
		foreach (Phenotype phenotype in allPhenotypes)
		{
			if (phenotype.GUID == guid)
			{
				return phenotype;
			}
		}
		return null;
	}

	public Phenotype GetPhenotypeByGUID(ulong traitGuid, ulong phenotypeGuid)
	{
		Trait[] traits = Traits;
		foreach (Trait trait in traits)
		{
			if (trait.GUID != traitGuid)
			{
				continue;
			}
			UlongAndGuid[] phenotypesReferences = trait.PhenotypesReferences;
			foreach (UlongAndGuid ulongAndGuid in phenotypesReferences)
			{
				if (ulongAndGuid == phenotypeGuid)
				{
					return GetPhenotypeByGUID(ulongAndGuid);
				}
			}
		}
		return null;
	}

	public Gene GetGeneByGUID(ulong guid)
	{
		Gene[] genes = Genes;
		foreach (Gene gene in genes)
		{
			if (gene.GUID == guid)
			{
				return gene;
			}
		}
		return null;
	}

	public Allele GetAlleleByGUID(ulong guid)
	{
		Allele[] allAlleles = AllAlleles;
		foreach (Allele allele in allAlleles)
		{
			if (allele.GUID == guid)
			{
				return allele;
			}
		}
		return null;
	}

	public FloatTraitType GetFloatTraitTypeByGUID(ulong guid)
	{
		FloatTraitType[] floatTraitTypes = FloatTraitTypes;
		foreach (FloatTraitType floatTraitType in floatTraitTypes)
		{
			if (floatTraitType.GUID == guid)
			{
				return floatTraitType;
			}
		}
		return null;
	}

	public FloatTraitRangesForAllSexes GetFloatTraitRangesByGUID(ulong guid)
	{
		FloatTraitRangesForAllSexes[] allFloatTraitRanges = AllFloatTraitRanges;
		foreach (FloatTraitRangesForAllSexes floatTraitRangesForAllSexes in allFloatTraitRanges)
		{
			if (floatTraitRangesForAllSexes.GUID == guid)
			{
				return floatTraitRangesForAllSexes;
			}
		}
		return null;
	}

	public Gene GetGeneByAlleleGUID(ulong alleleGuid)
	{
		Gene[] genes = Genes;
		foreach (Gene gene in genes)
		{
			UlongAndGuid[] alleles = gene.Alleles;
			for (int j = 0; j < alleles.Length; j++)
			{
				if (alleles[j] == alleleGuid)
				{
					return gene;
				}
			}
		}
		return null;
	}

	public Gene[] GetGenesBySpeciesGUID(ulong speciesGuid)
	{
		List<Gene> list = new List<Gene>();
		Gene[] genes = Genes;
		foreach (Gene gene in genes)
		{
			UlongAndGuid[] species = gene.Species;
			for (int j = 0; j < species.Length; j++)
			{
				if (species[j] == speciesGuid)
				{
					list.Add(gene);
				}
			}
		}
		return list.ToArray();
	}

	public ulong[] GetGenesParticipatingInTrait(Trait trait)
	{
		List<ulong> list = new List<ulong>();
		UlongAndGuid[] phenotypesReferences = trait.PhenotypesReferences;
		foreach (UlongAndGuid ulongAndGuid in phenotypesReferences)
		{
			Phenotype phenotypeByGUID = GetPhenotypeByGUID(ulongAndGuid);
			if (!phenotypeByGUID.IsGenetic)
			{
				continue;
			}
			UsedAllele[] usedAlleles = phenotypeByGUID.UsedAlleles;
			foreach (UsedAllele usedAllele in usedAlleles)
			{
				ulong gUID = GetGeneByAlleleGUID(usedAllele.AlleleGUID).GUID;
				if (!list.Contains(gUID))
				{
					list.Add(gUID);
				}
			}
		}
		return list.ToArray();
	}

	public GeneticsTag GetGeneticsTagByGUID(ulong guid)
	{
		GeneticsTag[] allTags = AllTags;
		foreach (GeneticsTag geneticsTag in allTags)
		{
			if (geneticsTag.GUID == guid)
			{
				return geneticsTag;
			}
		}
		return null;
	}

	public ulong[] GetSwatchesGUIDOfPhenotype(ulong phenotypeGUID)
	{
		Trait[] traits = Traits;
		foreach (Trait trait in traits)
		{
			UlongAndGuid[] phenotypesReferences = trait.PhenotypesReferences;
			foreach (UlongAndGuid ulongAndGuid in phenotypesReferences)
			{
				if (!(phenotypeGUID == ulongAndGuid))
				{
					continue;
				}
				List<Swatch> allSwatchesForGroup = SwatchManager.Instance.GetAllSwatchesForGroup(trait.SwatchGroup);
				List<ulong> list = new List<ulong>();
				foreach (Swatch item in allSwatchesForGroup)
				{
					if (item.Phenotype == phenotypeGUID)
					{
						list.Add(item.GUID);
					}
				}
				return list.ToArray();
			}
		}
		return null;
	}
}
