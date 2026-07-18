using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class TranslatedTextAttribute : Attribute
{
	public string Prefix;

	public string NameOfTheStringFieldToUseTheDisplayNameOfAsKey;

	public TranslatedTextAttribute(string prefix = null, string nameOfTheStringFieldToUseTheDisplayNameOfAsKey = "")
	{
		Prefix = prefix;
		NameOfTheStringFieldToUseTheDisplayNameOfAsKey = nameOfTheStringFieldToUseTheDisplayNameOfAsKey;
	}

	public static void SetFieldProperties(UIField field, FieldInfo fieldInfo, Dictionary<string, UIField> fields)
	{
		if (!Attribute.IsDefined(fieldInfo, typeof(TranslatedTextAttribute)))
		{
			return;
		}
		TranslatedTextAttribute translatedTextAttribute = (TranslatedTextAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(TranslatedTextAttribute));
		if (translatedTextAttribute.NameOfTheStringFieldToUseTheDisplayNameOfAsKey != null && translatedTextAttribute.NameOfTheStringFieldToUseTheDisplayNameOfAsKey.Length != 0)
		{
			if (fields.ContainsKey(translatedTextAttribute.NameOfTheStringFieldToUseTheDisplayNameOfAsKey))
			{
				(field as UIFieldTranslatedText).DependsOnOtherFieldForDisplayNameKey = fields[translatedTextAttribute.NameOfTheStringFieldToUseTheDisplayNameOfAsKey];
				return;
			}
			Debug.LogError("TranslatedTextAttribute cannot base its key on another field because there is no string field named " + translatedTextAttribute.NameOfTheStringFieldToUseTheDisplayNameOfAsKey + " declared in the same class before the field " + fieldInfo.Name + ".");
		}
	}
}
