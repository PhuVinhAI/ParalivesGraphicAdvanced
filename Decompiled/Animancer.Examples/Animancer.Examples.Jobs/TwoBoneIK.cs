using UnityEngine;

namespace Animancer.Examples.Jobs;

[AddComponentMenu("Animancer/Examples/Jobs - Two Bone IK")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Jobs/TwoBoneIK")]
public sealed class TwoBoneIK : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private Transform _EndBone;

	[SerializeField]
	private Transform _Target;

	private void Awake()
	{
		Transform parent = _EndBone.parent;
		Transform parent2 = parent.parent;
		TwoBoneIKJob data = default(TwoBoneIKJob);
		data.Setup(_Animancer.Animator, parent2, parent, _EndBone, _Target);
		_Animancer.Playable.InsertOutputJob(data);
	}
}
