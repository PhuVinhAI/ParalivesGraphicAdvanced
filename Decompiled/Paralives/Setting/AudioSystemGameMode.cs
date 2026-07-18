using System;

namespace Setting;

[Flags]
public enum AudioSystemGameMode
{
	None = 0,
	MainMenu = 1,
	LiveMode = 2,
	BuildMode = 4,
	CharacterCreator = 8,
	PauseMenu = 0x10
}
