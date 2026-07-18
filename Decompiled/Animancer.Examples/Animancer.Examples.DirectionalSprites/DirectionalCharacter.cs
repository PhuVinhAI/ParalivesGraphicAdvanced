using UnityEngine;

namespace Animancer.Examples.DirectionalSprites;

[AddComponentMenu("Animancer/Examples/Directional Sprites - Directional Character")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.DirectionalSprites/DirectionalCharacter")]
public sealed class DirectionalCharacter : MonoBehaviour
{
	[Header("Physics")]
	[SerializeField]
	private CapsuleCollider2D _Collider;

	[SerializeField]
	private Rigidbody2D _Rigidbody;

	[SerializeField]
	private float _WalkSpeed = 1f;

	[SerializeField]
	private float _RunSpeed = 2f;

	[Header("Animations")]
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private DirectionalAnimationSet _Idle;

	[SerializeField]
	private DirectionalAnimationSet _Walk;

	[SerializeField]
	private DirectionalAnimationSet _Run;

	[SerializeField]
	private DirectionalAnimationSet _Push;

	[SerializeField]
	private Vector2 _Facing = Vector2.down;

	private Vector2 _Movement;

	private DirectionalAnimationSet _CurrentAnimationSet;

	private TimeSynchronizationGroup _MovementSynchronization;

	private static readonly ContactPoint2D[] Contacts = new ContactPoint2D[4];

	private void Awake()
	{
		_MovementSynchronization = new TimeSynchronizationGroup(_Animancer) { _Walk, _Run, _Push };
	}

	private void Update()
	{
		_Movement = ExampleInput.WASD;
		if (_Movement != default(Vector2))
		{
			_Facing = _Movement;
			UpdateMovementState();
			_Movement = _CurrentAnimationSet.Snap(_Movement);
			_Movement = Vector2.ClampMagnitude(_Movement, 1f);
		}
		else
		{
			Play(_Idle);
		}
	}

	private void Play(DirectionalAnimationSet animations)
	{
		_MovementSynchronization.StoreTime(_CurrentAnimationSet);
		_CurrentAnimationSet = animations;
		_Animancer.Play(animations.GetClip(_Facing));
		_MovementSynchronization.SyncTime(_CurrentAnimationSet);
	}

	private void UpdateMovementState()
	{
		int contacts = _Collider.GetContacts(Contacts);
		for (int i = 0; i < contacts; i++)
		{
			if (Vector2.Angle(Contacts[i].normal, _Movement) > 150f)
			{
				Play(_Push);
				return;
			}
		}
		bool leftShiftHold = ExampleInput.LeftShiftHold;
		Play(leftShiftHold ? _Run : _Walk);
	}

	private void FixedUpdate()
	{
		float num = ((_CurrentAnimationSet == _Run) ? _RunSpeed : _WalkSpeed);
		_Rigidbody.velocity = _Movement * num;
	}
}
