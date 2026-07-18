using Setting;

public class AutoEquipSliderLogicGroupSetter : SetterAdHoc
{
	public AutoEquipSliderLogicGroupSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public AutoEquipSliderLogicSetter AutoEquipBasedOnSlider_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipBasedOnSlider", typeof(AutoEquipSliderLogic[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipBasedOnSlider", typeof(AutoEquipSliderLogic), index, guid));
		return new AutoEquipSliderLogicSetter
		{
			Setter = Setter
		};
	}

	public void AutoEquipBasedOnSlider_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipBasedOnSlider", typeof(AutoEquipSliderLogic[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void AutoEquipBasedOnSlider_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipBasedOnSlider", typeof(AutoEquipSliderLogic[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public AutoEquipSliderDeltaLogicSetter AutoEquipBasedOnDeltaSlider_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipBasedOnDeltaSlider", typeof(AutoEquipSliderDeltaLogic[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipBasedOnDeltaSlider", typeof(AutoEquipSliderDeltaLogic), index, guid));
		return new AutoEquipSliderDeltaLogicSetter
		{
			Setter = Setter
		};
	}

	public void AutoEquipBasedOnDeltaSlider_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipBasedOnDeltaSlider", typeof(AutoEquipSliderDeltaLogic[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void AutoEquipBasedOnDeltaSlider_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutoEquipBasedOnDeltaSlider", typeof(AutoEquipSliderDeltaLogic[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}
}
