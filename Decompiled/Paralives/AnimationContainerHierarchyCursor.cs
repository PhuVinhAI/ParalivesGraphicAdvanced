using System;
using UnityEngine;

[Serializable]
public class AnimationContainerHierarchyCursor
{
	public ulong AnimationUnitGUID;

	public int NumberOfTimeThisAnimationUnitWasStarted;

	public int CurrentContainerIndex;

	private int _randomLoopCount = -1;

	public int GetRandomLoopCount(int min, int max)
	{
		if (_randomLoopCount == -1)
		{
			_randomLoopCount = UnityEngine.Random.Range(min, max);
		}
		return _randomLoopCount;
	}
}
