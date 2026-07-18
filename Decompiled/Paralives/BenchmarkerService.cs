using System;
using UnityEngine;

public class BenchmarkerService : MonoBehaviour
{
	public static BenchmarkerService instance;

	private Action<float> onBenchmarkDone;

	private float timeLeftOnBenchmark;

	private bool benchmarking;

	private int nbOfSamples;

	private void Start()
	{
		instance = this;
	}

	public void RunBenchmark(Action<float> onBenchmarkDoneCallback)
	{
		onBenchmarkDone = onBenchmarkDoneCallback;
		timeLeftOnBenchmark = 15f;
		nbOfSamples = 0;
		benchmarking = true;
	}

	private void Update()
	{
		if (benchmarking)
		{
			nbOfSamples++;
			timeLeftOnBenchmark -= Time.deltaTime;
			if (timeLeftOnBenchmark < 0f)
			{
				benchmarking = false;
				float num = 15f / (float)nbOfSamples;
				float obj = 1f / num;
				onBenchmarkDone(obj);
			}
		}
	}
}
