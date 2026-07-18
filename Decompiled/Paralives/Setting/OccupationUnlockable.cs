using System;
using Unity.Mathematics;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class OccupationUnlockable
{
	public ulong GUID;

	[TranslatedText("OccupationUnlockableName_", "")]
	public string DisplayName;

	public bool Enabled = true;

	public OccupationUnlockableTypes Type;

	[VisibilityBasedOnEnumField("Type", new int[] { 1, 2 }, false, false)]
	[TranslatedText("OccupationUnlockableDescription_", "DisplayName")]
	public ulong Description;

	public float4 DescriptionParameters;

	[Header("Requirements")]
	[VisibilityBasedOnEnumField("Type", new int[] { 1 }, false, false)]
	public bool IsAutoAddedBasedOnRequirements;

	[VisibilityBasedOnEnumField("Type", new int[] { 1, 2 }, false, false)]
	public ContextRequirement[] RequirementsForThisExtraToAppearInUpgradeMode;

	[VisibilityBasedOnEnumField("Type", new int[] { 1, 2 }, false, false)]
	public SchoolJobTypes TypeRequirementForThisExtraToAppearInUpgradeMode;

	[Header("Effects")]
	[VisibilityBasedOnEnumField("Type", new int[] { 2 }, false, false)]
	public Outcome[] InstantExtraEffects;

	[Header("Effects")]
	[VisibilityBasedOnEnumField("Type", new int[] { 1 }, false, false)]
	public OccupationUnlockableScheduleExtra TimeDifferenceType;

	[VisibilityBasedOnEnumField("TimeDifferenceType", new int[] { 1, 2, 3, 4 }, false, false)]
	[Minutes(true)]
	public float TimeDifference;

	[VisibilityBasedOnEnumField("TimeDifferenceType", new int[] { 1, 2, 3, 4 }, false, false)]
	public bool ImpactsSalary;

	[VisibilityBasedOnEnumField("Type", new int[] { 1 }, false, false)]
	public int MoneyBonus;

	[VisibilityBasedOnEnumField("Type", new int[] { 1 }, false, false)]
	public bool IsMoneyBonusMultipliedByVariable;

	[VisibilityBasedOnBoolField("IsMoneyBonusMultipliedByVariable", true)]
	public ContextRequirement MoneyBonusVariable;

	[VisibilityBasedOnEnumField("Type", new int[] { 1 }, false, false)]
	public int StartingValue;

	public Action AddExtraToCharacter;
}
