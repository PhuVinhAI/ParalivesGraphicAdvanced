using Setting;
using UnityEngine;

public class EquipmentTextureSetter : SetterAdHoc
{
	public EquipmentTextureSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetTextureGUID(ulong textureGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TextureGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(textureGUID);
	}

	public void SetMaskTextureGUID(ulong maskTextureGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaskTextureGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(maskTextureGUID);
	}

	public void SetAllowsPatterns(bool allowsPatterns)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AllowsPatterns", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(allowsPatterns);
	}

	public void SetZOrderLayer(ulong zOrderLayer)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ZOrderLayer", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(zOrderLayer);
	}

	public void SetHasAlternateZOrder(bool hasAlternateZOrder)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HasAlternateZOrder", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(hasAlternateZOrder);
	}

	public void SetAlternateZOrder(ulong alternateZOrder)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AlternateZOrder", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(alternateZOrder);
	}

	public void SetShaderType(ShaderType shaderType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ShaderType", typeof(ShaderType), -1, 0uL));
		Setter.SetFieldValue(shaderType);
	}

	public void SetColor(Color color)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Color", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(color);
	}

	public void SetTextureType(TextureType textureType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TextureType", typeof(TextureType), -1, 0uL));
		Setter.SetFieldValue(textureType);
	}

	public void SetGlobalColor(ulong globalColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GlobalColor", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(globalColor);
	}

	public void SetUseSpecificSwatchColorIndex(bool useSpecificSwatchColorIndex)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UseSpecificSwatchColorIndex", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(useSpecificSwatchColorIndex);
	}

	public void SetSpecificSwatchColorIndexToUse(int specificSwatchColorIndexToUse)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SpecificSwatchColorIndexToUse", typeof(int), -1, 0uL));
		Setter.SetFieldValue(specificSwatchColorIndexToUse);
	}

	public void SetSide(BodySides side)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Side", typeof(BodySides), -1, 0uL));
		Setter.SetFieldValue(side);
	}

	public void SetTextureCondition(ulong textureCondition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TextureCondition", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(textureCondition);
	}

	public void SetMustMeetCondition(bool mustMeetCondition)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MustMeetCondition", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(mustMeetCondition);
	}
}
