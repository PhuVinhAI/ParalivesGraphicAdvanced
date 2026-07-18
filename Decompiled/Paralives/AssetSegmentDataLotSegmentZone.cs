using System;
using UnityEngine;

[Serializable]
public class AssetSegmentDataLotSegmentZone
{
	public bool IsUsingProxyPremadeLot;

	public ulong ProxyPremadeLotGUID;

	public ulong LotGUID;

	public string DisplayName;

	public string Description;

	public int FrontSegmentIndex = -1;

	public Vector3 CameraPositionForThumbnail;

	public Quaternion CameraRotationForThumbnail;
}
