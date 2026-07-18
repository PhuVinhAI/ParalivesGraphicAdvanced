using UnityEngine;

namespace Animancer.Examples.Locomotion;

[AddComponentMenu("Animancer/Examples/Locomotion - Linear Mixer Locomotion")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Locomotion/LinearMixerLocomotion")]
public sealed class LinearMixerLocomotion : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private LinearMixerTransitionAsset.UnShared _Mixer;

	public float Speed
	{
		get
		{
			return _Mixer.State.Parameter;
		}
		set
		{
			_Mixer.State.Parameter = value;
		}
	}

	private void OnEnable()
	{
		_Animancer.Play(_Mixer);
	}
}
