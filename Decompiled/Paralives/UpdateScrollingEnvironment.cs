using Setting;
using UnityEngine;

public class UpdateScrollingEnvironment : ParaSystemBase
{
	public override void Update()
	{
		UpdateItemObjectSpawn();
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			return;
		}
		ScrollingEnvironment scrollingEnvironment = Settings.Get<ScrollingEnvironment>();
		ScrollingEnvironmentManager instance = ScrollingEnvironmentManager.Instance;
		if (instance.CurrentState == ScrollingEnvironmentManager.ScrollingState.Running)
		{
			if (instance.SpawnedScrollingEnvironments.Count == 0 && instance.ChunkSpawnQueue.Count == 0)
			{
				instance.Enqueue(scrollingEnvironment.ScrollingEnvironmentSquences[0]);
			}
			instance.Scroll(scrollingEnvironment.ScrollingSpeed * Time.deltaTime);
			instance.UpdateChunkSpawnQueue();
		}
	}

	private static void UpdateItemObjectSpawn()
	{
		ScrollingEnvironmentManager instance = ScrollingEnvironmentManager.Instance;
		if (instance.CurrentItemObjectSpawnPointSequence == null && instance.ItemObjectSpawnPointQueue.Count > 0)
		{
			instance.CurrentItemObjectSpawnPointSequence = instance.ItemObjectSpawnPointQueue.Dequeue();
		}
		if (instance.CurrentItemObjectSpawnPointSequence != null && !instance.CurrentItemObjectSpawnPointSequence.MoveNext())
		{
			instance.CurrentItemObjectSpawnPointSequence = null;
		}
	}
}
