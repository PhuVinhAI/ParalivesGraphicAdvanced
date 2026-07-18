using System.Collections.Generic;
using Setting;

public class CharacterBodyLocatorsSetter : SetterBase
{
	public CharacterBodyLocatorsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<CharacterBodyLocators>();
		Type = typeof(CharacterBodyLocators);
	}

	public CharacterBodyLocatorSetter BodyLocators_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BodyLocators", typeof(CharacterBodyLocator[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("BodyLocators", typeof(CharacterBodyLocator), index, guid));
		return new CharacterBodyLocatorSetter
		{
			Setter = this
		};
	}

	public void BodyLocators_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BodyLocators", typeof(CharacterBodyLocator[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void BodyLocators_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("BodyLocators", typeof(CharacterBodyLocator[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetLocatorToHoldCharacters(ulong locatorToHoldCharacters)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LocatorToHoldCharacters", typeof(ulong), -1, 0uL));
		SetFieldValue(locatorToHoldCharacters);
	}

	public void SetLocatorToBeHeldBy(ulong locatorToBeHeldBy)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LocatorToBeHeldBy", typeof(ulong), -1, 0uL));
		SetFieldValue(locatorToBeHeldBy);
	}

	public void SetLocatorRoot(ulong locatorRoot)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LocatorRoot", typeof(ulong), -1, 0uL));
		SetFieldValue(locatorRoot);
	}

	public void SetLocatorHips(ulong locatorHips)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("LocatorHips", typeof(ulong), -1, 0uL));
		SetFieldValue(locatorHips);
	}

	public void SetViewAllLocators(bool viewAllLocators)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ViewAllLocators", typeof(bool), -1, 0uL));
		SetFieldValue(viewAllLocators);
	}

	public void SetViewAllDeformatorLocator(bool viewAllDeformatorLocator)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ViewAllDeformatorLocator", typeof(bool), -1, 0uL));
		SetFieldValue(viewAllDeformatorLocator);
	}

	public void SetCatalogueItemToTest(ulong catalogueItemToTest)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CatalogueItemToTest", typeof(ulong), -1, 0uL));
		SetFieldValue(catalogueItemToTest);
	}

	public CharacterBodyLocatorsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
