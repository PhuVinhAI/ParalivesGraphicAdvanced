using System;

[Flags]
public enum BuildModeTagModes
{
	None = 0,
	WallPlacement = 1,
	FencePlacement = 2,
	WallPainting = 4,
	WallGrid = 8,
	SpecialGrid = 0x10,
	HalfWallPlacement = 0x20
}
