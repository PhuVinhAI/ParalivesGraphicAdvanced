using UnityEngine;

namespace Animancer.Examples;

[AddComponentMenu("Animancer/Examples/Orbit Controls")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples/OrbitControls")]
[ExecuteAlways]
public sealed class OrbitControls : MonoBehaviour
{
	[SerializeField]
	private Vector3 _FocalPoint = new Vector3(0f, 1f, 0f);

	[SerializeField]
	private Vector3 _Sensitivity = new Vector3(1f, -0.75f, -0.1f);

	[SerializeField]
	private float _MinZoom = 0.5f;

	private float _Distance;

	private void Awake()
	{
		_Distance = Vector3.Distance(_FocalPoint, base.transform.position);
		base.transform.LookAt(_FocalPoint);
	}

	private void Update()
	{
		if (ExampleInput.RightMouseHold)
		{
			Vector2 mousePositionDelta = ExampleInput.MousePositionDelta;
			if (!mousePositionDelta.Equals(default(Vector2)))
			{
				Vector3 localEulerAngles = base.transform.localEulerAngles;
				localEulerAngles.y += mousePositionDelta.x * _Sensitivity.x;
				localEulerAngles.x += mousePositionDelta.y * _Sensitivity.y;
				if (localEulerAngles.x > 180f)
				{
					localEulerAngles.x -= 360f;
				}
				localEulerAngles.x = Mathf.Clamp(localEulerAngles.x, -80f, 80f);
				base.transform.localEulerAngles = localEulerAngles;
			}
		}
		float num = ExampleInput.MouseScrollDelta.y * _Sensitivity.z;
		Vector2 mousePosition = ExampleInput.MousePosition;
		if (num != 0f && mousePosition.x >= 0f && mousePosition.x <= (float)Screen.width && mousePosition.y >= 0f && mousePosition.y <= (float)Screen.height)
		{
			_Distance *= 1f + num;
			if (_Distance < _MinZoom)
			{
				_Distance = _MinZoom;
			}
		}
		UpdatePosition();
	}

	private void UpdatePosition()
	{
		base.transform.position = _FocalPoint - base.transform.forward * _Distance;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = new Color(0.5f, 1f, 0.5f, 1f);
		Gizmos.DrawLine(base.transform.position, _FocalPoint);
	}
}
