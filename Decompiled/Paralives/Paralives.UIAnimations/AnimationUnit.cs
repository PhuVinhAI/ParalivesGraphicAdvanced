using UnityEngine;

namespace Paralives.UIAnimations;

public abstract class AnimationUnit : MonoBehaviour
{
	public abstract void Play(bool isIn = true);

	public abstract void Stop();

	public abstract bool IsPlaying();
}
