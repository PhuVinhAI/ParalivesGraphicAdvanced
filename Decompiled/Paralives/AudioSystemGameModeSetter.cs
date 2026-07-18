using Setting;

public class AudioSystemGameModeSetter : SetterAdHoc
{
	public AudioSystemGameModeSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetValue(AudioSystemGameMode value)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Value", typeof(AudioSystemGameMode), -1, 0uL));
		Setter.SetFieldValue(value);
	}
}
