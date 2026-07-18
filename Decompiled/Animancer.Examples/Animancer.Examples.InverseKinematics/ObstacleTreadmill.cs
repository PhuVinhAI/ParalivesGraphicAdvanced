using System.Collections.Generic;
using UnityEngine;

namespace Animancer.Examples.InverseKinematics;

[AddComponentMenu("Animancer/Examples/Inverse Kinematics - Obstacle Treadmill")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.InverseKinematics/ObstacleTreadmill")]
public sealed class ObstacleTreadmill : MonoBehaviour
{
	[SerializeField]
	private float _SpawnCount = 10f;

	[SerializeField]
	private Material _ObstacleMaterial;

	[SerializeField]
	private float _Length;

	[SerializeField]
	private float _RotationVariance = 45f;

	[SerializeField]
	private float _BaseScale = 1f;

	[SerializeField]
	private float _ScaleVariance = 0.1f;

	[SerializeField]
	private Transform _Target;

	private readonly List<Transform> Obstacles = new List<Transform>();

	[SerializeField]
	private Transform _Ground;

	public float Slope
	{
		get
		{
			return _Ground.localEulerAngles.z;
		}
		set
		{
			_Ground.localEulerAngles = new Vector3(0f, 0f, value);
		}
	}

	private void Awake()
	{
		for (int i = 0; (float)i < _SpawnCount; i++)
		{
			Transform transform = GameObject.CreatePrimitive(PrimitiveType.Capsule).transform;
			transform.GetComponent<Renderer>().sharedMaterial = _ObstacleMaterial;
			transform.parent = base.transform;
			Obstacles.Add(transform);
		}
		ScrambleObjects();
	}

	private void ScrambleObjects()
	{
		for (int i = 0; i < Obstacles.Count; i++)
		{
			Transform obj = Obstacles[i];
			obj.localPosition = new Vector3(Random.Range(0f, _Length), 0f, 0f);
			obj.localRotation = Quaternion.Euler(90f, Random.Range(0f - _RotationVariance, _RotationVariance), 0f);
			obj.localScale = Vector3.one * (_BaseScale + Random.Range(0f - _ScaleVariance, _ScaleVariance));
		}
	}

	private void FixedUpdate()
	{
		Vector3 vector = _Target.position;
		if (vector.x < base.transform.position.x)
		{
			ScrambleObjects();
			vector.x += _Length;
			vector.y += 5f;
			if (Physics.Raycast(vector, Vector3.down, out var hitInfo, 10f))
			{
				vector = hitInfo.point;
			}
			_Target.position = vector;
		}
	}
}
