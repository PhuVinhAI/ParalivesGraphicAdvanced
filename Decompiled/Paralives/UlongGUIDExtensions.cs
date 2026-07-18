using UnityEngine;

public static class UlongGUIDExtensions
{
	public static void Play(this ulong audioContanerGUID, AudioUserActionData audioUserActionData = null)
	{
		if (audioContanerGUID != 0)
		{
			AudioManager.Instance.Play(audioContanerGUID, audioUserActionData);
		}
	}

	public static void PlayAt(this ulong audioContanerGUID, Vector3 position, AudioUserActionData audioUserActionData = null, ItemObjectRoot item = null, ulong instanceGUID = 0uL)
	{
		if (audioContanerGUID != 0)
		{
			AudioManager.Instance.PlayAt(audioContanerGUID, position, audioUserActionData, item, instanceGUID);
		}
	}

	public static void Stop(this ulong audioContainerGUID)
	{
		if (audioContainerGUID != 0)
		{
			AudioManager.Instance.Stop(audioContainerGUID);
		}
	}

	public static void Stop(this ulong audioContainerGUID, ulong GUID)
	{
		if (audioContainerGUID != 0)
		{
			AudioManager.Instance.Stop(audioContainerGUID, GUID);
		}
	}

	public static bool IsPlaying(this ulong audioContainerGUID)
	{
		if (audioContainerGUID != 0)
		{
			return AudioManager.Instance.IsPlaying(audioContainerGUID);
		}
		return false;
	}
}
