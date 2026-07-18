using System;

[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
public class ClassGUIDAttribute : Attribute
{
	public string GUIDFieldName;

	public string DisplayNameFieldName;

	public string CustomModGUID;

	public ClassGUIDAttribute(string guidFieldName = "GUID", string displayNameFieldName = "DisplayName", string customModGUID = "")
	{
		GUIDFieldName = guidFieldName;
		DisplayNameFieldName = displayNameFieldName;
		CustomModGUID = customModGUID;
	}
}
