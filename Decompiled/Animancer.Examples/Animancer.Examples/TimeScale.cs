using UnityEngine;

namespace Animancer.Examples;

[AddComponentMenu("Animancer/Examples/Time Scale")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples/TimeScale")]
public sealed class TimeScale : MonoBehaviour
{
	[SerializeField]
	[Range(0f, 1f)]
	private float _Value = 0.5f;

	public float Value
	{
		get
		{
			return _Value;
		}
		set
		{
			_Value = value;
			Time.timeScale = _Value;
		}
	}

	private void Awake()
	{
		Value = _Value;
	}

	private void OnValidate()
	{
		Value = _Value;
	}
}
