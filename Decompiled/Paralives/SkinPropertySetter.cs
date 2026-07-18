using System.Collections.Generic;
using Setting;
using UnityEngine;

public class SkinPropertySetter : SetterAdHoc
{
	public SkinPropertySetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetTag(ulong tag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Tag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(tag);
	}

	public SkinPropertySetter SkinnedSteps_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinnedSteps", typeof(SkinProperty[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinnedSteps", typeof(SkinProperty), index, guid));
		return new SkinPropertySetter
		{
			Setter = Setter
		};
	}

	public void SkinnedSteps_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinnedSteps", typeof(SkinProperty[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void SkinnedSteps_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinnedSteps", typeof(SkinProperty[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetMesh(ulong mesh)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Mesh", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(mesh);
	}

	public void SetDetailMap(ulong detailMap)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DetailMap", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(detailMap);
	}

	public void SetDecalMap(ulong decalMap)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DecalMap", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(decalMap);
	}

	public SurfaceSkinOverrideSetter Surfaces_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Surfaces", typeof(List<SurfaceSkinOverride>), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Surfaces", typeof(SurfaceSkinOverride), index, guid));
		return new SurfaceSkinOverrideSetter
		{
			Setter = Setter
		};
	}

	public void Surfaces_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Surfaces", typeof(List<SurfaceSkinOverride>), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Surfaces_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Surfaces", typeof(List<SurfaceSkinOverride>), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetFloatValue(float floatValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FloatValue", typeof(float), -1, 0uL));
		Setter.SetFieldValue(floatValue);
	}

	public void SetStringValue(string stringValue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StringValue", typeof(string), -1, 0uL));
		Setter.SetFieldValue(stringValue);
	}

	public OutcomeSetter Outcomes_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(Outcome[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(Outcome), index, guid));
		return new OutcomeSetter
		{
			Setter = Setter
		};
	}

	public void Outcomes_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(Outcome[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Outcomes_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(Outcome[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetCatalogueItem(ulong catalogueItem)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CatalogueItem", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(catalogueItem);
	}

	public void SetSwatchGroup(ulong swatchGroup)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwatchGroup", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(swatchGroup);
	}

	public void SetSwatchGUID(ulong swatchGUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SwatchGUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(swatchGUID);
	}

	public void SetSizeXY(Vector2 sizeXY)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SizeXY", typeof(Vector2), -1, 0uL));
		Setter.SetFieldValue(sizeXY);
	}

	public void SetSizeXYZ(Vector3 sizeXYZ)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SizeXYZ", typeof(Vector3), -1, 0uL));
		Setter.SetFieldValue(sizeXYZ);
	}

	public void SetActionUnit(ulong actionUnit)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionUnit", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(actionUnit);
	}

	public void SetAnimationTag(ulong animationTag)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AnimationTag", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(animationTag);
	}

	public void SetAudioToPlay(ulong audioToPlay)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AudioToPlay", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(audioToPlay);
	}

	public void SetSkinReference(ulong skinReference)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinReference", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skinReference);
	}

	public UlongAndGuidSetter SkinReferences_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinReferences", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinReferences", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void SkinReferences_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinReferences", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void SkinReferences_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkinReferences", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetTextureReference(ulong textureReference)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TextureReference", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(textureReference);
	}

	public void SetTranslationReference(ulong translationReference)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TranslationReference", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(translationReference);
	}

	public void SetSkillRequirement(ulong skillRequirement)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkillRequirement", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skillRequirement);
	}

	public void SetSkillLevelRequirement(int skillLevelRequirement)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SkillLevelRequirement", typeof(int), -1, 0uL));
		Setter.SetFieldValue(skillLevelRequirement);
	}

	public void SetShowSkillInUI(bool showSkillInUI)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ShowSkillInUI", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(showSkillInUI);
	}

	public void SetSuccessRate(ulong successRate)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SuccessRate", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(successRate);
	}

	public void SetPrice(int price)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Price", typeof(int), -1, 0uL));
		Setter.SetFieldValue(price);
	}
}
