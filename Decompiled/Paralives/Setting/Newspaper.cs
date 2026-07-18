using System;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Newspaper
{
	public ulong GUID;

	[TranslatedText("Newspaper_", "")]
	public string DisplayName;

	[AssetInspector(AssetType.Texture)]
	public ulong Icon;

	public bool EnableGenerationOfNewIssues = true;

	[Header("Publishing Parameters")]
	[Tooltip("On which days of the week this newspaper is generated and published.")]
	public NewspaperPublishingFrequency PublishingFrequency;

	[VisibilityBasedOnEnumField("PublishingFrequency", 1, false, false)]
	public IntAndGuid[] DaysOfTheWeek;

	[Tooltip("The hours and minutes at which this newspaper is generated and published on a given day.")]
	[Minutes(false)]
	public float PublishingTime;

	public int NumberOfArticlesPerIssue;

	public float ScoreTresholdForGaranteedPick;

	public int PickRandomArticlesAmongTopX;

	[Header("Test")]
	public Action ActionGenerateNewspaperIssue;
}
