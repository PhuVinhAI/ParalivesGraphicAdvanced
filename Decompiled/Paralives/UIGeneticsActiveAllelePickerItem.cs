using Setting;
using TMPro;
using UnityEngine;

public class UIGeneticsActiveAllelePickerItem : MonoBehaviour
{
	public delegate void UserPickedActiveAllele(ulong allelePicked);

	public TextMeshProUGUI AlleleName;

	private ulong _allele;

	public event UserPickedActiveAllele ActionUserPickedActiveAllele;

	public void AddActiveAllelePickedObserver(UserPickedActiveAllele userPickedActiveAlleleCallback)
	{
		this.ActionUserPickedActiveAllele = userPickedActiveAlleleCallback.Invoke;
	}

	public void Init(ulong geneID, ulong alleleID)
	{
		AlleleName.text = Settings.Get<Genetics>().GetAlleleByGUID(alleleID).DisplayName;
		_allele = alleleID;
	}

	public void OnPickAllele()
	{
		this.ActionUserPickedActiveAllele?.Invoke(_allele);
	}

	public ulong GetAllele()
	{
		return _allele;
	}
}
