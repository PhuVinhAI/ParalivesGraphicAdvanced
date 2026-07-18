public class UIModHouses : UIWindow
{
	public UIPremadeLotSelection UIPremadeLotSelection;

	private void Update()
	{
		UIPremadeLotSelection.IsVisible = base.IsVisible;
	}
}
