using Setting;
using TMPro;
using UnityEngine;

public class UIGenomeItem : UIListItemBase
{
	public TextMeshProUGUI LabelGeneDisplayName;

	public GameObject ButtonAlleleParent0;

	public GameObject ButtonAlleleParent1;

	public TextMeshProUGUI LabelAlleleParent0;

	public TextMeshProUGUI LabelAlleleParent1;

	private UIGenome _uiGenome;

	private Gene _gene;

	private int _geneOrDeformationIndex;

	private int _currentParentIndex;

	private int _currentGeneOrDeformationIndex;

	public void Init(UIGenome uiGenome, ActiveDeformation activeDeformation, int deformationIndex)
	{
		_uiGenome = uiGenome;
		_geneOrDeformationIndex = deformationIndex;
		LabelGeneDisplayName.text = Settings.Get<DeformationSliders>().GetSliderNameByID(activeDeformation.DeformationGUID);
		LabelAlleleParent0.text = activeDeformation.Parent0Value.ToString("0.00");
		LabelAlleleParent1.text = activeDeformation.Parent1Value.ToString("0.00");
	}

	public void Init(UIGenome uiGenome, Gene gene, int geneIndex)
	{
		_uiGenome = uiGenome;
		_gene = gene;
		_geneOrDeformationIndex = geneIndex;
		LabelGeneDisplayName.text = gene.DisplayName;
		Genetics genetics = Settings.Get<Genetics>();
		LabelAlleleParent0.text = genetics.GetAlleleByGUID(_uiGenome.Genome.Genes[geneIndex].Allele0).DisplayName;
		LabelAlleleParent1.text = genetics.GetAlleleByGUID(_uiGenome.Genome.Genes[geneIndex].Allele1).DisplayName;
	}

	public void OnClickAllele(int parentIndex)
	{
		_currentParentIndex = parentIndex;
		_currentGeneOrDeformationIndex = _geneOrDeformationIndex;
		if (_gene == null)
		{
			float num = ((_currentParentIndex == 0) ? _uiGenome.Genome.DeformationValues[_currentGeneOrDeformationIndex].Parent0Value : _uiGenome.Genome.DeformationValues[_currentGeneOrDeformationIndex].Parent1Value);
			UI.Get<UIForm>().Show("UIGenomeItem_EditAlleleTitle", new UIFormItemData
			{
				LabelKey = "UIGenomeItem_EditAlleleLabel",
				InputFieldText = num.ToString(),
				SetAction = OnEditTextCallback
			});
		}
		else
		{
			UI.Get<UIGeneticsActiveAllelePicker>().Show(allelesToShow: _gene.Alleles, spawnPosition: ((parentIndex == 0) ? ButtonAlleleParent0 : ButtonAlleleParent1).transform, userSelectedAlleleCallback: OnSelectAllele, geneID: _uiGenome.Genome.Genes[_geneOrDeformationIndex].GeneReferenceGUID);
		}
	}

	private void OnSelectAllele(ulong allele)
	{
		_uiGenome.Genome.LastGenomeToEquipmentDirtyIndex++;
		_uiGenome.Genome.ChangeActiveAllele(_currentGeneOrDeformationIndex, _currentParentIndex, allele);
	}

	private void OnEditTextCallback(int field, string newText)
	{
		float result = 0f;
		if (float.TryParse(newText, out result) && result >= 0f && result <= 1f)
		{
			if (_currentParentIndex == 0)
			{
				_uiGenome.Genome.DeformationValues[_currentGeneOrDeformationIndex].Parent0Value = result;
			}
			else
			{
				_uiGenome.Genome.DeformationValues[_currentGeneOrDeformationIndex].Parent1Value = result;
			}
		}
	}
}
