using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

[ExecuteInEditMode]
public class BezierTest : MonoBehaviour
{
	public enum TrainStates
	{
		Idle,
		Moving,
		SlowingDownForStation,
		ArrivedAtStation,
		DepartingStation
	}

	public float PointsPerMeters = 2f;

	public float TrainSlowDownDistance;

	public float TrainSpeedInMeters = 1f;

	public float TrainWaitTimeAtStation = 5f;

	[Min(0.1f)]
	public float WagonSize = 1f;

	private float _trainTrackLength;

	private List<Vector3> _trainTrackPoints = new List<Vector3>();

	private List<(float x, float length)> _stationPositionAndLength = new List<(float, float)>();

	public float _trainPosition;

	public bool Reset;

	public Transform[] TrainObjects;

	public TrainStates TrainState = TrainStates.Moving;

	private float _waitRemainingTime;

	private void Start()
	{
		Reset = true;
		_trainPosition = 0f;
	}

	private void Update()
	{
		if (Reset)
		{
			DoReset();
			Reset = false;
			_trainPosition = 0f;
			TrainState = TrainStates.Moving;
		}
		(float, float) tuple = _stationPositionAndLength.FirstOrDefault(((float x, float length) x) => x.x + x.length > _trainPosition);
		float trainSpeedInMeters = TrainSpeedInMeters;
		_ = _trainPosition;
		switch (TrainState)
		{
		case TrainStates.Moving:
			if (tuple.Item1 > 0f && tuple.Item1 - _trainPosition < TrainSlowDownDistance)
			{
				TrainState = TrainStates.SlowingDownForStation;
			}
			_trainPosition += Time.deltaTime * trainSpeedInMeters;
			break;
		case TrainStates.SlowingDownForStation:
		{
			float num = Mathf.Clamp01((tuple.Item1 + tuple.Item2 - _trainPosition) / (TrainSlowDownDistance + tuple.Item2));
			trainSpeedInMeters *= num;
			Debug.Log($"\tSlowing down for station. Speed: {trainSpeedInMeters}, a: {tuple.Item1 + tuple.Item2 - _trainPosition} / {TrainSlowDownDistance + tuple.Item2} = {num}");
			_trainPosition += Time.deltaTime * trainSpeedInMeters;
			if (_trainPosition >= tuple.Item1 + tuple.Item2 || trainSpeedInMeters < 0.1f)
			{
				TrainState = TrainStates.ArrivedAtStation;
				_trainPosition = tuple.Item1 + tuple.Item2;
				_waitRemainingTime = TrainWaitTimeAtStation;
				Debug.Log("Train has arrived at the station. at " + _trainPosition);
			}
			break;
		}
		case TrainStates.ArrivedAtStation:
			_waitRemainingTime -= Time.deltaTime;
			if (_waitRemainingTime <= 0f)
			{
				TrainState = TrainStates.DepartingStation;
				Debug.Log("Train is departing from the station.");
			}
			break;
		case TrainStates.DepartingStation:
			_trainPosition += Time.deltaTime * trainSpeedInMeters;
			if (_trainPosition >= tuple.Item1 + tuple.Item2 + TrainSlowDownDistance)
			{
				TrainState = TrainStates.Moving;
				Debug.Log("Train has departed from the station.");
			}
			break;
		}
		if (_trainPosition >= _trainTrackLength)
		{
			_trainPosition = 0f;
			Debug.Log("Train has completed a loop, resetting position.");
			TrainState = TrainStates.Moving;
		}
		Vector3 a = GetPositionAtDistance(_trainPosition, _trainTrackPoints, _trainTrackLength);
		for (int num2 = 0; num2 < TrainObjects.Length; num2++)
		{
			Vector3 positionAtDistance = GetPositionAtDistance(_trainPosition - (float)(1 + num2) * WagonSize, _trainTrackPoints, _trainTrackLength);
			Vector3 position = Vector3.Lerp(a, positionAtDistance, 0.5f);
			TrainObjects[num2].position = position;
			a = positionAtDistance;
		}
	}

