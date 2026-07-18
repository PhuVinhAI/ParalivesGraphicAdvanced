using System.Collections.Generic;
using UnityEngine;

public class SplinePathScene : MonoBehaviour
{
	public List<Vector3> controlPoints;

	public float sampleDistance = 1f;

	public int SamplesPerSegment = 20;

	public float lookAheadDistance = 5f;

	private void OnValidate()
	{
		sampleDistance = Mathf.Max(0.1f, sampleDistance);
		SamplesPerSegment = Mathf.Max(2, SamplesPerSegment);
		lookAheadDistance = Mathf.Max(0f, lookAheadDistance);
	}

	private void OnDrawGizmos()
	{
		for (int i = 0; i < controlPoints.Count; i++)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawSphere(controlPoints[i] + base.transform.position, 0.3f);
		}
		if (controlPoints.Count >= 2)
		{
			SplinePath splinePath = new SplinePath(controlPoints, SamplesPerSegment);
			Gizmos.color = Color.green;
			Vector3 vector = splinePath.GetPointAtDistance(0f);
			for (float num = 0f; num <= splinePath.TotalDistance; num += sampleDistance)
			{
				Vector3 pointAtDistance = splinePath.GetPointAtDistance(num);
				Gizmos.DrawLine(vector + base.transform.position, pointAtDistance + base.transform.position);
				vector = pointAtDistance;
			}
			Gizmos.color = Color.cyan;
			Vector3 vector2 = new Vector3(0f, 0.1f, 0f);
			vector = splinePath.GetPointAtDistance(0f);
			for (float num2 = 0f; num2 <= splinePath.TotalDistance; num2 += sampleDistance)
			{
				Vector3 pointAtDistance2 = splinePath.GetPointAtDistance(Mathf.Min(num2 + lookAheadDistance, splinePath.TotalDistance));
				Vector3 vector3 = Vector3.MoveTowards(vector, pointAtDistance2, sampleDistance);
				Gizmos.DrawLine(vector + vector2 + base.transform.position, vector3 + vector2 + base.transform.position);
				vector = vector3;
			}
		}
	}
}
