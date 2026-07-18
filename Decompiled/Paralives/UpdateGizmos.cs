using UnityEngine;

public class UpdateGizmos : ParaSystemBase
{
	public override void Update()
	{
		GizmosManager instance = GizmosManager.Instance;
		for (int num = instance.GizmosDestructionTime.Count - 1; num >= 0; num--)
		{
			var (obj, num2) = instance.GizmosDestructionTime[num];
			if (Time.unscaledTime >= num2)
			{
				Object.Destroy(obj);
				instance.GizmosDestructionTime.RemoveAt(num);
			}
		}
	}
}
