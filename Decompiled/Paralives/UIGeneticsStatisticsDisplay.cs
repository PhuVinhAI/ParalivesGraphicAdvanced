using System.Collections.Generic;
using System.Linq;
using Setting;
using TMPro;
using UnityEngine;

public class UIGeneticsStatisticsDisplay : UIWindow
{
	public TextMeshProUGUI PhenotypeStatsItemModel;

	private List<GameObject> _loadedPhenotypeStatsItem;

	private Trait _trait;

	public void ShowPhenotypesPercentage(Genome genome, Trait trait, RectTransform spawnTransform)
	{
		_loadedPhenotypeStatsItem = new List<GameObject>();
		_trait = trait;
		base.transform.position = new Vector3(spawnTransform.position.x, spawnTransform.position.y, base.transform.position.z);
		PhenotypeStatsItemModel.gameObject.SetActive(value: false);
		ShowParentsStats(genome, trait);
		base.Show();
	}

	public void ShowFloatDistribution(ActiveDeformation activeDeformation, RectTransform spawnTransform, int iterationsNumber = 1000, int rangesCount = 20)
	{
		_loadedPhenotypeStatsItem = new List<GameObject>();
		base.transform.position = new Vector3(spawnTransform.position.x, spawnTransform.position.y, base.transform.position.z);
		PhenotypeStatsItemModel.gameObject.SetActive(value: false);
		_loadedPhenotypeStatsItem = new List<GameObject>();
		DebugDeformationValues(activeDeformation, iterationsNumber, rangesCount);
		base.Show();
	}

	public void DebugDeformationValues(ActiveDeformation activeDeformation, int iterationsNumber, int rangesCount)
	{
		GeneticsManager instance = GeneticsManager.Instance;
		FloatTraitType floatTraitTypeByGUID = Settings.Get<Genetics>().GetFloatTraitTypeByGUID(activeDeformation.TraitTypeGUID);
		for (int i = 0; i < 2; i++)
		{
			TextMeshProUGUI textMeshProUGUI = Object.Instantiate(PhenotypeStatsItemModel, PhenotypeStatsItemModel.transform.parent);
			textMeshProUGUI.text = "Parent " + i;
			textMeshProUGUI.gameObject.SetActive(value: true);
			_loadedPhenotypeStatsItem.Add(textMeshProUGUI.gameObject);
			int[] array = new int[rangesCount];
			float valueParent = ((i == 0) ? activeDeformation.Parent0Value : activeDeformation.Parent1Value);
			for (int j = 0; j < iterationsNumber; j++)
			{
				int num = Mathf.FloorToInt(instance.RandomizeDeformationValue(valueParent, floatTraitTypeByGUID) * (float)rangesCount);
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
				TextMeshProUGUI textMeshProUGUI2 = Object.Instantiate(PhenotypeStatsItemModel, PhenotypeStatsItemModel.transform.parent);
				int num3 = array[k] * 100 / iterationsNumber;
				textMeshProUGUI2.text = ((float)k * num2).ToString("0.00") + "-" + ((float)k * num2 + num2).ToString("0.00") + ": " + num3;
				for (int l = 0; l < num3; l++)
				{
					textMeshProUGUI2.text += "*";
				}
				textMeshProUGUI2.fontSize = 15f;
				textMeshProUGUI2.gameObject.SetActive(value: true);
				_loadedPhenotypeStatsItem.Add(textMeshProUGUI2.gameObject);
			}
		}
	}

	public void ShowParentsStats(Genome genome, Trait trait)
	{
		Genetics genetics = Settings.Get<Genetics>();
		List<List<Allele[]>> list = new List<List<Allele[]>>();
		ulong[] genesParticipatingInTrait = genetics.GetGenesParticipatingInTrait(trait);
		for (int i = 0; i < genome.Genes.Length; i++)
		{
			ActiveGene activeGene = genome.Genes[i];
			if (!genesParticipatingInTrait.Contains(activeGene.GeneReferenceGUID))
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
		if (list.Count == 0)
		{
			return;
		}
		CreateCombinations(list, dictionary);
		int num = dictionary.Values.Sum();
		foreach (KeyValuePair<ulong, int> item3 in dictionary)
		{
			TextMeshProUGUI textMeshProUGUI = Object.Instantiate(PhenotypeStatsItemModel, PhenotypeStatsItemModel.transform.parent);
			int num2 = Mathf.RoundToInt(100f * (float)item3.Value / (float)num);
			textMeshProUGUI.text = genetics.GetPhenotypeByGUID(item3.Key).DisplayName + " " + num2 + " %";
			textMeshProUGUI.gameObject.SetActive(value: true);
			_loadedPhenotypeStatsItem.Add(textMeshProUGUI.gameObject);
		}
	}

	private void CreateCombinations(List<List<Allele[]>> alleles, Dictionary<ulong, int> phenotypeCounting)
	{
		foreach (Allele[] item in alleles[0])
		{
			List<Allele[]> list = new List<Allele[]>();
			list.Add(item);
			CreateCombinationsRecursively(alleles, list, 1, phenotypeCounting);
		}
	}

	private void CreateCombinationsRecursively(List<List<Allele[]>> alleles, List<Allele[]> allelesCombinaison, int currentIndex, Dictionary<ulong, int> phenotypeCounting)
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
			Phenotype resultPhenotype = GeneticsManager.Instance.GetResultPhenotype(_trait, list.ToArray());
			phenotypeCounting[resultPhenotype.GUID]++;
			return;
		}
		foreach (Allele[] item2 in alleles[currentIndex])
		{
			List<Allele[]> list2 = new List<Allele[]>();
			list2.AddRange(allelesCombinaison);
			list2.Add(item2);
			CreateCombinationsRecursively(alleles, list2, currentIndex + 1, phenotypeCounting);
		}
	}

	private void Update()
	{
		_ = base.IsVisible;
	}

	public override void Hide()
	{
		foreach (GameObject item in _loadedPhenotypeStatsItem)
		{
			Object.Destroy(item.gameObject);
		}
		_loadedPhenotypeStatsItem.Clear();
		base.Hide();
	}

	public override void Back()
	{
		Hide();
	}
}
