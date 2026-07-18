using System;

namespace Setting;

[Flags]
public enum AnimationEffects
{
	None = 0,
	RiggingConstraints = 1,
	AudioTriggers = 2,
	AnimationPlaySpeed = 4,
	AnimationPlaySpeedForLocomotion = 8,
	EventTriggers = 0x10,
	FadeInDuration = 0x20,
	CensoredRectangleOverlay = 0x40,
	Outcomes = 0x80
}
