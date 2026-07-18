using System.Collections.Generic;

public class UpdateItemActiveAudioUnitsPosition : ParaSystemBase
{
	public static CodeProfiler UpdateCodeProfiler { get; }

	public override void Update()
	{
		if (ItemManager.Instance.ItemInEdition != null)
		{
			return;
		}
		UpdateCodeProfiler?.Reset();
		UpdateCodeProfiler?.Start("UpdateItemActiveAudioUnitsPosition", "Update", 10, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\MusicAndAudio\\UpdateItemActiveAudioUnitsPosition.cs");
		List<ActiveAudioUnit> list = new List<ActiveAudioUnit>();
		AudioManager instance = AudioManager.Instance;
		UpdateCodeProfiler?.Start("LoopActiveAudioUnits", "Update", 14, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\MusicAndAudio\\UpdateItemActiveAudioUnitsPosition.cs");
		foreach (ActiveAudioUnit activeAudioUnit in instance.ActiveAudioUnits)
		{
			if (activeAudioUnit.RootBranch == null || !activeAudioUnit.UsesItem)
			{
				continue;
			}
			UpdateCodeProfiler?.Start("GetActiveAudioInstance", "Update", 20, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\MusicAndAudio\\UpdateItemActiveAudioUnitsPosition.cs");
			AudioInstance audioInstance = ((activeAudioUnit.RootBranch.AudioInstance != null) ? activeAudioUnit.RootBranch.AudioInstance : GetActiveAudioInstance(activeAudioUnit.RootBranch.Branches));
			UpdateCodeProfiler?.StopOneLevel();
			if (audioInstance == null)
			{
				continue;
			}
			UpdateCodeProfiler?.Start("GetItemByInstanceID", "Update", 27, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\MusicAndAudio\\UpdateItemActiveAudioUnitsPosition.cs");
			ItemObjectRoot item = activeAudioUnit.Item;
			if (item == null || !item.gameObject.activeInHierarchy)
			{
				UpdateCodeProfiler?.StopOneLevel();
				list.Add(instance.Stop(activeAudioUnit));
				continue;
			}
			UpdateCodeProfiler?.StopOneLevel();
			if (audioInstance.gameObject.transform.position != item.gameObject.transform.position)
			{
				audioInstance.gameObject.transform.position = item.gameObject.transform.position;
			}
		}
		UpdateCodeProfiler?.StopOneLevel();
		UpdateCodeProfiler?.Start("RemoveAudioUnits", "Update", 44, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\MusicAndAudio\\UpdateItemActiveAudioUnitsPosition.cs");
		foreach (ActiveAudioUnit item2 in list)
		{
			instance.ActiveAudioUnits.Remove(item2);
		}
		UpdateCodeProfiler?.StopOneLevel();
		UpdateCodeProfiler?.StopOneLevel();
		CodeProfiler updateCodeProfiler = UpdateCodeProfiler;
		if (updateCodeProfiler != null && updateCodeProfiler.GetTotalMilliseconds() > 0.1f)
		{
			UpdateCodeProfiler?.PrintAll();
		}
	}

	private AudioInstance GetActiveAudioInstance(List<AudioUnitSolvingBranch> branches)
	{
		if (branches == null)
		{
			return null;
		}
		foreach (AudioUnitSolvingBranch branch in branches)
		{
			if (branch.AudioInstance != null)
			{
				return branch.AudioInstance;
			}
			if (branch.Branches != null && branch.Branches.Count > 0)
			{
				AudioInstance activeAudioInstance = GetActiveAudioInstance(branch.Branches);
				if (activeAudioInstance != null)
				{
					return activeAudioInstance;
				}
			}
		}
		return null;
	}
}
