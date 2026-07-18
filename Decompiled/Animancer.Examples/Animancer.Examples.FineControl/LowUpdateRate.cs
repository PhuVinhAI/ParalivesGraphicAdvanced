using UnityEngine;

namespace Animancer.Examples.FineControl;

[AddComponentMenu("Animancer/Examples/Fine Control - Low Update Rate")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.FineControl/LowUpdateRate")]
public sealed class LowUpdateRate : MonoBehaviour
{
	[SerializeField]
	private AnimancerComponent _Animancer;

	[SerializeField]
	private float _UpdatesPerSecond = 10f;

	private float _LastUpdateTime;

	private void OnEnable()
	{
		_Animancer.Playable.PauseGraph();
		_LastUpdateTime = Time.time;
	}

	private void OnDisable()
	{
		if (_Animancer != null && _Animancer.IsPlayableInitialized)
		{
			_Animancer.Playable.UnpauseGraph();
		}
	}

	private void Update()
	{
		float time = Time.time;
		float num = time - _LastUpdateTime;
		if (num > 1f / _UpdatesPerSecond)
		{
			_Animancer.Evaluate(num);
			_LastUpdateTime = time;
		}
	}
}
