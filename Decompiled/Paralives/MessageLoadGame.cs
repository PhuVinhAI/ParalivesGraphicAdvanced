using System;

public class MessageLoadGame : MessageBase
{
	public ulong SaveGameGUID;

	public Action OnGameLoaded;

	public bool ShowTutorial;

	public bool FromNewGame;

	public MessageLoadGame(ulong saveGameGUID, Action onGameLoaded = null, bool showTutorial = false, bool fromNewGame = false)
	{
		SaveGameGUID = saveGameGUID;
		OnGameLoaded = onGameLoaded;
		ShowTutorial = showTutorial;
		FromNewGame = fromNewGame;
	}
}
