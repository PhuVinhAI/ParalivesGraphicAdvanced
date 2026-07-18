using System;

[Flags]
public enum InspectorFilterTypes
{
	None = 0,
	CharacterModelGUID = 1,
	CharacterCreatorTag = 2,
	CharacterYOffset = 4,
	ItemPriceRange = 8
}