	private void DoReset()
	{
		_trainTrackPoints.Clear();
		_trainTrackLength = 0f;
		for (int i = 0; i < base.transform.childCount - 3; i += 3)
		{
			Vector3 position = base.transform.GetChild(i).position;
			Vector3 position2 = base.transform.GetChild(i + 1).position;
			Vector3 position3 = base.transform.GetChild(i + 2).position;
			List<Vector3> list = (from p in MathService.GetPointsOnBezierCurve(pointD: base.transform.GetChild(i + 3).position, pointA: position, pointB: position2, pointC: position3, pointsPerMeter: PointsPerMeters)
				select new Vector3(p.x, p.y, p.z)).ToList();
			_trainTrackPoints.AddRange(list);
			float num = 0f;
			for (int num2 = 0; num2 < list.Count - 1; num2++)
			{
				num += math.distance(list[num2], list[num2 + 1]);
			}
			if (base.transform.GetChild(i).TryGetComponent<TrainPathStation>(out var _))
			{
				_stationPositionAndLength.Add((_trainTrackLength, num));
			}
			_trainTrackLength += num;
		}
	}

	private void OnDrawGizmos()
	{
		UnityEngine.Random.InitState(1337);
		if (_trainTrackPoints.Count == 0 || _trainTrackLength <= 0f)
		{
			return;
		}
		for (int i = 0; i < base.transform.childCount - 3; i += 3)
		{
			Vector3 position = base.transform.GetChild(i).position;
			Vector3 position2 = base.transform.GetChild(i + 1).position;
			Vector3 position3 = base.transform.GetChild(i + 2).position;
			Vector3 position4 = base.transform.GetChild(i + 3).position;
			if (base.transform.GetChild(i).TryGetComponent<TrainPathStation>(out var _))
			{
				Gizmos.DrawLine(position, position + Vector3.up * 2f);
				Gizmos.DrawLine(position4 + Vector3.up * 2f, position + Vector3.up * 2f);
				Gizmos.DrawLine(position4, position4 + Vector3.up * 2f);
			}
			Gizmos.color = Color.HSVToRGB(UnityEngine.Random.value, 1f, 1f);
			Gizmos.DrawWireSphere(position, 0.3f);
			Gizmos.DrawWireSphere(position2, 0.3f);
			Gizmos.DrawWireSphere(position3, 0.3f);
			Gizmos.DrawWireSphere(position4, 0.3f);
		}
		Vector3 vector = GetPositionAtDistance(_trainPosition, _trainTrackPoints, _trainTrackLength);
		Gizmos.color = Color.HSVToRGB(UnityEngine.Random.value, 1f, 1f);
		Gizmos.DrawWireSphere(vector, 0.1f);
		for (int j = 0; j < TrainObjects.Length; j++)
		{
			Gizmos.color = Color.HSVToRGB(UnityEngine.Random.value, 1f, 1f);
			Vector3 positionAtDistance = GetPositionAtDistance(_trainPosition - (float)(j + 1) * WagonSize, _trainTrackPoints, _trainTrackLength);
			Gizmos.DrawLine(vector + Vector3.up * 0.1f, positionAtDistance + Vector3.up * 0.1f);
			Vector3 vector2 = Vector3.Lerp(vector, positionAtDistance, 0.5f);
			Gizmos.DrawSphere(vector2 + Vector3.up * 0.1f, 0.2f);
			TrainObjects[j].position = vector2;
			float y = math.degrees(math.atan2(positionAtDistance.x - vector.x, positionAtDistance.z - vector.z));
			float x = math.degrees(math.atan2(vector.y - positionAtDistance.y, positionAtDistance.z - vector.z));
			TrainObjects[j].rotation = Quaternion.Euler(x, y, 0f);
			vector = positionAtDistance;
		}
	}

	private Vector3 GetPositionAtDistance(float positionOnPath, List<Vector3> trainTrackPoints, float trainTrackLength)
	{
		float num = positionOnPath % trainTrackLength;
		float num2 = 0f;
		for (int i = 0; i < trainTrackPoints.Count - 1; i++)
		{
			float num3 = math.distance(trainTrackPoints[i], trainTrackPoints[i + 1]);
			if (num3 != 0f)
			{
				if (num2 + num3 >= num)
				{
					float s = (num - num2) / num3;
					return math.lerp(trainTrackPoints[i], trainTrackPoints[i + 1], s);
				}
				num2 += num3;
			}
		}
		return trainTrackPoints[trainTrackPoints.Count - 1];
	}

	private Vector3 GetPositionAtTime(float positionOnTrack, List<Vector3> allPoints, float totalLength)
	{
		float num = positionOnTrack * totalLength;
		float num2 = 0f;
		for (int i = 0; i < allPoints.Count - 1; i++)
		{
			float num3 = math.distance(allPoints[i], allPoints[i + 1]);
			if (num2 + num3 >= num)
			{
				float s = (num - num2) / num3;
				return math.lerp(allPoints[i], allPoints[i + 1], s);
			}
			num2 += num3;
		}
		return allPoints[allPoints.Count - 1];
	}
}
