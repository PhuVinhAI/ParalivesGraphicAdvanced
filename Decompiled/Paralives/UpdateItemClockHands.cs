using UnityEngine;

public class UpdateItemClockHands : ParaSystemBase
{
	public override void Update()
	{
		foreach (ItemObjectClockHand clockHand in ItemManager.Instance.ClockHands)
		{
			float z = 360f * (clockHand.IsHours ? (ParaTime.MinutesOfDay / 60f / 12f) : (ParaTime.MinutesOfDay % 60f / 60f));
			clockHand.transform.localEulerAngles = new Vector3(clockHand.transform.localEulerAngles.x, clockHand.transform.localEulerAngles.y, z);
		}
	}
}
