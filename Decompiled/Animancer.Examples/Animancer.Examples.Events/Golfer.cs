using UnityEngine;

namespace Animancer.Examples.Events;

[AddComponentMenu("Animancer/Examples/Golf Events - Golfer")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Events/Golfer")]
public sealed class Golfer : MonoBehaviour
{
	private const string HitEventName = "Hit";

	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private ClipTransition _Ready;

	[SerializeField]
	private ClipTransition _Swing;

	[SerializeField]
	private Rigidbody _Ball;

	[SerializeField]
	private Vector3 _HitVelocity = new Vector3(0f, 10f, 10f);

	[SerializeField]
	private float _BallReturnHeight = -10f;

	private Vector3 _BallStartPosition;

	private void Awake()
	{
		_BallStartPosition = _Ball.position;
		_Ball.isKinematic = true;
		_Swing.Events.SetCallback("Hit", HitBall);
		_Swing.Events.OnEnd = EndSwing;
		_Animancer.Play(_Ready);
	}

	private void ResetBall()
	{
		_Ball.isKinematic = true;
		_Ball.position = _BallStartPosition;
	}

	private void Update()
	{
		if (_Ball.isKinematic)
		{
			if (ExampleInput.LeftMouseDown)
			{
				_Animancer.Play(_Swing);
			}
		}
		else if (_Ball.position.y < _BallReturnHeight)
		{
			ResetBall();
		}
	}

	private void HitBall()
	{
		_Ball.isKinematic = false;
		_Ball.velocity = _HitVelocity;
	}

	private void EndSwing()
	{
		float fadeOutDuration = AnimancerEvent.GetFadeOutDuration();
		_Animancer.Play(_Ready, fadeOutDuration);
	}
}
