using UnityEngine;
using UnityEngine.Events;

namespace Animancer.Examples.AnimatorControllers.GameKit;

[AddComponentMenu("Animancer/Examples/Game Kit - Attack State")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.AnimatorControllers.GameKit/AttackState")]
public sealed class AttackState : CharacterState
{
	[SerializeField]
	private float _TurnSpeed = 400f;

	[SerializeField]
	private UnityEvent _SetWeaponOwner;

	[SerializeField]
	private UnityEvent _OnStart;

	[SerializeField]
	private UnityEvent _OnEnd;

	[SerializeField]
	private ClipTransition[] _Animations;

	private int _CurrentAnimationIndex = int.MaxValue;

	private ClipTransition _CurrentAnimation;

	public override bool CanEnterState => base.Character.Movement.IsGrounded;

	public override bool FullMovementControl => false;

	public override bool CanExitState => _CurrentAnimation.State.NormalizedTime >= _CurrentAnimation.State.Events.NormalizedEndTime;

	private void Awake()
	{
		_SetWeaponOwner.Invoke();
	}

	private void OnEnable()
	{
		if (_CurrentAnimationIndex >= _Animations.Length - 1 || _Animations[_CurrentAnimationIndex].State.Weight == 0f)
		{
			_CurrentAnimationIndex = 0;
		}
		else
		{
			_CurrentAnimationIndex++;
		}
		_CurrentAnimation = _Animations[_CurrentAnimationIndex];
		base.Character.Animancer.Play(_CurrentAnimation);
		base.Character.Parameters.ForwardSpeed = 0f;
		_OnStart.Invoke();
	}

	private void OnDisable()
	{
		_OnEnd.Invoke();
	}

	private void FixedUpdate()
	{
		if (!base.Character.CheckMotionState())
		{
			base.Character.Movement.TurnTowards(base.Character.Parameters.MovementDirection, _TurnSpeed);
		}
	}
}
