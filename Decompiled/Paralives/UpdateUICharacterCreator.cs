public class UpdateUICharacterCreator : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		bool flag = false;
		if (player.ShowUI && player.State == GameStates.CharacterCreator)
		{
			UIEscapeMenu orNull = UI.GetOrNull<UIEscapeMenu>(player.PlayerIndex);
			flag = orNull == null || !orNull.IsVisible;
		}
		UICharacterCreator orNull2 = UI.GetOrNull<UICharacterCreator>(player.PlayerIndex, flag);
		if (orNull2 != null)
		{
			bool flag2 = !(UI.Get<UICreateCharacterFromGenetics>(player.PlayerIndex) == null) && UI.Get<UICreateCharacterFromGenetics>(player.PlayerIndex).IsVisible;
			orNull2.IsVisible = flag && !flag2;
			if (flag)
			{
				orNull2.UpdateUIForPlayer(AssetManager.Instance.GetCharacter(player.GetSelectedCharacterGUID()));
				UI.Get<UICharacterCreatorBodyPartDiagram>(player.PlayerIndex);
			}
		}
	}
}
