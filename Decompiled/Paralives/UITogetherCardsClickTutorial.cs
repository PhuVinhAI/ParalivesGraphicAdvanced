public class UITogetherCardsClickTutorial : UIWindow
{
	public UIContainer Overlay;

	private void Update()
	{
		if (base.IsVisible)
		{
			Overlay.IsVisible = true;
			if (UI.Get<UICharacters>(base.PlayerOwnerIndex).IsTogetherCardsMode)
			{
				Hide();
			}
		}
	}
}
