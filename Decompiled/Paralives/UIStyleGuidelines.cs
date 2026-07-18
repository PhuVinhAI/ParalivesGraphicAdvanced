using UnityEngine;

public class UIStyleGuidelines : UIWindow
{
	public GameObject MainPanel;

	public GameObject[] ExtraPanels;

	protected override void OnShow()
	{
		MainPanel.SetActive(value: true);
		GameObject[] extraPanels = ExtraPanels;
		for (int i = 0; i < extraPanels.Length; i++)
		{
			extraPanels[i].SetActive(value: false);
		}
	}

	public override void Back()
	{
		bool flag = false;
		GameObject[] extraPanels = ExtraPanels;
		foreach (GameObject gameObject in extraPanels)
		{
			if (gameObject.activeInHierarchy)
			{
				flag = true;
				gameObject.SetActive(value: false);
			}
		}
		if (flag)
		{
			MainPanel.SetActive(value: true);
		}
		else
		{
			Hide();
		}
	}
}
