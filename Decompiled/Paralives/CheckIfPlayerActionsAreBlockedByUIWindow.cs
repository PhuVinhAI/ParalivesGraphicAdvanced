using Setting;

public class CheckIfPlayerActionsAreBlockedByUIWindow : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		bool flag = false;
		Storyboards storyboards = Settings.Get<Storyboards>();
		foreach (StoryboardPlayingData currentlyPlayingStoryboard in StoryboardManager.Instance.CurrentlyPlayingStoryboards)
		{
			if (storyboards.GetStoryboardByGUID(currentlyPlayingStoryboard.StoryboardGUID).BlocksPlayerActionsWhenPlaying)
			{
				flag = true;
			}
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		player.PlayerActionBlockedByUIWindow = hybridPlayer.UIManager.HasWindowBlockingPlayerActions() || flag;
	}
}
