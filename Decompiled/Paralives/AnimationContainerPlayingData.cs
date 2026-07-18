using System;
using System.Collections.Generic;
using Setting;

[Serializable]
public class AnimationContainerPlayingData
{
	public ulong UniqueContainerGUID = AssetManager.GetNewGUID();

	public ulong RootAnimationUnitGUID;

	public List<AnimationContainerHierarchyCursor> HierarchyCursor;

	public List<ulong> AudiosToStop = new List<ulong>();

	public List<AnimationUnit> AnimationsWaitingToBePlayed { get; set; } = new List<AnimationUnit>();

	public AnimationUnit CurrentlyPlayingAnimation { get; set; }

	public ulong LastPlayingAnimationGUID { get; set; }

	public float CurrentlyPlayingAnimationTimer { get; set; }

	public bool CompletedTheAnimationContainer { get; set; }

	public bool IsFromControlPanel { get; set; }

	public long BitFlagOfPlayedAudioTriggerIndexes { get; set; }

	public long BitFlagOfSpawnedItemsIndexes { get; set; }

	public long BitFlagOfDespawnedItemsIndexes { get; set; }

	public long BitFlagOfProcessedOutcomes { get; set; }

	public List<int> SpawnedItemInstanceIDs { get; set; } = new List<int>();
}
