using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AssetLotDataWallSection
{
	public int InstanceID;

	public int StartHeight;

	public int EndHeight;

	public Color[] ColorsSideA;

	public ulong ParaMaterialGUIDA;

	public Color[] ColorsSideB;

	public ulong ParaMaterialGUIDB;

	public bool IsDisabled;

	public bool IsManualSplit;

	public List<AssetLotDataWallMolding> Moldings;

	public bool IsFence;

	public ulong FenceGUID;

	public Color[] FenceColors;
}
