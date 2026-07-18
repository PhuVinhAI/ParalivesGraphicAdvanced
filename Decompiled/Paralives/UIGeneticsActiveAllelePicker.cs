using System.Collections.Generic;
using UnityEngine;

public class UIGeneticsActiveAllelePicker : UIWindow
{
	public delegate void UserSelectedAllele(ulong allele);

	public RectTransform AlleleContainer;

	public UIGeneticsActiveAllelePickerItem AlleleItemModel;

	private List<UIGeneticsActiveAllelePickerItem> _loadedAlleleItems = new List<UIGeneticsActiveAllelePickerItem>();

	public event UserSelectedAllele ActionUserSelectedAllele;

	public void Show(UserSelectedAllele userSelectedAlleleCallback, ulong geneID, UlongAndGuid[] allelesToShow, Transform spawnPosition)
	{
		AlleleItemModel.gameObject.SetActive(value: false);
		this.ActionUserSelectedAllele = userSelectedAlleleCallback;
		foreach (UlongAndGuid ulongAndGuid in allelesToShow)
		{
			UIGeneticsActiveAllelePickerItem uIGeneticsActiveAllelePickerItem = Object.Instantiate(AlleleItemModel, AlleleItemModel.transform.parent);
			uIGeneticsActiveAllelePickerItem.gameObject.SetActive(value: true);
			uIGeneticsActiveAllelePickerItem.Init(geneID, ulongAndGuid);
			uIGeneticsActiveAllelePickerItem.AddActiveAllelePickedObserver(OnAlleleSelected);
			_loadedAlleleItems.Add(uIGeneticsActiveAllelePickerItem);
		}
		float x = spawnPosition.position.x;
		float y = spawnPosition.position.y;
		AlleleContainer.position = new Vector3(x, y, AlleleContainer.position.z);
		Show();
	}

	public override void Hide()
	{
		foreach (UIGeneticsActiveAllelePickerItem loadedAlleleItem in _loadedAlleleItems)
		{
			Object.Destroy(loadedAlleleItem.gameObject);
		}
		_loadedAlleleItems.Clear();
		base.Hide();
	}

	public override void Back()
	{
		Hide();
	}

	public void OnAlleleSelected(ulong allelePicked)
	{
		this.ActionUserSelectedAllele?.Invoke(allelePicked);
		Hide();
	}
}
