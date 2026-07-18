using System;
using Setting;
using UnityEngine;

[Serializable]
public class ActiveGene
{
	public ulong GeneReferenceGUID;

	public ulong Parent0Allele0;

	public ulong Parent0Allele1;

	public ulong Parent1Allele0;

	public ulong Parent1Allele1;

	public ulong Allele0;

	public ulong Allele1;

	public void SetActiveAllele(int alleleIndex, ulong alleleGUID)
	{
		if (alleleIndex == 0)
		{
			Allele0 = alleleGUID;
		}
		else
		{
			Allele1 = alleleGUID;
		}
	}

	public void SetParentAlleles(int parentIndex, ulong allele0, ulong allele1)
	{
		if (parentIndex == 0)
		{
			Parent0Allele0 = allele0;
			Parent0Allele1 = allele1;
		}
		else
		{
			Parent1Allele0 = allele0;
			Parent1Allele1 = allele1;
		}
	}

	public void RandomizeAlleleValue(int alleleIndex, bool fromParents = false)
	{
		if (fromParents)
		{
			int num = UnityEngine.Random.Range(0, 2);
			if (alleleIndex == 0)
			{
				Allele0 = ((num == 0) ? Parent0Allele0 : Parent0Allele1);
			}
			else
			{
				Allele1 = ((num == 0) ? Parent1Allele0 : Parent1Allele1);
			}
			return;
		}
		UlongAndGuid[] alleles = Settings.Get<Genetics>().GetGeneByGUID(GeneReferenceGUID).Alleles;
		int num2 = UnityEngine.Random.Range(0, alleles.Length);
		if (alleleIndex == 0)
		{
			Allele0 = alleles[num2];
		}
		else
		{
			Allele1 = alleles[num2];
		}
	}

	public void SetParentAllelesFromCurrentAlleles()
	{
		Genetics genetics = Settings.Get<Genetics>();
		int num = UnityEngine.Random.Range(0, 2);
		int num2 = UnityEngine.Random.Range(0, 2);
		UlongAndGuid[] alleles = genetics.GetGeneByGUID(GeneReferenceGUID).Alleles;
		ulong value = alleles[UnityEngine.Random.Range(0, alleles.Length)].Value;
		ulong value2 = alleles[UnityEngine.Random.Range(0, alleles.Length)].Value;
		Parent0Allele0 = ((num == 0) ? Allele0 : value);
		Parent0Allele1 = ((num == 1) ? Allele0 : value);
		Parent1Allele0 = ((num2 == 0) ? Allele1 : value2);
		Parent1Allele1 = ((num2 == 1) ? Allele1 : value2);
	}
}
