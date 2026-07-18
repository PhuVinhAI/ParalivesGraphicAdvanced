using UnityEngine;

namespace Animancer.Examples.InverseKinematics;

[AddComponentMenu("Animancer/Examples/Inverse Kinematics - Transform Resetter")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.InverseKinematics/TransformResetter")]
public sealed class TransformResetter : MonoBehaviour
{
	[SerializeField]
	private Transform[] _Transforms;

	private Vector3[] _StartingPositions;

	private Quaternion[] _StartingRotations;

	private void Awake()
	{
		int num = _Transforms.Length;
		_StartingPositions = new Vector3[num];
		_StartingRotations = new Quaternion[num];
		for (int i = 0; i < num; i++)
		{
			Transform transform = _Transforms[i];
			_StartingPositions[i] = transform.localPosition;
			_StartingRotations[i] = transform.localRotation;
		}
	}

	public void ReturnToStartingValues()
	{
		for (int i = 0; i < _Transforms.Length; i++)
		{
			Transform obj = _Transforms[i];
			obj.localPosition = _StartingPositions[i];
			obj.localRotation = _StartingRotations[i];
		}
	}
}
