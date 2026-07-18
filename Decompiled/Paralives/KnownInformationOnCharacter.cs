using System;

[Flags]
public enum KnownInformationOnCharacter
{
	Nickname = 1,
	Age = 2,
	RomanticSituation = 4,
	FamilySituation = 8,
	Address = 0x10,
	Occupation = 0x20,
	Wants = 0x40,
	Skills = 0x80,
	Secret = 0x100,
	Vibe = 0x200,
	Talent = 0x400,
	SocialSkill = 0x800,
	Salary = 0x1000,
	Count = 0x10
}
