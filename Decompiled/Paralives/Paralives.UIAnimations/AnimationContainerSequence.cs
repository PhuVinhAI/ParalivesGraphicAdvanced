namespace Paralives.UIAnimations;

public class AnimationContainerSequence : AnimationUnit
{
	public AnimationUnit[] Animations;

	private int _currentAnimationIndex = -1;

	private bool _isIn;

	private bool _hasStarted;

	public override bool IsPlaying()
	{
		if (_currentAnimationIndex > -1 && _currentAnimationIndex < Animations.Length)
		{
			return Animations[_currentAnimationIndex].IsPlaying();
		}
		return false;
	}

	public override void Play(bool isIn = true)
	{
		if (Animations.Length != 0)
		{
			_hasStarted = true;
			_isIn = isIn;
			_currentAnimationIndex = 0;
			Animations[_currentAnimationIndex].Play(_isIn);
		}
	}

	private void Update()
	{
		if (_hasStarted && !IsPlaying())
		{
			_currentAnimationIndex++;
			if (_currentAnimationIndex < Animations.Length)
			{
				Animations[_currentAnimationIndex].Play(_isIn);
			}
			else
			{
				_hasStarted = false;
			}
		}
	}

	public override void Stop()
	{
		AnimationUnit[] animations = Animations;
		for (int i = 0; i < animations.Length; i++)
		{
			animations[i].Stop();
		}
		_hasStarted = false;
		_currentAnimationIndex = -1;
	}
}
