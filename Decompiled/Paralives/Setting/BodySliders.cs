using System.Linq;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class BodySliders : SettingBase
{
	[Header("New Settings for slider diagrams")]
	public BodyPartDiagram[] AllBodyPartDiagrams;

	[Header("Ranges")]
	public CharacterCreatorZoomRange[] AllZoomRanges;

	public RotationRange[] AllRotationRanges;

	[Header("Old Settings for fancy sliders")]
	public BodySlider[] AllSliders;

	[Header("UI Settings")]
	public float MinSpacingBetweenLabels;

	public float DeltaMoveMultiplier;

	[Slider(0f, 1f)]
	[Round(2)]
	public float SliderUIWidgetOpacityWhenSelected;

	[Slider(0f, 1f)]
	[Round(2)]
	public float SliderUIWidgetOpactityWhenUnselected;

	[AssetInspector(AssetType.Texture)]
	public ulong VerticalLineTexture;

	[AssetInspector(AssetType.Texture)]
	public ulong HorizontalLineTexture;

	[AssetInspector(AssetType.Texture)]
	public ulong GridTexture;

	public CharacterCreatorZoomRange GetZoomRangeByGUID(ulong guid)
	{
		CharacterCreatorZoomRange[] allZoomRanges = AllZoomRanges;
		foreach (CharacterCreatorZoomRange characterCreatorZoomRange in allZoomRanges)
		{
			if (characterCreatorZoomRange.GUID == guid)
			{
				return characterCreatorZoomRange;
			}
		}
		return null;
	}

	public RotationRange GetRotationRangeByGUID(ulong guid)
	{
		RotationRange[] allRotationRanges = AllRotationRanges;
		foreach (RotationRange rotationRange in allRotationRanges)
		{
			if (rotationRange.GUID == guid)
			{
				return rotationRange;
			}
		}
		return null;
	}

	public BodySlider GetBodySliderByGUID(ulong guid)
	{
		BodySlider[] allSliders = AllSliders;
		foreach (BodySlider bodySlider in allSliders)
		{
			if (bodySlider.GUID == guid)
			{
				return bodySlider;
			}
		}
		return null;
	}

	public BodyPartDiagram GetBodyPartDiagramByGUID(ulong guid)
	{
		BodyPartDiagram[] allBodyPartDiagrams = AllBodyPartDiagrams;
		foreach (BodyPartDiagram bodyPartDiagram in allBodyPartDiagrams)
		{
			if (bodyPartDiagram.GUID == guid)
			{
				return bodyPartDiagram;
			}
		}
		return null;
	}

	public BodyPartDiagram GetBodyPartDiagramThatContainsDiagramHandle(DiagramHandle diagramHandle)
	{
		return AllBodyPartDiagrams.FirstOrDefault((BodyPartDiagram d) => d.Handles.Contains(diagramHandle));
	}

	public BodyPartDiagram GetBodyPartDiagramByTag(ulong tagGuid)
	{
		BodyPartDiagram[] allBodyPartDiagrams = AllBodyPartDiagrams;
		foreach (BodyPartDiagram bodyPartDiagram in allBodyPartDiagrams)
		{
			if (bodyPartDiagram.CharacterCreatorTag == tagGuid)
			{
				return bodyPartDiagram;
			}
		}
		return null;
	}
}
