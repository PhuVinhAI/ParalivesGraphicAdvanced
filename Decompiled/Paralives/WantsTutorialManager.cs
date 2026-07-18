using UnityEngine;

public class WantsTutorialManager : MonoBehaviour
{
	public static WantsTutorialManager Instance;

	public WantsTutorialSteps TutorialStep;

	private void Awake()
	{
		Instance = this;
	}

	public void StartTutorial()
	{
		TutorialStep = WantsTutorialSteps.PickAWant;
	}

	public void AdvanceTutorial()
	{
		if (TutorialStep != WantsTutorialSteps.Inactive && TutorialStep != WantsTutorialSteps.Done)
		{
			if (TutorialStep == WantsTutorialSteps.PickAWant)
			{
				TutorialStep = WantsTutorialSteps.ActiveWants;
			}
			else if (TutorialStep == WantsTutorialSteps.ActiveWants)
			{
				MultiselectTutorialManager.Instance.StartTutorial();
				TutorialStep = WantsTutorialSteps.Done;
			}
		}
	}
}
