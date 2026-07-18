using System.Collections.Generic;

public class StoryboardBenchmarkingData
{
	public ulong CameraElementGUID;

	public string CameraElementDisplayName;

	public List<float> DeltaTimes = new List<float>();

	public float GetAverageFPS()
	{
		float num = 0f;
		foreach (float deltaTime in DeltaTimes)
		{
			num += deltaTime;
		}
		return 1f / (num / (float)DeltaTimes.Count);
	}

	public float GetWorstFPS()
	{
		float num = 0f;
		foreach (float deltaTime in DeltaTimes)
		{
			if (deltaTime > num)
			{
				num = deltaTime;
			}
		}
		return 1f / num;
	}
}
