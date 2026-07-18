using Setting;

public class OpenPrefabEditorEvent : ParaMessageSystem<MessageOpenPrefabEditor>
{
	public override void UpdateMessage(MessageOpenPrefabEditor message)
	{
		SavedGameManager.Instance.LoadGame(Settings.Get<Items>().DefaultModEditorSavedGame, showTutorial: false, delegate
		{
			UI.Get<UIPrefabEditor>(message.PlayerIndex).ShowAssetPrefab(message.PrefabToEdit);
		});
	}
}
