using System;

namespace Setting;

[Flags]
public enum ScheduleDaysOfWeek
{
	None = 0,
	Monday = 1,
	Tuesday = 2,
	Wednesday = 4,
	Thursday = 8,
	Friday = 0x10,
	Saturday = 0x20,
	Sunday = 0x40
}
