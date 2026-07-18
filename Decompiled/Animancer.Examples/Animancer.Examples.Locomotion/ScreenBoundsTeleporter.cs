using UnityEngine;

namespace Animancer.Examples.Locomotion;

[AddComponentMenu("Animancer/Examples/Locomotion - Screen Bounds Teleporter")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.Locomotion/ScreenBoundsTeleporter")]
public sealed class ScreenBoundsTeleporter : MonoBehaviour
{
	[SerializeField]
	private BoxCollider _Collider;

	private void Update()
	{
		Camera main = Camera.main;
		if (!(main == null))
		{
			Vector3 position = main.transform.position;
			position.z = 0f;
			base.transform.position = position;
			Vector3 origin = main.ScreenPointToRay(default(Vector3)).origin;
			_Collider.size = (position - origin) * 2f;
		}
	}

	private void OnTriggerExit(Collider collider)
	{
		Vector3 position = collider.transform.position;
		position.x -= (position.x - base.transform.position.x) * 2f;
		collider.transform.position = position;
	}
}
