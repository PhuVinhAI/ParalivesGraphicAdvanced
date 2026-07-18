using Setting;

public class UpdatePathRenderer : ParaSystemBase
{
	public override void Update()
	{
		CharacterLocomotion characterLocomotion = Settings.Get<CharacterLocomotion>();
		PathRendererManager instance = PathRendererManager.Instance;
		Player player = PlayerManager.Instance.HybridPlayer1.Player;
		bool flag = player.ShowUI && player.State == GameStates.LiveMode;
		if (instance.ShowingPathLines != flag)
		{
			instance.SetPathLinesVisibility(flag);
		}
		if (!flag)
		{
			return;
		}
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			if (!assetCharacter.IsVisualLoaded || assetCharacter.Data.PathfindingData == null)
			{
				instance.RemovePathRenderer(assetCharacter.GUID);
				continue;
			}
			CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(assetCharacter.GUID);
			if (loadedCharacterVisual == null || CharacterManager.Instance.IsCharacterInEdition(loadedCharacterVisual.CharacterGUID))
			{
				instance.RemovePathRenderer(assetCharacter.GUID);
				continue;
			}
			bool isSelected = player.SelectedCharactersGUID.Contains(assetCharacter.GUID);
			bool isHovered = player.CurrentRaycastCharacterVisual?.CharacterGUID == assetCharacter.GUID;
			instance.UpdateLineRenderer(assetCharacter.Data.PathfindingData, assetCharacter, characterLocomotion.DebugShowFullCharacterPath, isSelected, isHovered);
		}
	}
}
