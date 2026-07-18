using UnityEngine;

namespace Animancer.Examples.Locomotion;

[AddComponentMenu("Animancer/Examples/Locomotion - Linear Blend Tree Locomotion")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Locomotion/LinearBlendTreeLocomotion")]
public sealed class LinearBlendTreeLocomotion : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private Float1ControllerTransitionAsset.UnShared _Controller;

	public float Speed
	{
		get
		{
			return _Controller.State.Parameter;
		}
		set
		{
			_Controller.State.Parameter = value;
		}
	}

	private void OnEnable()
	{
		_Animancer.Play(_Controller);
	}
}
