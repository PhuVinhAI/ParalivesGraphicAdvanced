using System.Collections.Generic;
using Setting;

public class FreeCameraSetterHARDCODE : SetterBase
{
	public ParaAnimationCurveSetterHARDCODE SpeedToDistanceAttenuationCurve
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("SpeedToDistanceAttenuationCurve", typeof(ParaAnimationCurve), -1, 0uL));
			return new ParaAnimationCurveSetterHARDCODE
			{
				Setter = this
			};
		}
	}

	public FreeCameraSetterHARDCODE()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<FreeCamera>();
		Type = typeof(FreeCamera);
	}

	public void SetLookTargetHeight(float lookTargetHeight)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LookTargetHeight", typeof(float), -1, 0uL));
		SetFieldValue(lookTargetHeight);
	}
}
