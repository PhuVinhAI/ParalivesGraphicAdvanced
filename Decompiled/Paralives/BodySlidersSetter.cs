using System.Collections.Generic;
using Setting;

public class BodySlidersSetter : SetterBase
{
	public BodySlidersSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<BodySliders>();
		Type = typeof(BodySliders);
	}

	public BodyPartDiagramSetter AllBodyPartDiagrams_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllBodyPartDiagrams", typeof(BodyPartDiagram[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllBodyPartDiagrams", typeof(BodyPartDiagram), index, guid));
		return new BodyPartDiagramSetter
		{
			Setter = this
		};
	}

	public void AllBodyPartDiagrams_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllBodyPartDiagrams", typeof(BodyPartDiagram[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllBodyPartDiagrams_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllBodyPartDiagrams", typeof(BodyPartDiagram[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public CharacterCreatorZoomRangeSetter AllZoomRanges_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllZoomRanges", typeof(CharacterCreatorZoomRange[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllZoomRanges", typeof(CharacterCreatorZoomRange), index, guid));
		return new CharacterCreatorZoomRangeSetter
		{
			Setter = this
		};
	}

	public void AllZoomRanges_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllZoomRanges", typeof(CharacterCreatorZoomRange[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllZoomRanges_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllZoomRanges", typeof(CharacterCreatorZoomRange[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public RotationRangeSetter AllRotationRanges_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllRotationRanges", typeof(RotationRange[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllRotationRanges", typeof(RotationRange), index, guid));
		return new RotationRangeSetter
		{
			Setter = this
		};
	}

	public void AllRotationRanges_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllRotationRanges", typeof(RotationRange[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllRotationRanges_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllRotationRanges", typeof(RotationRange[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public BodySliderSetter AllSliders_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllSliders", typeof(BodySlider[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllSliders", typeof(BodySlider), index, guid));
		return new BodySliderSetter
		{
			Setter = this
		};
	}

	public void AllSliders_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllSliders", typeof(BodySlider[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllSliders_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllSliders", typeof(BodySlider[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetMinSpacingBetweenLabels(float minSpacingBetweenLabels)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("MinSpacingBetweenLabels", typeof(float), -1, 0uL));
		SetFieldValue(minSpacingBetweenLabels);
	}

	public void SetDeltaMoveMultiplier(float deltaMoveMultiplier)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DeltaMoveMultiplier", typeof(float), -1, 0uL));
		SetFieldValue(deltaMoveMultiplier);
	}

	public void SetSliderUIWidgetOpacityWhenSelected(float sliderUIWidgetOpacityWhenSelected)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SliderUIWidgetOpacityWhenSelected", typeof(float), -1, 0uL));
		SetFieldValue(sliderUIWidgetOpacityWhenSelected);
	}

	public void SetSliderUIWidgetOpactityWhenUnselected(float sliderUIWidgetOpactityWhenUnselected)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SliderUIWidgetOpactityWhenUnselected", typeof(float), -1, 0uL));
		SetFieldValue(sliderUIWidgetOpactityWhenUnselected);
	}

	public void SetVerticalLineTexture(ulong verticalLineTexture)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("VerticalLineTexture", typeof(ulong), -1, 0uL));
		SetFieldValue(verticalLineTexture);
	}

	public void SetHorizontalLineTexture(ulong horizontalLineTexture)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("HorizontalLineTexture", typeof(ulong), -1, 0uL));
		SetFieldValue(horizontalLineTexture);
	}

	public void SetGridTexture(ulong gridTexture)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GridTexture", typeof(ulong), -1, 0uL));
		SetFieldValue(gridTexture);
	}

	public BodySlidersSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
