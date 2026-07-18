using System;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class BrainTriggerAndLogic
{
	public bool Enabled = true;

	public BrainLogicRunTypes RunOn;

	public ulong GUID;

	[TranslatedText("BrainLogic_", "")]
	public string DisplayName;

	[Tooltip("One of the triggers must be true")]
	public BrainTrigger[] Triggers;

	public ExecuteBrainLogicOn ExecuteLogicOn;

	[VisibilityBasedOnEnumField("ExecuteLogicOn", new int[] { 1, 2 }, false, false)]
	public bool OtherCharactersMustBeInTheSameHousehold = true;

	[VisibilityBasedOnEnumField("ExecuteLogicOn", new int[] { 1, 2 }, false, false)]
	public BrainLogicOtherCharacterTargetLocationTypes OtherCharacterTargetLocationType;

	public BrainLogicLine[] Logic;

	[Header("Duplication")]
	[InspectorColor("#6CBDBD")]
	[MainModOnly]
	public Action ActionDuplicate;

	[Header("Dev")]
	public bool PrintSteps;
}
