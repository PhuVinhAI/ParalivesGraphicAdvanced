using System;

namespace Setting;

[Flags]
public enum ColorsVisibility
{
	Color1 = 1,
	Color2 = 2,
	Color3 = 4,
	Color4 = 8,
	Color5 = 0x10,
	Color6 = 0x20
}
