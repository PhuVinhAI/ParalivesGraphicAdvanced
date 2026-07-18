using System;

[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
public class ArrayItemNameBasedOnGUIDFieldAttribute : Attribute
{
	public string TargetFieldName;

	public string BackupFieldName;

	public ArrayItemNameBasedOnGUIDFieldAttribute(string targetFieldName, string backupFieldName = "")
	{
		TargetFieldName = targetFieldName;
		BackupFieldName = backupFieldName;
	}
}
