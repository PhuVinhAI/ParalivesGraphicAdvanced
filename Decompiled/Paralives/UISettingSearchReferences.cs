using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UISettingSearchReferences : UIWindow
{
	public TextMeshProUGUI Title;

	public UIList ResultList;

	public Transform LoadingSpinner;

	public void Init(ulong guid, string searchType)
	{
		Title.text = $"Searching all references in Settings for {searchType} with GUID {guid}";
		ResultList.DeactivateAndPoolAllItems();
		LoadingSpinner.gameObject.SetActive(value: true);
		Show();
	}

	public void OnSearchCompleted(List<string> results)
	{
		LoadingSpinner.gameObject.SetActive(value: false);
		int num = 0;
		foreach (string result in results)
		{
			ResultList.GetItemAtIndex<UISettingSearchReferencesResultItem>(num).Init(result);
			num++;
		}
	}

	public override void Back()
	{
		base.Back();
		Hide();
	}
}
