using System.Collections.Generic;
using UnityEngine;

public class SplinePath
{
	private struct PathSample
	{
		public Vector3 position;

		public float distance;
	}

	private readonly List<PathSample> _samples = new List<PathSample>();

	public float TotalDistance { get; private set; }

	public Vector3 StartPosition
	{
		get
		{
			if (_samples.Count <= 0)
			{
				return Vector3.zero;
			}
			return _samples[0].position;
		}
	}

	public Vector3 EndPosition
	{
		get
		{
			if (_samples.Count <= 0)
			{
				return Vector3.zero;
			}
			return _samples[_samples.Count - 1].position;
		}
	}

	public SplinePath(List<Vector3> controlPoints, int samplesPerSegment = 20)
	{
		TotalDistance = 0f;
		_samples.Clear();
		if (controlPoints.Count < 2)
		{
			return;
		}
		for (int i = 0; i < controlPoints.Count - 1; i++)
		{
			Vector3 vector = ((i == 0) ? controlPoints[i] : controlPoints[i - 1]);
			Vector3 vector2 = controlPoints[i];
			Vector3 vector3 = controlPoints[i + 1];
			Vector3 vector4 = ((i + 2 < controlPoints.Count) ? controlPoints[i + 2] : controlPoints[i + 1]);
			for (int j = 0; j <= samplesPerSegment; j++)
			{
				float num = (float)j / (float)samplesPerSegment;
				Vector3 vector5 = 0.5f * (2f * vector2 + (-vector + vector3) * num + (2f * vector - 5f * vector2 + 4f * vector3 - vector4) * num * num + (-vector + 3f * vector2 - 3f * vector3 + vector4) * num * num * num);
				if (_samples.Count > 0)
				{
					float num2 = Vector3.Distance(_samples[_samples.Count - 1].position, vector5);
					TotalDistance += num2;
				}
				_samples.Add(new PathSample
				{
					position = vector5,
					distance = TotalDistance
				});
			}
		}
	}

	public int GetLastPassedWaypoint(float currentDistance)
	{
		return 0;
	}

	public (Vector3, int) GetPointAtDistance(float distance, int startingWaypointIndex = 0)
	{
		if (_samples.Count == 0)
		{
			return (Vector3.zero, startingWaypointIndex);
		}
		if (distance <= 0f)
		{
			return (_samples[0].position, startingWaypointIndex);
		}
		if (distance >= TotalDistance)
		{
			return (_samples[_samples.Count - 1].position, _samples.Count - 1);
		}
		for (int i = startingWaypointIndex + 1; i < _samples.Count; i++)
		{
			if (_samples[i].distance >= distance)
			{
				PathSample pathSample = _samples[i - 1];
				PathSample pathSample2 = _samples[i];
				float num = pathSample2.distance - pathSample.distance;
				float t = (distance - pathSample.distance) / num;
				return (Vector3.Lerp(pathSample.position, pathSample2.position, t), i - 1);
			}
		}
		return (_samples[_samples.Count - 1].position, _samples.Count - 1);
	}

	public Vector3 GetPointAtDistance(float distance)
	{
		if (_samples.Count == 0)
		{
			return Vector3.zero;
		}
		if (distance <= 0f)
		{
			return _samples[0].position;
		}
		if (distance >= TotalDistance)
		{
			return _samples[_samples.Count - 1].position;
		}
		for (int i = 1; i < _samples.Count; i++)
		{
			if (_samples[i].distance >= distance)
			{
				PathSample pathSample = _samples[i - 1];
				PathSample pathSample2 = _samples[i];
				float num = pathSample2.distance - pathSample.distance;
				float t = (distance - pathSample.distance) / num;
				return Vector3.Lerp(pathSample.position, pathSample2.position, t);
			}
		}
		return _samples[_samples.Count - 1].position;
	}
}
