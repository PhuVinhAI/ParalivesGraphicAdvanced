using UnityEngine;

namespace Animancer.Examples.FineControl;

[AddComponentMenu("Animancer/Examples/Fine Control - Dynamic Update Rate")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.FineControl/DynamicUpdateRate")]
public sealed class DynamicUpdateRate : MonoBehaviour
{
	[SerializeField]
	private LowUpdateRate _LowUpdateRate;

	[SerializeField]
	private TextMesh _TextMesh;

	[SerializeField]
	private float _SlowUpdateDistance = 5f;

	private Transform _Camera;

	private void Awake()
	{
		_Camera = Camera.main.transform;
	}

	private void Update()
	{
		float sqrMagnitude = (_Camera.position - base.transform.position).sqrMagnitude;
		_LowUpdateRate.enabled = sqrMagnitude > _SlowUpdateDistance * _SlowUpdateDistance;
		float num = Mathf.Sqrt(sqrMagnitude);
		string arg = (_LowUpdateRate.enabled ? "Slowly" : "Normally");
		_TextMesh.text = $"Distance {num}\nUpdating {arg}\n\nDynamic Rate";
	}
}
