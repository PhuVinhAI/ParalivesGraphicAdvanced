using System;

[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
public class ArrayItemNameBasedOnAssetName : Attribute
{
	public string TargetFieldName;

	public ArrayItemNameBasedOnAssetName(string targetFieldName)
	{
		TargetFieldName = targetFieldName;
	}
}
