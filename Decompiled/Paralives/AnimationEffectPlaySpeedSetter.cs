public class AnimationEffectPlaySpeedSetter : SetterAdHoc
{
	public AnimationEffectPlaySpeedSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetRandomizePlaySpeed(bool randomizePlaySpeed)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RandomizePlaySpeed", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(randomizePlaySpeed);
	}

	public void SetPlaySpeed(float playSpeed)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PlaySpeed", typeof(float), -1, 0uL));
		Setter.SetFieldValue(playSpeed);
	}

	public void SetMinPlaySpeed(float minPlaySpeed)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MinPlaySpeed", typeof(float), -1, 0uL));
		Setter.SetFieldValue(minPlaySpeed);
	}

	public void SetMaxPlaySpeed(float maxPlaySpeed)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaxPlaySpeed", typeof(float), -1, 0uL));
		Setter.SetFieldValue(maxPlaySpeed);
	}
}
