using UnityEngine;

public class ColorAlgorithmTestResultSetter : SetterAdHoc
{
	public ColorAlgorithmTestResultSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetPhenotypeName(string phenotypeName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PhenotypeName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(phenotypeName);
	}

	public void SetColor(Color color)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Color", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(color);
	}
}
