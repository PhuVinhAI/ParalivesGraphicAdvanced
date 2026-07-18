using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

[Serializable]
public class PlayAudioStateSubRule : ItemStateSubRule
{
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioToPlay;

	[VisibilityBasedOnUndefinedUlongField("AudioToPlay", false)]
	public float Delay;

	public override void Process(GameObject targetObject, bool meetsRule, ulong stateGUID = 0uL, bool fromLoad = false, bool dirtiesLot = true)
	{
		if (targetObject == null)
		{
			return;
		}
		PlayAudioBasedOnState playAudioBasedOnState = targetObject.GetComponentInChildren<PlayAudioBasedOnState>();
		if (playAudioBasedOnState == null)
		{
			playAudioBasedOnState = targetObject.GetComponentInParent<PlayAudioBasedOnState>();
		}
		if (playAudioBasedOnState == null)
		{
			return;
		}
		ItemObjectRoot root = playAudioBasedOnState.Item.Root;
		ulong num = GUIDUtility.Combine(stateGUID, root.InstanceID);
		Dictionary<ulong, ulong> audiosPlaying = playAudioBasedOnState.AudiosPlaying;
		if (audiosPlaying.ContainsKey(stateGUID) && audiosPlaying[stateGUID] != 0 && !fromLoad)
		{
			if (meetsRule && audiosPlaying[stateGUID] == AudioToPlay)
			{
				return;
			}
			foreach (PlayAudioStateRule itemStateRule in playAudioBasedOnState.ItemStateRules)
			{
				if (stateGUID != itemStateRule.State)
				{
					continue;
				}
				foreach (PlayAudioStateSubRule itemSubRule in itemStateRule.ItemSubRules)
				{
					if (!meetsRule && Value == itemSubRule.Value && ((StateEvent == ItemStateEvent.OnEnter && itemSubRule.StateEvent == ItemStateEvent.OnExit) || (StateEvent == ItemStateEvent.OnExit && itemSubRule.StateEvent == ItemStateEvent.OnEnter)))
					{
						return;
					}
				}
			}
			if (playAudioBasedOnState.AudiosWithTimer.ContainsKey(stateGUID))
			{
				ItemManager.Instance.UpdateItemStateAudioTimers.Remove(playAudioBasedOnState.AudiosWithTimer[stateGUID]);
				playAudioBasedOnState.AudiosWithTimer.Remove(stateGUID);
			}
			audiosPlaying[stateGUID].Stop(num);
			audiosPlaying[stateGUID] = 0uL;
		}
		if (meetsRule && AudioToPlay != 0L)
		{
			if (audiosPlaying.ContainsKey(stateGUID) && audiosPlaying[stateGUID] != 0)
			{
				audiosPlaying[stateGUID].Stop(num);
			}
			audiosPlaying[stateGUID] = AudioToPlay;
			if (Delay > 0f)
			{
				ItemAudioTimerData itemAudioTimerData = new ItemAudioTimerData
				{
					TargetObject = targetObject,
					AudioToPlay = AudioToPlay,
					Timer = Delay,
					StateGUID = stateGUID,
					Item = root,
					InstanceGUID = num
				};
				playAudioBasedOnState.AudiosWithTimer[stateGUID] = itemAudioTimerData;
				ItemManager.Instance.UpdateItemStateAudioTimers.Add(itemAudioTimerData);
			}
			else
			{
				AudioToPlay.PlayAt(targetObject.transform.position, null, root, num);
			}
		}
	}
}
