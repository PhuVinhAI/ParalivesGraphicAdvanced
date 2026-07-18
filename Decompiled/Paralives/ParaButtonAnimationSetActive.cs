using UnityEngine;

public class ParaButtonAnimationSetActive : ParaButtonAnimationBase
{
	public GameObject Target;

	private void LateUpdate()
	{
		Target.SetActive(base.IsStateActive);
	}
}
