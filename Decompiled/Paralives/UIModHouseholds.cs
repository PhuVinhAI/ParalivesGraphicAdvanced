public class UIModHouseholds : UIWindow
{
	public UIPremadeHouseholdSelection UIPremadeHouseholdSelection;

	private void Update()
	{
		UIPremadeHouseholdSelection.IsVisible = base.IsVisible;
	}
}
