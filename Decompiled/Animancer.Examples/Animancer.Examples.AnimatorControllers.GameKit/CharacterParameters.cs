using System;
using UnityEngine;

namespace Animancer.Examples.AnimatorControllers.GameKit;

[Serializable]
public sealed class CharacterParameters
{
	[SerializeField]
	private Vector3 _MovementDirection;

	public Vector3 MovementDirection
	{
		get
		{
			return _MovementDirection;
		}
		set
		{
			_MovementDirection = Vector3.ClampMagnitude(value, 1f);
		}
	}

	public float ForwardSpeed { get; set; }

	public float DesiredForwardSpeed { get; set; }

	public float VerticalSpeed { get; set; }
}
