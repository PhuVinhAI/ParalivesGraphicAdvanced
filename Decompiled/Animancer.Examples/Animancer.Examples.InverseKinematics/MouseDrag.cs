using UnityEngine;

namespace Animancer.Examples.InverseKinematics;

[AddComponentMenu("Animancer/Examples/Inverse Kinematics - Mouse Drag")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.InverseKinematics/MouseDrag")]
public sealed class MouseDrag : MonoBehaviour
{
	private Transform _Dragging;

	private float _Distance;

	private void Update()
	{
		if (ExampleInput.LeftMouseDown)
		{
			if (Physics.Raycast(Camera.main.ScreenPointToRay(ExampleInput.MousePosition), out var hitInfo))
			{
				_Dragging = hitInfo.transform;
				Transform transform = Camera.main.transform;
				_Distance = Vector3.Dot(_Dragging.position - transform.position, transform.forward);
			}
			return;
		}
		if (_Dragging != null && ExampleInput.LeftMouseHold)
		{
			Ray ray = Camera.main.ScreenPointToRay(ExampleInput.MousePosition);
			Transform transform2 = Camera.main.transform;
			Vector3 forward = transform2.forward;
			float num = Vector3.Dot(ray.direction, forward);
			if (num > 0f)
			{
				Vector3 vector = transform2.position + forward * _Distance;
				Vector3 position = ray.origin + ray.direction * Vector3.Dot(vector - ray.origin, forward) / num;
				_Dragging.position = position;
				return;
			}
		}
		_Dragging = null;
	}
}
