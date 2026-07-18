using System.Collections.Generic;

public class StoryboardPlayingData
{
	public ulong StoryboardGUID;

	public float PlaybackTime;

	public List<ulong> EventsTriggeredSoFar = new List<ulong>();

	public Dictionary<int, ItemHiddenByStoryboard> ItemsHiddenByStoryboard = new Dictionary<int, ItemHiddenByStoryboard>();

	public Dictionary<ulong, CharacterMovedByStoryboard> CharactersMovedByStoryboard = new Dictionary<ulong, CharacterMovedByStoryboard>();
}
