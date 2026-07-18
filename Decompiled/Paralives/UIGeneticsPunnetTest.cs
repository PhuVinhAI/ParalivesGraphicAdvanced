using System.Collections.Generic;
using System.Linq;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIGeneticsPunnetTest : UIWindow
{
	public GameObject TableItemModel;

	public GridLayoutGroup GridToUpdate;

	private List<GameObject> _loadedObjects = new List<GameObject>();

	public void ShowTrait(Trait trait)
	{
		Genetics genetics = Settings.Get<Genetics>();
		foreach (GameObject loadedObject in _loadedObjects)
		{
			Object.Destroy(loadedObject);
		}
		_loadedObjects.Clear();
		List<ulong> list = new List<ulong>();
		UlongAndGuid[] phenotypesReferences = trait.PhenotypesReferences;
		foreach (UlongAndGuid ulongAndGuid in phenotypesReferences)
		{
			Phenotype phenotypeByGUID = genetics.GetPhenotypeByGUID(ulongAndGuid);
			if (phenotypeByGUID.IsGenetic)
			{
				UsedAllele[] usedAlleles = phenotypeByGUID.UsedAlleles;
				foreach (UsedAllele usedAllele in usedAlleles)
				{
					list.Add(usedAllele.AlleleGUID);
				}
			}
		}
		List<Gene> list2 = new List<Gene>();
		Gene[] genes = genetics.Genes;
		foreach (Gene gene in genes)
		{
			phenotypesReferences = gene.Alleles;
			foreach (UlongAndGuid ulongAndGuid2 in phenotypesReferences)
			{
				if (list.Contains(ulongAndGuid2) && !list2.Contains(gene))
				{
					for (int k = 0; k < gene.CopyNumber; k++)
					{
						list2.Add(gene);
					}
				}
			}
		}
		List<List<Allele>>[] array = new List<List<Allele>>[list2.Count];
		for (int l = 0; l < list2.Count; l++)
		{
			array[l] = new List<List<Allele>>();
			phenotypesReferences = list2[l].Alleles;
			foreach (UlongAndGuid ulongAndGuid3 in phenotypesReferences)
			{
				array[l].Add(new List<Allele> { genetics.GetAlleleByGUID(ulongAndGuid3) });
			}
		}
		if (array.Length != 0)
		{
			List<List<Allele>> list3 = GeneticsManager.Instance.AllelesCombination(array);
			string text = "";
			foreach (List<Allele> item in list3)
			{
				foreach (Allele item2 in item)
				{
					text = text + item2.DisplayName + " ";
				}
				text += "\n";
			}
			GridToUpdate.constraintCount = list3.Count + 1;
			for (int m = -1; m < list3.Count; m++)
			{
				for (int n = -1; n < list3.Count; n++)
				{
					if (m == -1 && n == -1)
					{
						continue;
					}
					if (m == -1)
					{
						GameObject gameObject = Object.Instantiate(TableItemModel, TableItemModel.transform.parent);
						gameObject.GetComponentInChildren<TextMeshProUGUI>().text = string.Join("", from a in list3.ElementAt(n)
							select a.DisplayName.Split('_')[1]);
						gameObject.gameObject.SetActive(value: true);
						_loadedObjects.Add(gameObject);
						continue;
					}
					if (n == -1)
					{
						GameObject gameObject2 = Object.Instantiate(TableItemModel, TableItemModel.transform.parent);
						gameObject2.GetComponentInChildren<TextMeshProUGUI>().text = string.Join("", from a in list3.ElementAt(m)
							select a.DisplayName.Split('_')[1]);
						gameObject2.gameObject.SetActive(value: true);
						_loadedObjects.Add(gameObject2);
						continue;
					}
					ulong[] allelesID = (from a in list3.ElementAt(m).Concat(list3.ElementAt(n)).ToArray()
						select a.GUID).ToArray();
					Phenotype resultPhenotype = GeneticsManager.Instance.GetResultPhenotype(trait, allelesID);
					GameObject gameObject3 = Object.Instantiate(TableItemModel, TableItemModel.transform.parent);
					gameObject3.GetComponentInChildren<TextMeshProUGUI>().text = resultPhenotype.DisplayName;
					gameObject3.gameObject.SetActive(value: true);
					_loadedObjects.Add(gameObject3);
				}
			}
		}
		else
		{
			GridToUpdate.constraintCount = 1;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
		Show();
	}

	public override void Back()
	{
		base.Hide();
	}
}
