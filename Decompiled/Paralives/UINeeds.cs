using UnityEngine;

public class UINeeds : UIContainer
{
	[Header("References")]
	public UINeedsList NeedList;

	public UIContainer NeedsTutorial;

	private void Update()
	{
		if (base.IsVisible)
		{
			NeedsTutorial.IsVisible = NeedsTutorialManager.Instance.TutorialStep == NeedsTutorialStep.NeedDescription;
			NeedList.UpdateNeeds();
		}
	}

	public void AdvanceTutorial()
	{
		NeedsTutorialManager.Instance.AdvanceTutorial();
	}
}
