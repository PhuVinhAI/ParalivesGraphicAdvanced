using System;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class TogetherCardReferencedOutcome
{
	public ulong GUID;

	public string DisplayName;

	public BrainLogicLine[] OutcomesLogic;

	[Header("Duplication")]
	[InspectorColor("#6CBDBD")]
	[MainModOnly]
	public Action ActionDuplicate;
}
