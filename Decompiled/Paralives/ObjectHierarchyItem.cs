using System;

public struct ObjectHierarchyItem
{
	public string FieldName;

	public int ArrayIndex;

	public Type FieldType;

	public ulong GUID;

	public bool IsArrayElement => ArrayIndex > -1;

	public ObjectHierarchyItem(string fieldName, Type fieldType, int arrayIndex = -1, ulong guid = 0uL)
	{
		FieldName = fieldName;
		ArrayIndex = arrayIndex;
		FieldType = fieldType;
		GUID = guid;
	}
}
