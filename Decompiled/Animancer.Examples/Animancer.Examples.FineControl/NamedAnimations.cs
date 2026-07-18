using UnityEngine;

namespace Animancer.Examples.FineControl;

[AddComponentMenu("Animancer/Examples/Fine Control - Named Animations")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.FineControl/NamedAnimations")]
public sealed class NamedAnimations : MonoBehaviour
{
	[SerializeField]
	private NamedAnimancerComponent _Animancer;

	[SerializeField]
	private AnimationClip _Walk;

	[SerializeField]
	private AnimationClip _Run;

	public void PlayIdle()
	{
		_Animancer.TryPlay("Humanoid-Idle");
	}

	public void PlayWalk()
	{
		if (_Animancer.TryPlay("Humanoid-Walk") == null)
		{
			Debug.LogWarning("No state has been registered with 'Humanoid-Walk' as its key yet.");
		}
	}

	public void InitializeWalkState()
	{
		_Animancer.States.Create(_Walk);
		Debug.Log("Created a state to play " + _Walk, this);
	}

	public void PlayRun()
	{
		_Animancer.Play(_Run);
	}
}
