using System;
using System.Collections.Generic;

[Serializable]
public class AssetSavedGameStoryCardHandDataElement
{
	public bool Consumed;

	public ulong InPackGUID;

	public ulong StoryCardGUID;

	public List<ulong> CharactersAffected;

	public ulong PackGUID;

	public bool IsACard => StoryCardGUID != 0;

	public bool IsAPack => PackGUID != 0;
}
