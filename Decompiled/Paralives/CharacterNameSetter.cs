public class CharacterNameSetter : SetterAdHoc
{
	public CharacterNameSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetIsCopyrighted(bool isCopyrighted)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsCopyrighted", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isCopyrighted);
	}

	public void SetSpecies(ulong species)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Species", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(species);
	}

	public void SetGender(ulong gender)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Gender", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gender);
	}

	public void SetFirstName(string firstName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("FirstName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(firstName);
	}

	public void SetLastName(string lastName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("LastName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(lastName);
	}
}
