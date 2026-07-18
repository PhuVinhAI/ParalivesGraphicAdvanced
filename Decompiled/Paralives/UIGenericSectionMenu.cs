using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIGenericSectionMenu : MonoBehaviour
{
	public ParaToggleGroup ParaToggleGroup;

	public ParaToggle ParaToggleModel;

	private List<ParaToggle> _currentToggles = new List<ParaToggle>();

	private void Awake()
	{
		ParaToggleModel.gameObject.SetActive(value: false);
	}

	public void SetSections(UIGenericSectionMenuData[] items)
	{
		foreach (ParaToggle currentToggle in _currentToggles)
		{
			Object.Destroy(currentToggle.gameObject);
		}
		_currentToggles.Clear();
		ParaToggleGroup.Clear();
		foreach (UIGenericSectionMenuData uIGenericSectionMenuData in items)
		{
			ParaToggle paraToggle = Object.Instantiate(ParaToggleModel, ParaToggleModel.transform.parent);
			paraToggle.gameObject.SetActive(value: true);
			paraToggle.GetComponentInChildren<TextMeshProUGUI>().text = uIGenericSectionMenuData.DisplayName;
			paraToggle.SetIsOnNoCallback(uIGenericSectionMenuData.IsOn);
			paraToggle.ButtonClick.AddListener(uIGenericSectionMenuData.Action.Invoke);
			paraToggle.ClickedAudio.Override = uIGenericSectionMenuData.AudioOnClick;
			paraToggle.HoveredAudio.Override = uIGenericSectionMenuData.AudioOnHover;
			paraToggle.FocusedAudio.Override = uIGenericSectionMenuData.AudioOnFocus;
			_currentToggles.Add(paraToggle);
		}
	}
}
