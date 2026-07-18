using System.Collections.Generic;
using System.Linq;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class TrainTrackManager : MonoBehaviour
{
	public enum TrainStates
	{
		Idle,
		Moving,
		SlowingDownForStation,
		ArrivedAtStation,
		DepartingStation
	}

	public Transform TrainTrackPathParent;

	public bool IsRunning;

	private List<ItemObjectRoot> _trainWagons = new List<ItemObjectRoot>();

	private float _trainTrackLength;

	private List<Vector3> _trainTrackPoints = new List<Vector3>();

	private List<(float x, float length)> _stationPositionAndLength = new List<(float, float)>();

	public TrainStates TrainState = TrainStates.Moving;

	private float _waitRemainingTime;

	private float _trainPosition;

	public static TrainTrackManager Instance { get; set; }

	private void Awake()
	{
		Instance = this;
	}

	public void OnUnloadGame()
	{
		DestroyAndClearAll();
	}

	private void DestroyAndClearAll()
	{
		foreach (ItemObjectRoot trainWagon in _trainWagons)
		{
			if (trainWagon != null)
			{
				Object.Destroy(trainWagon.gameObject);
			}
		}
		_trainWagons.Clear();
		_trainTrackPoints.Clear();
		_stationPositionAndLength.Clear();
		_trainTrackLength = 0f;
		_trainPosition = 0f;
		IsRunning = false;
		TrainState = TrainStates.Idle;
	}

	public void Update()
	{
		if (SavedGameManager.Instance.HasLoadedSavedGame)
		{
			_ = HouseholdManager.Instance.HasCurrentHousehold;
		}
	}

	private void OnDrawGizmos()
	{
		TrainTrack trainTrack = Settings.Get<TrainTrack>();
		if (trainTrack == null)
		{
			return;
		}
		UnityEngine.Random.InitState(1337);
		for (int i = 0; i < TrainTrackPathParent.childCount - 3; i += 3)
		{
			Vector3 position = TrainTrackPathParent.GetChild(i).position;
			Vector3 position2 = TrainTrackPathParent.GetChild(i + 1).position;
			Vector3 position3 = TrainTrackPathParent.GetChild(i + 2).position;
			Vector3 position4 = TrainTrackPathParent.GetChild(i + 3).position;
			List<Vector3> list = (from p in MathService.GetPointsOnBezierCurve(position, position2, position3, position4, trainTrack.TrackPointsPerMeters)
				select new Vector3(p.x, p.y, p.z)).ToList();
			Gizmos.color = Color.HSVToRGB(UnityEngine.Random.value, 1f, 1f);
			Gizmos.DrawWireSphere(position, 0.3f);
			Gizmos.DrawWireSphere(position2, 0.3f);
			Gizmos.DrawWireSphere(position3, 0.3f);
			Gizmos.DrawWireSphere(position4, 0.3f);
			foreach (Vector3 item in list)
			{
				Gizmos.DrawSphere(item, 0.1f);
			}
		}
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

	public void SpawnTrain()
	{
		TrainTrack trainTrack = Settings.Get<TrainTrack>();
		DestroyAndClearAll();
		ResetTrainTrack();
		UlongAndGuid[] trainItems = trainTrack.TrainItems;
		foreach (UlongAndGuid ulongAndGuid in trainItems)
		{
			ItemObjectRoot itemObjectRoot = ScrollingEnvironmentManager.Instance.CreateItem(ulongAndGuid, Vector3.one, Vector3.one);
			if (itemObjectRoot == null)
			{
				Debug.LogError($"Failed to create item with GUID: {ulongAndGuid}");
				continue;
			}
			_trainWagons.Add(itemObjectRoot);
			itemObjectRoot.transform.parent = base.transform;
		}
		UpdateTrainPosition();
	}

	public void ResetTrainTrack()
	{
		TrainTrack trainTrack = Settings.Get<TrainTrack>();
		UnityEngine.Random.InitState(1337);
		_trainTrackPoints.Clear();
		_trainTrackLength = 0f;
		_trainPosition = 0f;
		TrainState = TrainStates.Idle;
		for (int i = 0; i < TrainTrackPathParent.childCount - 3; i += 3)
		{
			Vector3 position = TrainTrackPathParent.GetChild(i).position;
			Vector3 position2 = TrainTrackPathParent.GetChild(i + 1).position;
			Vector3 position3 = TrainTrackPathParent.GetChild(i + 2).position;
			List<Vector3> list = (from p in MathService.GetPointsOnBezierCurve(pointD: TrainTrackPathParent.GetChild(i + 3).position, pointA: position, pointB: position2, pointC: position3, pointsPerMeter: trainTrack.TrackPointsPerMeters)
				select new Vector3(p.x, p.y, p.z)).ToList();
			_trainTrackPoints.AddRange(list);
			float num = 0f;
			for (int num2 = 0; num2 < list.Count - 1; num2++)
			{
				num += math.distance(list[num2], list[num2 + 1]);
			}
			if (TrainTrackPathParent.GetChild(i).TryGetComponent<TrainPathStation>(out var _))
			{
				_stationPositionAndLength.Add((_trainTrackLength, num));
			}
			_trainTrackLength += num;
		}
	}

	public void UpdateTrainPosition()
	{
		if (!IsRunning)
		{
			return;
		}
		TrainTrack trainTrack = Settings.Get<TrainTrack>();
		if (trainTrack == null)
		{
			return;
		}
		if (_trainWagons.Count == 0)
		{
			Debug.LogWarning("No train wagons found. Please spawn a train first.");
			return;
		}
		(float, float) tuple = _stationPositionAndLength.FirstOrDefault(((float x, float length) tuple2) => tuple2.x + tuple2.length > _trainPosition);
		float trainSpeedInMeters = trainTrack.TrainSpeedInMeters;
		_ = _trainPosition;
		switch (TrainState)
		{
		case TrainStates.Moving:
			if (tuple.Item1 > 0f && tuple.Item1 - _trainPosition < trainTrack.TrainSlowDownDistance)
			{
				TrainState = TrainStates.SlowingDownForStation;
			}
			_trainPosition += Time.deltaTime * trainSpeedInMeters;
			break;
		case TrainStates.SlowingDownForStation:
		{
			float num = Mathf.Clamp01((tuple.Item1 + tuple.Item2 - _trainPosition) / (trainTrack.TrainSlowDownDistance + tuple.Item2));
			trainSpeedInMeters *= num;
			_trainPosition += Time.deltaTime * trainSpeedInMeters;
			if (_trainPosition >= tuple.Item1 + tuple.Item2 || trainSpeedInMeters < 0.1f)
			{
				TrainState = TrainStates.ArrivedAtStation;
				_trainPosition = tuple.Item1 + tuple.Item2;
				_waitRemainingTime = trainTrack.TrainWaitTimeAtStation;
			}
			break;
		}
		case TrainStates.ArrivedAtStation:
			_waitRemainingTime -= Time.deltaTime;
			if (_waitRemainingTime <= 0f)
			{
				TrainState = TrainStates.DepartingStation;
			}
			break;
		case TrainStates.DepartingStation:
			_trainPosition += Time.deltaTime * trainSpeedInMeters;
			TrainState = TrainStates.Moving;
			break;
		}
		if (_trainPosition >= _trainTrackLength)
		{
			_trainPosition = 0f;
			TrainState = TrainStates.Moving;
		}
		_ = _trainWagons[0].CubeTransform.FinalSize;
		Vector3 a = GetPositionAtDistance(_trainPosition, _trainTrackPoints, _trainTrackLength);
		float num2 = _trainPosition;
		for (int num3 = 0; num3 < _trainWagons.Count; num3++)
		{
			float x = _trainWagons[num3].CubeTransform.FinalSize.x;
			Vector3 positionAtDistance = GetPositionAtDistance(num2 - x, _trainTrackPoints, _trainTrackLength);
			num2 -= x;
			Vector3 position = Vector3.Lerp(a, positionAtDistance, 0.5f);
			float y = math.degrees(math.atan2(positionAtDistance.x - a.x, positionAtDistance.z - a.z)) - 90f;
			float x2 = Mathf.Sqrt(Mathf.Pow(a.x - positionAtDistance.x, 2f) + Mathf.Pow(a.z - positionAtDistance.z, 2f));
			float z = math.degrees(math.atan2(positionAtDistance.y - a.y, x2));
			_trainWagons[num3].transform.position = position;
			_trainWagons[num3].transform.rotation = Quaternion.Euler(0f, y, z);
			a = positionAtDistance;
		}
	}

	public void StopTrainMovement()
	{
		IsRunning = false;
		TrainState = TrainStates.Idle;
	}

	public void StartTrainMovement()
	{
		IsRunning = true;
		TrainState = TrainStates.Moving;
	}

	public void SetNormalizedPosition(float normalizedPosition)
	{
		if (normalizedPosition < 0f || normalizedPosition > 1f)
		{
			Debug.LogError($"Normalized position {normalizedPosition} is out of bounds. It should be between 0 and 1.");
			return;
		}
		_trainPosition = normalizedPosition * _trainTrackLength;
		UpdateTrainPosition();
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
}
