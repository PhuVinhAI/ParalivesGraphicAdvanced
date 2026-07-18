using UnityEngine;

public class StoryboardFogSetter : SetterAdHoc
{
	public StoryboardFogSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetFogIntensity(float fogIntensity)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FogIntensity", typeof(float), -1, 0uL));
		Setter.SetFieldValue(fogIntensity);
	}

	public void SetOverrideFogColor(bool overrideFogColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideFogColor", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideFogColor);
	}

	public void SetFogColor(Color fogColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FogColor", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(fogColor);
	}
}
