public class UpdateItemStateAudioTimers : ParaSystemBase
{
	public override void Update()
	{
		if (ParaTime.IsPaused)
		{
			return;
		}
		ItemManager instance = ItemManager.Instance;
		foreach (ItemAudioTimerData updateItemStateAudioTimer in instance.UpdateItemStateAudioTimers)
		{
			if (updateItemStateAudioTimer.TargetObject == null || !updateItemStateAudioTimer.TargetObject.activeInHierarchy)
			{
				ItemManager.Instance.ItemStateAudiosToRemove.Add(updateItemStateAudioTimer);
				continue;
			}
			updateItemStateAudioTimer.Timer -= ParaTime.DeltaTime;
			if (updateItemStateAudioTimer.Timer <= 0f)
			{
				updateItemStateAudioTimer.AudioToPlay.PlayAt(updateItemStateAudioTimer.TargetObject.transform.position, null, updateItemStateAudioTimer.Item, updateItemStateAudioTimer.InstanceGUID);
				ItemManager.Instance.ItemStateAudiosToRemove.Add(updateItemStateAudioTimer);
			}
		}
		foreach (ItemAudioTimerData item in ItemManager.Instance.ItemStateAudiosToRemove)
		{
			instance.UpdateItemStateAudioTimers.Remove(item);
		}
		ItemManager.Instance.ItemStateAudiosToRemove.Clear();
	}
}
