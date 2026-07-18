using Setting;
using UnityEngine;

public class ChangeWallVisibilityStateEvent : ParaMessageSystem<MessageChangeWallVisibilityState>
{
	public override void UpdateMessage(MessageChangeWallVisibilityState message)
	{
		int num = (int)(PlayerManager.WallVisibility + ((!message.ChangeBackwards) ? 1 : (-1)));
		if (!message.PreventLoop && num == 3)
		{
			num = 0;
		}
		num = Mathf.Clamp(num, 0, 2);
		switch ((WallVisibilityState)num)
		{
		case WallVisibilityState.Outline:
			Settings.Get<Audio>().TimeAndCamera.AudioCameraVisibilityInvisible.Play();
			break;
		case WallVisibilityState.Camera:
			Settings.Get<Audio>().TimeAndCamera.AudioCameraVisibilityHalf.Play();
			break;
		case WallVisibilityState.Full:
			Settings.Get<Audio>().TimeAndCamera.AudioCameraVisibilityFull.Play();
			break;
		}
		PlayerManager.WallVisibility = (WallVisibilityState)num;
		BuildModeRefreshManager.IsWallVisibilityModeRefreshed = false;
	}
}
