using System;
using Setting;
using UnityEngine;

[Serializable]
public class SaveDataCharacterGlobalColor
{
	public ulong Tag;

	public BodySides Side;

	public Color[] Colors;

	public bool FollowsAutoRecoloringRules = true;

	public bool WasOverridenManually;
}
