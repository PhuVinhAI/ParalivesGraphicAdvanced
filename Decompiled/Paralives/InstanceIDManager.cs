using UnityEngine;

public class InstanceIDManager : MonoBehaviour
{
	public static InstanceIDManager Instance { get; private set; }

	public int LatestInstanceID { get; set; }

	private void Awake()
	{
		Instance = this;
	}

	public static int Get()
	{
		return ++Instance.LatestInstanceID;
	}

	public void ResetLatestInstanceID()
	{
		LatestInstanceID = 0;
	}

	public void SetHighestInstanceID(int value)
	{
		if (value > LatestInstanceID)
		{
			LatestInstanceID = value;
		}
	}
}
