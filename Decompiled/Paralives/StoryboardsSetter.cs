using System;
using System.Collections.Generic;
using Setting;

public class StoryboardsSetter : SetterBase
{
	public ActionSetter ActionStopAllStoryboards
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("ActionStopAllStoryboards", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = this
			};
		}
	}

	public StoryboardsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Storyboards>();
		Type = typeof(Storyboards);
	}

	public StoryboardSetter AllStoryboards_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryboards", typeof(Storyboard[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryboards", typeof(Storyboard), index, guid));
		return new StoryboardSetter
		{
			Setter = this
		};
	}

	public void AllStoryboards_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryboards", typeof(Storyboard[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllStoryboards_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllStoryboards", typeof(Storyboard[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetTrainIntroFocusCamStorytellers(ulong trainIntroFocusCamStorytellers)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TrainIntroFocusCamStorytellers", typeof(ulong), -1, 0uL));
		SetFieldValue(trainIntroFocusCamStorytellers);
	}

	public void SetTrainIntoArriveToTown(ulong trainIntoArriveToTown)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TrainIntoArriveToTown", typeof(ulong), -1, 0uL));
		SetFieldValue(trainIntoArriveToTown);
	}

	public void SetTrainIntroWagon2Unlocked(ulong trainIntroWagon2Unlocked)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TrainIntroWagon2Unlocked", typeof(ulong), -1, 0uL));
		SetFieldValue(trainIntroWagon2Unlocked);
	}

	public void SetTrainIntroWagon3Unlocked(ulong trainIntroWagon3Unlocked)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TrainIntroWagon3Unlocked", typeof(ulong), -1, 0uL));
		SetFieldValue(trainIntroWagon3Unlocked);
	}

	public void SetExpressKeyboardShortcutStoryboard(ulong expressKeyboardShortcutStoryboard)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ExpressKeyboardShortcutStoryboard", typeof(ulong), -1, 0uL));
		SetFieldValue(expressKeyboardShortcutStoryboard);
	}

	public StoryboardsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
