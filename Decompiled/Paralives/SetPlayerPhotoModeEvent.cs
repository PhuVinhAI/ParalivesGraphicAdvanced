public class SetPlayerPhotoModeEvent : ParaMessageSystem<MessageSetPlayerPhotoMode>
{
	public override void UpdateMessage(MessageSetPlayerPhotoMode message)
	{
		Player player = PlayerManager.Instance.Players[message.PlayerIndex];
		if (!player.HasHousehold() || player.IsInIntro)
		{
			return;
		}
		UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(message.PlayerIndex);
		if (!uITransitionFade.IsVisible)
		{
			uITransitionFade.ActionFadedIn = delegate
			{
				PlayerManager.Instance.GetHybridPlayer(message.PlayerIndex).HybridCamera.FreeCamera.ConvertRatio(toPhotoMode: true);
				player.State = GameStates.Photo;
			};
			uITransitionFade.Show();
		}
	}
}
