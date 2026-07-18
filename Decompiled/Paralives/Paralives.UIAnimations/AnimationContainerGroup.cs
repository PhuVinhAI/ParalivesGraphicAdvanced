namespace Paralives.UIAnimations;

public class AnimationContainerGroup : AnimationUnit
{
	public AnimationUnit[] Animations;

	public bool IsIn { get; private set; }

	public override bool IsPlaying()
	{
		AnimationUnit[] animations = Animations;
		for (int i = 0; i < animations.Length; i++)
		{
			if (animations[i].IsPlaying())
			{
				return true;
			}
		}
		return false;
	}

	public override void Play(bool isIn = true)
	{
		IsIn = isIn;
		AnimationUnit[] animations = Animations;
		for (int i = 0; i < animations.Length; i++)
		{
			animations[i].Play(isIn);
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
