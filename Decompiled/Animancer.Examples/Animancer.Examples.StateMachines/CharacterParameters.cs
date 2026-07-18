using System;
using UnityEngine;

namespace Animancer.Examples.StateMachines;

[Serializable]
public sealed class CharacterParameters
{
	[SerializeField]
	private Vector3 _MovementDirection;

	[SerializeField]
	private bool _WantsToRun;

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

	public ref bool WantsToRun => ref _WantsToRun;
}
