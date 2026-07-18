using UnityEngine;

namespace Setting;

public class CameraShake : SettingBase
{
	public CameraShakeProfile[] CameraShakeProfiles;

	[Header("Shake Profiles - Build Mode")]
	[SettingItemReference(typeof(CameraShake), "CameraShakeProfiles", true)]
	public ulong CameraShakeProfilePlaceWall;

	[SettingItemReference(typeof(CameraShake), "CameraShakeProfiles", true)]
	public ulong CameraShakeProfilePlaceWallZone;

	[SettingItemReference(typeof(CameraShake), "CameraShakeProfiles", true)]
	public ulong CameraShakeProfilePlaceItem;

	[SettingItemReference(typeof(CameraShake), "CameraShakeProfiles", true)]
	public ulong CameraShakeProfileDeleteItem;

	[SettingItemReference(typeof(CameraShake), "CameraShakeProfiles", true)]
	public ulong CameraShakeProfileDeleteWall;

	[SettingItemReference(typeof(CameraShake), "CameraShakeProfiles", true)]
	public ulong CameraShakeProfileDeleteFloor;

	public CameraShakeProfile GetCameraShakeProfileByGUID(ulong guid)
	{
		CameraShakeProfile[] cameraShakeProfiles = CameraShakeProfiles;
		foreach (CameraShakeProfile cameraShakeProfile in cameraShakeProfiles)
		{
			if (cameraShakeProfile.GUID == guid)
			{
				return cameraShakeProfile;
			}
		}
		return null;
	}

	public override void Start()
	{
		SetCallbacks();
	}

	public override void UpdateWhenDirty()
	{
		SetCallbacks();
	}

	private void SetCallbacks()
	{
		CameraShakeProfile[] cameraShakeProfiles = CameraShakeProfiles;
		foreach (CameraShakeProfile cameraShakeProfile in cameraShakeProfiles)
		{
			cameraShakeProfile.ActionTest = delegate
			{
				PlayerManager.Instance.Players[0].ShakeCamera(cameraShakeProfile.GUID);
			};
		}
	}
}
