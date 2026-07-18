using Animancer.Examples.FineControl;
using UnityEngine;

namespace Animancer.Examples.Locomotion;

[AddComponentMenu("Animancer/Examples/Locomotion - Spider Bot Controller")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Locomotion/SpiderBotController")]
public sealed class SpiderBotController : MonoBehaviour
{
	[SerializeField]
	private SpiderBot _SpiderBot;

	[SerializeField]
	private Rigidbody _Body;

	[SerializeField]
	private float _TurnSpeed = 90f;

	[SerializeField]
	private float _MovementSpeed = 1.5f;

	[SerializeField]
	private float _SprintMultiplier = 2f;

	private MixerState<Vector2> _MoveState;

	private Vector3 _MovementDirection;

	private void Awake()
	{
		AnimancerState orCreate = _SpiderBot.Animancer.States.GetOrCreate(_SpiderBot.Move);
		_MoveState = (MixerState<Vector2>)orCreate;
	}

	private void Update()
	{
		_MovementDirection = GetMovementDirection();
		_SpiderBot.IsMoving = _MovementDirection != default(Vector3);
		if (_MoveState.IsActive)
		{
			Vector3 eulerAngles = base.transform.eulerAngles;
			float y = Camera.main.transform.eulerAngles.y;
			eulerAngles.y = Mathf.MoveTowardsAngle(eulerAngles.y, y, _TurnSpeed * Time.deltaTime);
			base.transform.eulerAngles = eulerAngles;
			_MoveState.Parameter = new Vector2(Vector3.Dot(base.transform.right, _MovementDirection), Vector3.Dot(base.transform.forward, _MovementDirection));
			_MoveState.Speed = (ExampleInput.LeftMouseHold ? _SprintMultiplier : 1f);
		}
		else
		{
			_MoveState.Parameter = default(Vector2);
			_MoveState.Speed = 0f;
		}
	}

	private Vector3 GetMovementDirection()
	{
		if (!Physics.Raycast(Camera.main.ScreenPointToRay(ExampleInput.MousePosition), out var hitInfo))
		{
			return default(Vector3);
		}
		Vector3 vector = hitInfo.point - base.transform.position;
		vector.y = 0f;
		float num = _MovementSpeed * _SprintMultiplier * Time.fixedDeltaTime;
		float magnitude = vector.magnitude;
		if (magnitude <= num)
		{
			return default(Vector3);
		}
		return vector / magnitude;
	}

	private void FixedUpdate()
	{
		_Body.velocity = _MoveState.Speed * _MovementSpeed * _MovementDirection;
	}
}
