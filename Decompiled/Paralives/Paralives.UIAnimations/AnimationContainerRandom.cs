using UnityEngine;

namespace Paralives.UIAnimations;

public class AnimationContainerRandom : AnimationUnit
{
	public AnimationUnit[] Animations;

	private AnimationUnit _currentlyPlayingAnimation;

	public override bool IsPlaying()
	{
		if (_currentlyPlayingAnimation != null)
		{
			return _currentlyPlayingAnimation.IsPlaying();
		}
		return false;
	}

	public override void Play(bool isIn = true)
	{
		if (Animations.Length != 0)
		{
			_currentlyPlayingAnimation = Animations[Random.Range(0, Animations.Length)];
			_currentlyPlayingAnimation.Play(isIn);
		}
	}

	public override void Stop()
	{
		AnimationUnit[] animations = Animations;
		for (int i = 0; i < animations.Length; i++)
		{
			animations[i].Stop();
		}
	}
}
