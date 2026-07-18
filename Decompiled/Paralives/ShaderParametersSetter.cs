using UnityEngine;

public class ShaderParametersSetter : SetterAdHoc
{
	public ShaderParametersSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void Set_Color(Color _Color)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("_Color", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(_Color);
	}

	public void Set_OutlineColor(Color _OutlineColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("_OutlineColor", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(_OutlineColor);
	}

	public void Set_EmissionColor(Color _EmissionColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("_EmissionColor", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(_EmissionColor);
	}

	public void SetEmissionColorIntensity(float emissionColorIntensity)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EmissionColorIntensity", typeof(float), -1, 0uL));
		Setter.SetFieldValue(emissionColorIntensity);
	}

	public void Set_OutlineWidth(float _OutlineWidth)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("_OutlineWidth", typeof(float), -1, 0uL));
		Setter.SetFieldValue(_OutlineWidth);
	}

	public void Set_UseAlphaClipping(bool _UseAlphaClipping)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("_UseAlphaClipping", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(_UseAlphaClipping);
	}

	public void Set_Smoothness(float _Smoothness)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("_Smoothness", typeof(float), -1, 0uL));
		Setter.SetFieldValue(_Smoothness);
	}

	public void Set_Metallic(float _Metallic)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("_Metallic", typeof(float), -1, 0uL));
		Setter.SetFieldValue(_Metallic);
	}
}
