using Setting;
using UnityEngine;

public class UIGenome : MonoBehaviour
{
	public UIList UIList;

	public Genome Genome { get; private set; }

	public void UpdateGenes(Genome genome)
	{
		Genome = genome;
		Genetics genetics = Settings.Get<Genetics>();
		for (int i = 0; i < genome.Genes.Length; i++)
		{
			Gene geneByGUID = genetics.GetGeneByGUID(genome.Genes[i].GeneReferenceGUID);
			UIList.GetItemAtIndex<UIGenomeItem>(i).Init(this, geneByGUID, i);
		}
		int num = genome.Genes.Length;
		for (int j = num; j < num + Genome.DeformationValues.Length; j++)
		{
			ActiveDeformation activeDeformation = Genome.DeformationValues[j - num];
			UIList.GetItemAtIndex<UIGenomeItem>(j).Init(this, activeDeformation, j - num);
		}
		UIList.DeactivateAndPoolAllItemsAtIndexAndAfter(num + Genome.DeformationValues.Length);
	}

	public void OnRandomizeGenome()
	{
	}
}
