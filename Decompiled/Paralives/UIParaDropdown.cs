using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIParaDropdown : MonoBehaviour
{
	public TMP_Dropdown Dropdown;

	public Image[] DropdownImagesToHide;

	private void Update()
	{
		Dropdown.interactable = Dropdown.options.Count > 1;
		Image[] dropdownImagesToHide = DropdownImagesToHide;
		for (int i = 0; i < dropdownImagesToHide.Length; i++)
		{
			dropdownImagesToHide[i].enabled = Dropdown.options.Count > 1;
		}
	}

	public void UpdateOptions(List<string> optionsTextList)
	{
		if (Dropdown.options.Count != optionsTextList.Count)
		{
			Dropdown.ClearOptions();
			List<TMP_Dropdown.OptionData> list = new List<TMP_Dropdown.OptionData>();
			for (int i = 0; i < optionsTextList.Count; i++)
			{
				list.Add(new TMP_Dropdown.OptionData
				{
					text = ""
				});
			}
			Dropdown.AddOptions(list);
		}
		for (int j = 0; j < optionsTextList.Count; j++)
		{
			Dropdown.options[j].text = optionsTextList[j];
		}
		Dropdown.RefreshShownValue();
	}

	public int GetValue()
	{
		return Dropdown.value;
	}

	public void SetValue(int value)
	{
		Dropdown.SetValueWithoutNotify(value);
	}
}
