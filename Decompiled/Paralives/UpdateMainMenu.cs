public class UpdateMainMenu : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		UIMainMenu uIMainMenu = UI.Get<UIMainMenu>(player.PlayerIndex);
		UIModEditor orNull = UI.GetOrNull<UIModEditor>(player.PlayerIndex);
		uIMainMenu.IsVisible = !SavedGameManager.Instance.HasLoadedSavedGame && (orNull == null || !orNull.IsVisible);
	}
}
