using System;
using Setting;

public class StoryboardSetter : SetterAdHoc
{
	public ActionSetter ActionPlayStoryboard
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionPlayStoryboard", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionSetter ActionDuplicate
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionDuplicate", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public StoryboardSetter Reset()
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

	public StoryboardElementSetter StoryboardElements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StoryboardElements", typeof(StoryboardElement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StoryboardElements", typeof(StoryboardElement), index, guid));
		return new StoryboardElementSetter
		{
			Setter = Setter
		};
	}

	public void StoryboardElements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StoryboardElements", typeof(StoryboardElement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void StoryboardElements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StoryboardElements", typeof(StoryboardElement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetLoopType(StoryboardLoopType loopType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LoopType", typeof(StoryboardLoopType), -1, 0uL));
		Setter.SetFieldValue(loopType);
	}

	public void SetTimeSpeed(float timeSpeed)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TimeSpeed", typeof(float), -1, 0uL));
		Setter.SetFieldValue(timeSpeed);
	}

	public void SetPlaybackSpeed(float playbackSpeed)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PlaybackSpeed", typeof(float), -1, 0uL));
		Setter.SetFieldValue(playbackSpeed);
	}

	public void SetResetCharacterPositionWhenStoryboardEnds(bool resetCharacterPositionWhenStoryboardEnds)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ResetCharacterPositionWhenStoryboardEnds", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(resetCharacterPositionWhenStoryboardEnds);
	}

	public void SetResetCharacterPositionWhenNotExplicitelySet(bool resetCharacterPositionWhenNotExplicitelySet)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ResetCharacterPositionWhenNotExplicitelySet", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(resetCharacterPositionWhenNotExplicitelySet);
	}

	public void SetDoNotAnimateAndPositionCharactersOfOwnHousehold(bool doNotAnimateAndPositionCharactersOfOwnHousehold)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DoNotAnimateAndPositionCharactersOfOwnHousehold", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(doNotAnimateAndPositionCharactersOfOwnHousehold);
	}

	public void SetSnapToOtherElements(bool snapToOtherElements)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SnapToOtherElements", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(snapToOtherElements);
	}

	public void SetSnapToTimeInterval(bool snapToTimeInterval)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SnapToTimeInterval", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(snapToTimeInterval);
	}

	public void SetSnapTimeInterval(float snapTimeInterval)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SnapTimeInterval", typeof(float), -1, 0uL));
		Setter.SetFieldValue(snapTimeInterval);
	}

	public void SetHidesUIWhenPlaying(bool hidesUIWhenPlaying)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HidesUIWhenPlaying", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(hidesUIWhenPlaying);
	}

	public void SetBlocksPlayerActionsWhenPlaying(bool blocksPlayerActionsWhenPlaying)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BlocksPlayerActionsWhenPlaying", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(blocksPlayerActionsWhenPlaying);
	}
}
