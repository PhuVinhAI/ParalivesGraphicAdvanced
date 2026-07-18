using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

[Serializable]
public class Genome
{
	public ulong SpeciesReferenceID;

	public ActiveGene[] Genes;

	public ActiveDeformation[] DeformationValues;

	public ActiveEquipment[] GeneticsFloatEquipments;

	public ActiveSex ActiveSex;

	public Dictionary<ulong, ulong> ActivePhenotypes { get; set; }

	public int LastGenomeToEquipmentDirtyIndex { get; set; }

	public bool IsGenomeValid()
	{
		Genetics genetics = Settings.Get<Genetics>();
		ulong[] genesBySpeciesGUID = GetGenesBySpeciesGUID(SpeciesReferenceID);
		ulong[] array = Genes.Select((ActiveGene g) => g.GeneReferenceGUID).ToArray();
		ulong[] array2 = genesBySpeciesGUID;
		foreach (ulong geneInSettingsGUID in array2)
		{
			Gene geneByGUID = genetics.GetGeneByGUID(geneInSettingsGUID);
			if (Enumerable.Contains(array, geneInSettingsGUID))
			{
				ActiveGene[] array3 = Genes.Where((ActiveGene g) => g.GeneReferenceGUID == geneInSettingsGUID).ToArray();
				if (geneByGUID.CopyNumber != array3.Length)
				{
					return false;
				}
				continue;
			}
			return false;
		}
		array2 = array;
		foreach (ulong value in array2)
		{
			if (!Enumerable.Contains(genesBySpeciesGUID, value))
			{
				return false;
			}
		}
		return true;
	}

	private ulong[] GetGenesBySpeciesGUID(ulong speciesGUID)
	{
		List<ulong> list = new List<ulong>();
		Gene[] genes = Settings.Get<Genetics>().Genes;
		foreach (Gene gene in genes)
		{
			UlongAndGuid[] species = gene.Species;
			for (int j = 0; j < species.Length; j++)
			{
				if (species[j] == speciesGUID)
				{
					list.Add(gene.GUID);
				}
			}
		}
		return list.ToArray();
	}

	public void RepairGeneBlueprint(ulong speciesID)
	{
		SpeciesReferenceID = speciesID;
		List<ActiveGene> list = Genes.ToList();
		Genetics genetics = Settings.Get<Genetics>();
		ulong[] genesBySpeciesGUID = GetGenesBySpeciesGUID(speciesID);
		ulong[] source = Genes.Select((ActiveGene g) => g.GeneReferenceGUID).ToArray();
		ActiveGene[] genes = Genes;
		foreach (ActiveGene activeGene in genes)
		{
			if (!Enumerable.Contains(genesBySpeciesGUID, activeGene.GeneReferenceGUID))
			{
				list.Remove(activeGene);
			}
		}
		Genes = list.ToArray();
		ulong[] array = genesBySpeciesGUID;
		foreach (ulong geneInDataGUID in array)
		{
			Gene geneByGUID = genetics.GetGeneByGUID(geneInDataGUID);
			if (Enumerable.Contains(source, geneInDataGUID))
			{
				ActiveGene[] array2 = Genes.Where((ActiveGene g) => g.GeneReferenceGUID == geneInDataGUID).ToArray();
				if (geneByGUID.CopyNumber < array2.Length)
				{
					int num2 = array2.Length - geneByGUID.CopyNumber;
					for (int num3 = 0; num3 < num2; num3++)
					{
						ActiveGene item = Genes.Where((ActiveGene g) => g.GeneReferenceGUID == geneInDataGUID).LastOrDefault();
						List<ActiveGene> list2 = Genes.ToList();
						list2.Remove(item);
						Genes = list2.ToArray();
					}
				}
				else if (geneByGUID.CopyNumber > array2.Length)
				{
					InitNewGeneCopyToGenome(geneByGUID.CopyNumber - array2.Length, geneInDataGUID);
				}
			}
			else
			{
				InitNewGeneCopyToGenome(geneByGUID.CopyNumber, geneInDataGUID);
			}
		}
		UpdatePhenotypeFromAllelesOLD();
		List<ActiveDeformation> list3 = DeformationValues.ToList();
		ActiveDeformation[] deformationsOLD = GeneticsManager.Instance.GetDeformationsOLD(isParentRestricted: true);
		ulong[] source2 = DeformationValues.Select((ActiveDeformation s) => s.DeformationGUID).ToArray();
		ActiveDeformation[] deformationValues = DeformationValues;
		foreach (ActiveDeformation activeDeformation in deformationValues)
		{
			if (!deformationsOLD.Select((ActiveDeformation d) => d.DeformationGUID).Contains(activeDeformation.DeformationGUID))
			{
				list3.Remove(activeDeformation);
			}
		}
		for (int num4 = 0; num4 < deformationsOLD.Length; num4++)
		{
			ActiveDeformation activeDeformation2 = deformationsOLD[num4];
			if (!Enumerable.Contains(source2, activeDeformation2.DeformationGUID))
			{
				list3.Insert(num4, activeDeformation2);
			}
		}
		DeformationValues = list3.ToArray();
	}

