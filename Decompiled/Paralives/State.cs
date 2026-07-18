using System;

[Flags]
public enum State : long
{
	None = 0L,
	All = -1L,
	MainMenu = 1L,
	Loading = 2L,
	Game = 4L
}
