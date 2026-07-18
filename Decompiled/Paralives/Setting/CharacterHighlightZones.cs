using UnityEngine;

namespace Setting;

public class CharacterHighlightZones : SettingBase
{
	public CharacterHighlightZoneColorDefinition[] ZoneColorDefinitions;

	public CharacterHighlightZone[] HighlightZones;

	public Color HighlightColor;

	[Tooltip("A zone will match a color if it is in that range of the value")]
	public float Precision = 0.01f;

	public CharacterHighlightZoneColorDefinition GetColorZoneDefinition(ulong mainTag, float zoomDistanceRatio)
	{
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		CharacterHighlightZoneColorDefinition[] zoneColorDefinitions = ZoneColorDefinitions;
		foreach (CharacterHighlightZoneColorDefinition characterHighlightZoneColorDefinition in zoneColorDefinitions)
		{
			if (mainTag == characterHighlightZoneColorDefinition.CharacterCreatorMainTag)
			{
				ZoomRange zoomRangeByGUID = characterCreatorTags.GetZoomRangeByGUID(characterHighlightZoneColorDefinition.ZoomRangeGUID);
				if (!(zoomDistanceRatio > zoomRangeByGUID.MaxZoomLevel) && !(zoomDistanceRatio < zoomRangeByGUID.MinZoomLevel))
				{
					return characterHighlightZoneColorDefinition;
				}
			}
		}
		return null;
	}
}
