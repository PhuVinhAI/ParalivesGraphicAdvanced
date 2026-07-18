using System;
using System.Collections.Generic;
using Animancer;
using Setting;
using UnityEngine;

[Serializable]
public class CurrentlyPlayingAnimationContainer
{
	public ulong ContainerGUID;

	public ulong AnimationAssetGUID;

	public AnimationUnit AnimationUnit;

	public int AnimancerLayerIndex;

	public List<ulong> AnimationMaskSlotsToMask = new List<ulong>();

	public AnimancerState CurrentAnimancerState { get; set; }

	public float StartUpTime { get; set; }

	public AvatarMask AvatarMask { get; set; }

	public CurrentlyPlayingAnimationContainer()
	{
		StartUpTime = Time.time;
	}
}
