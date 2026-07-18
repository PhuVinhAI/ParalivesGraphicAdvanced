public class UIMultiselectTutorial : UIWindow
{
	private void Update()
	{
		if (base.IsVisible && MultiselectTutorialManager.Instance.CheckAllCharactersInHouseholdSelected())
		{
			Hide();
		}
	}
}