	private void InitNewGeneCopyToGenome(int copyNumberToAdd, ulong geneReferenceID)
	{
		List<ActiveGene> list = Genes.ToList();
		Gene geneByGUID = Settings.Get<Genetics>().GetGeneByGUID(geneReferenceID);
		int index = Genes.Length;
		for (int i = 0; i < Genes.Length; i++)
		{
			if (Genes[i].GeneReferenceGUID == geneReferenceID)
			{
				index = i + 1;
			}
		}
		for (int j = 0; j < copyNumberToAdd; j++)
		{
			UlongAndGuid[] alleles = geneByGUID.Alleles;
			int num = Mathf.RoundToInt(UnityEngine.Random.Range(0f, alleles.Length - 1));
			int num2 = Mathf.RoundToInt(UnityEngine.Random.Range(0f, alleles.Length - 1));
			list.Insert(index, new ActiveGene
			{
				GeneReferenceGUID = geneByGUID.GUID,
				Allele0 = alleles[num],
				Allele1 = alleles[num2]
			});
		}
		Genes = list.ToArray();
	}

	public void ChangeActiveAllele(int geneIndex, int parentIndex, ulong alleleID)
	{
		Logger<Genome>.GetLogger()?.LogMsg($"Change active allele for parent {parentIndex}", "ChangeActiveAllele", 403, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Genome.cs");
		Genes[geneIndex].SetActiveAllele(parentIndex, alleleID);
		UpdatePhenotypeFromAllelesOLD();
	}

	public void UpdatePhenotypeFromAllelesOLD()
	{
		ulong[] allelesID = Genes.Select((ActiveGene g) => g.Allele0).Concat(Genes.Select((ActiveGene g) => g.Allele1)).ToArray();
		ActivePhenotypes = GeneticsManager.Instance.GetAllActivePhenotypes(allelesID);
	}

	public void DebugPrintTraits()
	{
		Genetics genetics = Settings.Get<Genetics>();
		Trait[] traits = Settings.Get<Genetics>().Traits;
		string text = "";
		List<ulong> list = new List<ulong>();
		List<ulong> list2 = new List<ulong>();
		ActiveGene[] genes = Genes;
		foreach (ActiveGene activeGene in genes)
		{
			list.Add(activeGene.Parent0Allele0);
			list.Add(activeGene.Parent0Allele1);
			list2.Add(activeGene.Parent1Allele0);
			list2.Add(activeGene.Parent1Allele1);
		}
		Trait[] array = traits;
		foreach (Trait trait in array)
		{
			text = text + "-------- TRAIT " + trait.DisplayName + " : ";
			string text2 = "P0: ";
			string text3 = "P1: ";
			string text4 = "CHILD: ";
			genes = Genes;
			foreach (ActiveGene activeGene2 in genes)
			{
				Gene geneByGUID = genetics.GetGeneByGUID(activeGene2.GeneReferenceGUID);
				if (GeneticsManager.Instance.IsGeneParticipatingToTrait(geneByGUID.GUID, trait.GUID))
				{
					text2 = text2 + genetics.GetAlleleByGUID(activeGene2.Parent0Allele0)?.DisplayName + " " + genetics.GetAlleleByGUID(activeGene2.Parent0Allele1)?.DisplayName + " ";
					text3 = text3 + genetics.GetAlleleByGUID(activeGene2.Parent1Allele0)?.DisplayName + " " + genetics.GetAlleleByGUID(activeGene2.Parent1Allele1)?.DisplayName + " ";
					text4 = text4 + genetics.GetAlleleByGUID(activeGene2.Allele0)?.DisplayName + " " + genetics.GetAlleleByGUID(activeGene2.Allele1)?.DisplayName + " ";
				}
			}
			Phenotype resultPhenotype = GeneticsManager.Instance.GetResultPhenotype(trait, list.ToArray());
			text2 += ((resultPhenotype == null) ? "(UNKNOWN PHENOTYPE)" : ("(" + resultPhenotype.DisplayName + ")"));
			Phenotype resultPhenotype2 = GeneticsManager.Instance.GetResultPhenotype(trait, list2.ToArray());
			text3 += ((resultPhenotype2 == null) ? "(UNKNOWN PHENOTYPE)" : ("(" + resultPhenotype2.DisplayName + ")"));
			text4 += (ActivePhenotypes.ContainsKey(trait.GUID) ? ("(" + genetics.GetPhenotypeByGUID(ActivePhenotypes[trait.GUID]).DisplayName + ")") : "(UNKNOWN PHENOTYPE)");
			text = text + text2 + "\n" + text3 + "\n" + text4 + "\n\n";
		}
		Debug.Log(text);
	}

	public void DebugPrintGenes()
	{
		string text = "GENES\n";
		Genetics genetics = Settings.Get<Genetics>();
		ActiveGene[] genes = Genes;
		foreach (ActiveGene activeGene in genes)
		{
			text = text + genetics.GetGeneByGUID(activeGene.GeneReferenceGUID).DisplayName + " A0 " + genetics.GetAlleleByGUID(activeGene.Allele0).DisplayName + " A1 " + genetics.GetAlleleByGUID(activeGene.Allele1).DisplayName + " \n";
		}
		Debug.Log(text);
	}

	public void DebugPrintGenes(ulong traitID)
	{
		Genetics genetics = Settings.Get<Genetics>();
		List<ulong> list = new List<ulong>();
		UlongAndGuid[] phenotypesReferences = genetics.GetTraitByGUID(traitID).PhenotypesReferences;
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
				if (!list.Contains(geneByAlleleGUID.GUID))
				{
					list.Add(geneByAlleleGUID.GUID);
				}
			}
		}
		string text = "Phenotype" + genetics.GetPhenotypeByGUID(ActivePhenotypes[traitID]).DisplayName + "\n";
		foreach (ulong item in list)
		{
			text = text + genetics.GetGeneByGUID(item).DisplayName + "\n";
			ActiveGene[] genes = Genes;
			foreach (ActiveGene activeGene in genes)
			{
				if (activeGene.GeneReferenceGUID == item)
				{
					text = text + "Parent 0: " + genetics.GetAlleleByGUID(activeGene.Parent0Allele0).DisplayName + " " + genetics.GetAlleleByGUID(activeGene.Parent0Allele1).DisplayName + " > " + genetics.GetAlleleByGUID(activeGene.Allele0).DisplayName + "\n";
					text = text + "Parent 1: " + genetics.GetAlleleByGUID(activeGene.Parent1Allele0).DisplayName + " " + genetics.GetAlleleByGUID(activeGene.Parent1Allele1).DisplayName + " > " + genetics.GetAlleleByGUID(activeGene.Allele1).DisplayName + "\n";
				}
			}
		}
		Debug.Log(text);
	}
}
