using System;
using Setting;

public class NewspaperSetter : SetterAdHoc
{
	public ActionSetter ActionGenerateNewspaperIssue
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionGenerateNewspaperIssue", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public NewspaperSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public void SetIcon(ulong icon)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Icon", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(icon);
	}

	public void SetEnableGenerationOfNewIssues(bool enableGenerationOfNewIssues)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("EnableGenerationOfNewIssues", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(enableGenerationOfNewIssues);
	}

	public void SetPublishingFrequency(NewspaperPublishingFrequency publishingFrequency)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PublishingFrequency", typeof(NewspaperPublishingFrequency), -1, 0uL));
		Setter.SetFieldValue(publishingFrequency);
	}

	public IntAndGuidSetter DaysOfTheWeek_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DaysOfTheWeek", typeof(IntAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DaysOfTheWeek", typeof(IntAndGuid), index, guid));
		return new IntAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void DaysOfTheWeek_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DaysOfTheWeek", typeof(IntAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void DaysOfTheWeek_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DaysOfTheWeek", typeof(IntAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetPublishingTime(float publishingTime)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PublishingTime", typeof(float), -1, 0uL));
		Setter.SetFieldValue(publishingTime);
	}

	public void SetNumberOfArticlesPerIssue(int numberOfArticlesPerIssue)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NumberOfArticlesPerIssue", typeof(int), -1, 0uL));
		Setter.SetFieldValue(numberOfArticlesPerIssue);
	}

	public void SetScoreTresholdForGaranteedPick(float scoreTresholdForGaranteedPick)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScoreTresholdForGaranteedPick", typeof(float), -1, 0uL));
		Setter.SetFieldValue(scoreTresholdForGaranteedPick);
	}

	public void SetPickRandomArticlesAmongTopX(int pickRandomArticlesAmongTopX)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PickRandomArticlesAmongTopX", typeof(int), -1, 0uL));
		Setter.SetFieldValue(pickRandomArticlesAmongTopX);
	}
}
