using UnityEngine;

public class StoryCardRaritySetter : SetterAdHoc
{
	public StoryCardRaritySetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public void SetWeight(int weight)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Weight", typeof(int), -1, 0uL));
		Setter.SetFieldValue(weight);
	}

	public void SetDisplayColor(Color displayColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayColor", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(displayColor);
	}
}
