using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public static class ObjectHierarchyService
{
	public static void NavigateToLeaf(ref object sourceObject, List<ObjectHierarchyItem> objectHierarchy, int currentHierarchyIndex)
	{
		if (currentHierarchyIndex == objectHierarchy.Count)
		{
			return;
		}
		string fieldName = objectHierarchy[currentHierarchyIndex].FieldName;
		int arrayIndex = objectHierarchy[currentHierarchyIndex].ArrayIndex;
		if (arrayIndex != -1)
		{
			Type type = sourceObject.GetType();
			bool flag = type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>);
			Array array = (flag ? null : ((Array)sourceObject));
			IList list = (flag ? ((IList)sourceObject) : null);
			sourceObject = (flag ? list[arrayIndex] : array.GetValue(arrayIndex));
			NavigateToLeaf(ref sourceObject, objectHierarchy, currentHierarchyIndex + 1);
			return;
		}
		FieldInfo[] fields = sourceObject.GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.Name == fieldName)
			{
				sourceObject = fieldInfo.GetValue(sourceObject);
				NavigateToLeaf(ref sourceObject, objectHierarchy, currentHierarchyIndex + 1);
				break;
			}
		}
	}

	public static bool NavigateOneLevel(ref object sourceObject, List<ObjectHierarchyItem> objectHierarchy, int currentHierarchyIndex)
	{
		if (currentHierarchyIndex == objectHierarchy.Count)
		{
			return false;
		}
		string fieldName = objectHierarchy[currentHierarchyIndex].FieldName;
		int arrayIndex = objectHierarchy[currentHierarchyIndex].ArrayIndex;
		if (arrayIndex != -1)
		{
			Type type = sourceObject.GetType();
			bool flag = type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>);
			Array array = (flag ? null : ((Array)sourceObject));
			IList list = (flag ? ((IList)sourceObject) : null);
			sourceObject = (flag ? list[arrayIndex] : array.GetValue(arrayIndex));
			return true;
		}
		FieldInfo[] fields = sourceObject.GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.Name == fieldName)
			{
				sourceObject = fieldInfo.GetValue(sourceObject);
				return true;
			}
		}
		return false;
	}

	public static bool AllGuidedArray(object sourceObject, List<ObjectHierarchyItem> objectHierarchy)
	{
		NavigateOneLevel(ref sourceObject, objectHierarchy, 0);
		return AllGuidedArray(ref sourceObject, objectHierarchy, 1);
	}

	private static bool AllGuidedArray(ref object sourceObject, List<ObjectHierarchyItem> objectHierarchy, int currentHierarchyIndex)
	{
		if (sourceObject == null)
		{
			Debug.LogError($"AllGuidedArray sourceObject is null at currentHierarchyIndex {currentHierarchyIndex} objectHierarchy count:{objectHierarchy.Count}");
			return false;
		}
		if (currentHierarchyIndex >= objectHierarchy.Count)
		{
			return true;
		}
		string fieldName = objectHierarchy[currentHierarchyIndex].FieldName;
		int arrayIndex = objectHierarchy[currentHierarchyIndex].ArrayIndex;
		bool num = arrayIndex != -1;
		Type type = sourceObject.GetType();
		if (num)
		{
			if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
			{
				sourceObject = ((IList)sourceObject)[arrayIndex];
			}
			else
			{
				sourceObject = ((Array)sourceObject).GetValue(arrayIndex);
			}
			return AllGuidedArray(ref sourceObject, objectHierarchy, currentHierarchyIndex + 1);
		}
		if ((ClassGUIDAttribute)Attribute.GetCustomAttribute(type, typeof(ClassGUIDAttribute)) == null)
		{
			return false;
		}
		FieldInfo[] fields = sourceObject.GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.Name == fieldName)
			{
				sourceObject = fieldInfo.GetValue(sourceObject);
				return true;
			}
		}
		return true;
	}

	public static void SetFieldValueInObjectHierarchy(ref object sourceObject, object objFieldValue, List<ObjectHierarchyItem> objectHierarchy, int currentHierarchyIndex, out ulong modifiedGUID)
	{
		bool flag = currentHierarchyIndex == objectHierarchy.Count - 1;
		string fieldName = objectHierarchy[currentHierarchyIndex].FieldName;
		modifiedGUID = 0uL;
		int arrayIndex = objectHierarchy[currentHierarchyIndex].ArrayIndex;
		bool flag2 = arrayIndex > -1;
		if (flag2)
		{
			Type type = sourceObject.GetType();
			bool flag3 = type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>);
			Array array = (flag3 ? null : ((Array)sourceObject));
			IList list = (flag3 ? ((IList)sourceObject) : null);
			if (flag)
			{
				if (flag3)
				{
					list[arrayIndex] = objFieldValue;
					modifiedGUID = GetGuidFromListElement(list, arrayIndex);
				}
				else
				{
					array.SetValue(objFieldValue, arrayIndex);
					modifiedGUID = GetGuidFromArrayElement(array, arrayIndex);
				}
				return;
			}
			object sourceObject2 = (flag3 ? list[arrayIndex] : array.GetValue(arrayIndex));
			SetFieldValueInObjectHierarchy(ref sourceObject2, objFieldValue, objectHierarchy, currentHierarchyIndex + 1, out modifiedGUID);
			if (modifiedGUID == 0L)
			{
				if (flag3)
				{
					modifiedGUID = GetGuidFromListElement(list, arrayIndex);
				}
				else
				{
					modifiedGUID = GetGuidFromArrayElement(array, arrayIndex);
				}
			}
			return;
		}
		FieldInfo[] fields = sourceObject.GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (!(fieldInfo.Name == fieldName))
			{
				continue;
			}
			if (flag)
			{
				if (flag2)
				{
					Array array2 = (Array)fieldInfo.GetValue(sourceObject);
					array2.SetValue(objFieldValue, arrayIndex);
					fieldInfo.SetValue(sourceObject, array2);
					modifiedGUID = GetGuidFromArrayElement(array2, arrayIndex);
				}
				else
				{
					fieldInfo.SetValue(sourceObject, objFieldValue);
				}
			}
			else
			{
				object sourceObject3 = fieldInfo.GetValue(sourceObject);
				if (sourceObject3 == null && !flag2)
				{
					sourceObject3 = Activator.CreateInstance(fieldInfo.FieldType);
					fieldInfo.SetValue(sourceObject, sourceObject3);
				}
				SetFieldValueInObjectHierarchy(ref sourceObject3, objFieldValue, objectHierarchy, currentHierarchyIndex + 1, out modifiedGUID);
			}
			break;
		}
	}

	public static void SetFieldArraySizeInObjectHierarchy(ref object sourceObject, int newArraySize, List<ObjectHierarchyItem> objectHierarchy, int currentHierarchyIndex, ref List<ArrayIndexAndGUID> addedElements)
	{
		bool flag = currentHierarchyIndex == objectHierarchy.Count - 1;
		string fieldName = objectHierarchy[currentHierarchyIndex].FieldName;
		int arrayIndex = objectHierarchy[currentHierarchyIndex].ArrayIndex;
		int num;
		object obj;
		if (arrayIndex != -1)
		{
			Type type = sourceObject.GetType();
			if (type.IsGenericType)
			{
				num = ((type.GetGenericTypeDefinition() == typeof(List<>)) ? 1 : 0);
				if (num != 0)
				{
					obj = null;
					goto IL_0064;
				}
			}
			else
			{
				num = 0;
			}
			obj = (Array)sourceObject;
			goto IL_0064;
		}
		FieldInfo[] fields = sourceObject.GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (!(fieldInfo.Name == fieldName))
			{
				continue;
			}
			if (flag)
			{
				Type fieldType = fieldInfo.FieldType;
				object obj2 = fieldInfo.GetValue(sourceObject);
				bool flag2 = fieldType.IsGenericType && fieldType.GetGenericTypeDefinition() == typeof(List<>);
				if (obj2 == null)
				{
					Type elementType = fieldInfo.FieldType.GetElementType();
					obj2 = (flag2 ? Activator.CreateInstance(fieldType) : Array.CreateInstance(elementType, 0));
				}
				if (flag2)
				{
					Type type2 = fieldType.GetGenericArguments()[0];
					if (flag2)
					{
						fieldType.GetProperty("Item");
					}
					object obj3 = fieldInfo.GetValue(sourceObject);
					if (obj3 == null)
					{
						obj3 = Activator.CreateInstance(fieldType);
					}
					IList list = obj3 as IList;
					while (list.Count > newArraySize)
					{
						list.RemoveAt(newArraySize);
					}
					int num2 = newArraySize - list.Count;
					for (int j = 0; j < num2; j++)
					{
						if (type2 == typeof(string))
						{
							MethodInfo method = fieldType.GetMethod("Add");
							object obj4 = obj3;
							object[] parameters = new string[1] { string.Empty };
							method.Invoke(obj4, parameters);
							continue;
						}
						object obj5 = Activator.CreateInstance(type2);
						fieldType.GetMethod("Add").Invoke(obj3, new object[1] { obj5 });
						ulong num3 = 0uL;
						ClassGUIDAttribute classGUIDAttribute = (ClassGUIDAttribute)Attribute.GetCustomAttribute(type2, typeof(ClassGUIDAttribute));
						if (classGUIDAttribute != null)
						{
							FieldInfo field = type2.GetField(classGUIDAttribute.GUIDFieldName);
							num3 = AssetManager.GetNewGUID();
							field.SetValue(obj5, num3);
						}
						addedElements.Add(new ArrayIndexAndGUID
						{
							ArrayIndex = list.Count - 1,
							GUID = num3
						});
					}
					break;
				}
				Array array = (Array)obj2;
				Type elementType2 = array.GetType().GetElementType();
				Array array2 = Array.CreateInstance(elementType2, newArraySize);
				Array.Copy(array, array2, Math.Min(array.Length, array2.Length));
				for (int k = 0; k < array2.Length; k++)
				{
					if (array2.GetValue(k) != null)
					{
						continue;
					}
					if (elementType2 == typeof(string))
					{
						array2.SetValue(string.Empty, k);
						continue;
					}
					object obj6 = Activator.CreateInstance(elementType2);
					array2.SetValue(obj6, k);
					ClassGUIDAttribute classGUIDAttribute2 = (ClassGUIDAttribute)Attribute.GetCustomAttribute(elementType2, typeof(ClassGUIDAttribute));
					ulong num4 = 0uL;
					if (classGUIDAttribute2 != null)
					{
						FieldInfo field2 = elementType2.GetField(classGUIDAttribute2.GUIDFieldName);
						num4 = AssetManager.GetNewGUID();
						field2.SetValue(obj6, num4);
					}
					addedElements.Add(new ArrayIndexAndGUID
					{
						ArrayIndex = k,
						GUID = num4
					});
				}
				fieldInfo.SetValue(sourceObject, array2);
			}
			else
			{
				object sourceObject2 = fieldInfo.GetValue(sourceObject);
				SetFieldArraySizeInObjectHierarchy(ref sourceObject2, newArraySize, objectHierarchy, currentHierarchyIndex + 1, ref addedElements);
			}
			break;
		}
		return;
		IL_0064:
		Array array3 = (Array)obj;
		IList list2 = ((num != 0) ? ((IList)sourceObject) : null);
		object sourceObject3 = ((num != 0) ? list2[arrayIndex] : array3.GetValue(arrayIndex));
		SetFieldArraySizeInObjectHierarchy(ref sourceObject3, newArraySize, objectHierarchy, currentHierarchyIndex + 1, ref addedElements);
	}

	public static void RemoveArrayElementAtIndexInObjectHierarchy(ref object sourceObject, int arrayIndex, List<ObjectHierarchyItem> objectHierarchy, int currentHierarchyIndex, out ulong removedGUID)
	{
		bool flag = currentHierarchyIndex == objectHierarchy.Count - 1;
		string fieldName = objectHierarchy[currentHierarchyIndex].FieldName;
		int arrayIndex2 = objectHierarchy[currentHierarchyIndex].ArrayIndex;
		bool num = arrayIndex2 != -1;
		removedGUID = 0uL;
		int num2;
		object obj;
		if (num)
		{
			Type type = sourceObject.GetType();
			if (type.IsGenericType)
			{
				num2 = ((type.GetGenericTypeDefinition() == typeof(List<>)) ? 1 : 0);
				if (num2 != 0)
				{
					obj = null;
					goto IL_0069;
				}
			}
			else
			{
				num2 = 0;
			}
			obj = (Array)sourceObject;
			goto IL_0069;
		}
		FieldInfo[] fields = sourceObject.GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (!(fieldInfo.Name == fieldName))
			{
				continue;
			}
			if (flag)
			{
				Type fieldType = fieldInfo.FieldType;
				object obj2 = fieldInfo.GetValue(sourceObject);
				bool flag2 = fieldType.IsGenericType && fieldType.GetGenericTypeDefinition() == typeof(List<>);
				if (obj2 == null)
				{
					Type elementType = fieldInfo.FieldType.GetElementType();
					obj2 = (flag2 ? Activator.CreateInstance(fieldType) : Array.CreateInstance(elementType, 0));
				}
				if (flag2)
				{
					((fieldInfo.GetValue(sourceObject) ?? Activator.CreateInstance(fieldType)) as IList).RemoveAt(arrayIndex);
					break;
				}
				Array array = (Array)obj2;
				Type elementType2 = array.GetType().GetElementType();
				removedGUID = GetGuidFromArrayElement(array, arrayIndex);
				Array array2 = Array.CreateInstance(elementType2, array.Length - 1);
				for (int j = 0; j < array2.Length; j++)
				{
					array2.SetValue(array.GetValue((j >= arrayIndex) ? (j + 1) : j), j);
				}
				fieldInfo.SetValue(sourceObject, array2);
			}
			else
			{
				object sourceObject2 = fieldInfo.GetValue(sourceObject);
				RemoveArrayElementAtIndexInObjectHierarchy(ref sourceObject2, arrayIndex, objectHierarchy, currentHierarchyIndex + 1, out removedGUID);
			}
			break;
		}
		return;
		IL_0069:
		Array array3 = (Array)obj;
		IList list = ((num2 != 0) ? ((IList)sourceObject) : null);
		object sourceObject3 = ((num2 != 0) ? list[arrayIndex2] : array3.GetValue(arrayIndex2));
		RemoveArrayElementAtIndexInObjectHierarchy(ref sourceObject3, arrayIndex, objectHierarchy, currentHierarchyIndex + 1, out removedGUID);
	}

	public static ulong GetGuidFromArrayElement(Array array, int arrayIndex)
	{
		Type elementType = array.GetType().GetElementType();
		ClassGUIDAttribute classGUIDAttribute = (ClassGUIDAttribute)Attribute.GetCustomAttribute(elementType, typeof(ClassGUIDAttribute));
		if (classGUIDAttribute != null)
		{
			FieldInfo field = elementType.GetField(classGUIDAttribute.GUIDFieldName);
			if (field == null)
			{
				Debug.LogError($"GetGuidFromArrayElement: Field {classGUIDAttribute.GUIDFieldName} not found in type {elementType}");
				return 0uL;
			}
			return (ulong)field.GetValue(array.GetValue(arrayIndex));
		}
		return 0uL;
	}

	public static ulong GetGuidFromListElement(IList list, int listIndex)
	{
		Type type = list.GetType().GetGenericArguments()[0];
		ClassGUIDAttribute classGUIDAttribute = (ClassGUIDAttribute)Attribute.GetCustomAttribute(type, typeof(ClassGUIDAttribute));
		if (classGUIDAttribute != null)
		{
			return (ulong)type.GetField(classGUIDAttribute.GUIDFieldName).GetValue(list[listIndex]);
		}
		return 0uL;
	}

	public static void ReorderArrayElement(ref object sourceObject, int previousArrayIndex, int newArrayIndex, List<ObjectHierarchyItem> objectHierarchy, int currentHierarchyIndex)
	{
		bool flag = currentHierarchyIndex == objectHierarchy.Count - 1;
		string fieldName = objectHierarchy[currentHierarchyIndex].FieldName;
		int arrayIndex = objectHierarchy[currentHierarchyIndex].ArrayIndex;
		int num;
		object obj;
		if (arrayIndex != -1)
		{
			Type type = sourceObject.GetType();
			if (type.IsGenericType)
			{
				num = ((type.GetGenericTypeDefinition() == typeof(List<>)) ? 1 : 0);
				if (num != 0)
				{
					obj = null;
					goto IL_0067;
				}
			}
			else
			{
				num = 0;
			}
			obj = (Array)sourceObject;
			goto IL_0067;
		}
		FieldInfo[] fields = sourceObject.GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (!(fieldInfo.Name == fieldName))
			{
				continue;
			}
			if (flag)
			{
				Type fieldType = fieldInfo.FieldType;
				object value = fieldInfo.GetValue(sourceObject);
				bool flag2 = fieldType.IsGenericType && fieldType.GetGenericTypeDefinition() == typeof(List<>);
				IList list = fieldInfo.GetValue(sourceObject) as IList;
				Array array = (Array)value;
				object value2 = (flag2 ? list[previousArrayIndex] : array.GetValue(previousArrayIndex));
				if (newArrayIndex > previousArrayIndex)
				{
					for (int j = previousArrayIndex; j < newArrayIndex; j++)
					{
						if (flag2)
						{
							list[j] = list[j + 1];
						}
						else
						{
							array.SetValue(array.GetValue(j + 1), j);
						}
					}
				}
				else if (newArrayIndex < previousArrayIndex)
				{
					for (int num2 = previousArrayIndex; num2 > newArrayIndex; num2--)
					{
						if (flag2)
						{
							list[num2] = list[num2 - 1];
						}
						else
						{
							array.SetValue(array.GetValue(num2 - 1), num2);
						}
					}
				}
				if (flag2)
				{
					list[newArrayIndex] = value2;
				}
				else
				{
					array.SetValue(value2, newArrayIndex);
				}
			}
			else
			{
				object sourceObject2 = fieldInfo.GetValue(sourceObject);
				ReorderArrayElement(ref sourceObject2, previousArrayIndex, newArrayIndex, objectHierarchy, currentHierarchyIndex + 1);
			}
			break;
		}
		return;
		IL_0067:
		Array array2 = (Array)obj;
		IList list2 = ((num != 0) ? ((IList)sourceObject) : null);
		object sourceObject3 = ((num != 0) ? list2[arrayIndex] : array2.GetValue(arrayIndex));
		ReorderArrayElement(ref sourceObject3, previousArrayIndex, newArrayIndex, objectHierarchy, currentHierarchyIndex + 1);
	}
}
