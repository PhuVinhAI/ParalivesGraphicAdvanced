using UnityEngine;

public class VisualisationEndTurn : MonoBehaviour
{
	private const float DISTANCE_END_ANIMATION = 0.25f;

	private const float DISTANCE_BY_WALK = 1f;

	private const float DISTANCE_BY_HALF_WALK = 0.5f;

	public float resolution = 0.1f;

	public float length = 2f;

	public float graph2Resolution = 0.1f;

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.black;
		Gizmos.color = Color.black;
		_ = resolution;
		_ = 0f;
	}
}
