using Setting;
using UnityEngine;

public class SocialClusterDebugRaycast : MonoBehaviour
{
	public static float PositionBallSize = 0.4f;

	private MeshRenderer _meshRenderer;

	private Collider _collider;

	private void Update()
	{
		_collider.enabled = Settings.Get<SocialClusters>().EnableSocialClusterDebug;
	}

	private void OnMouseUp()
	{
	}

	public static SocialClusterDebugRaycast CreateGizmos(Vector3 raycastPosition, RaycastHit hit, bool pathable)
	{
		if (!Settings.Get<SocialClusters>().EnableSocialClusterDebug)
		{
			return null;
		}
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
		if (hit.transform != null)
		{
			gameObject.transform.position = hit.point;
		}
		else
		{
			gameObject.transform.position = raycastPosition - Vector3.up * 1f;
		}
		gameObject.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
		MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
		Collider component2 = gameObject.GetComponent<Collider>();
		component2.isTrigger = true;
		if (hit.transform == null)
		{
			component.material.color = Color.gray;
		}
		else if (pathable)
		{
			component.material.color = Color.green;
		}
		else
		{
			component.material.color = Color.red;
		}
		gameObject.name = "DEBUG Candidate";
		SocialClusterDebugRaycast socialClusterDebugRaycast = component.gameObject.AddComponent<SocialClusterDebugRaycast>();
		socialClusterDebugRaycast._meshRenderer = component;
		socialClusterDebugRaycast._collider = component2;
		return socialClusterDebugRaycast;
	}
}
