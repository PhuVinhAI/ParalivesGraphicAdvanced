using System;
using System.Collections.Generic;

namespace Setting;

[Serializable]
public class Personality
{
	public List<PersonalityTraitSaveData> PersonalityTraits = new List<PersonalityTraitSaveData>();
}
