using System;
using System.Reflection;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class VisibilityBasedOnRootClassAttribute : VisibilityAttribute
{
	public Type[] TargetRootClasses;

	public VisibilityBasedOnRootClassAttribute(Type[] classTypes)
	{
		TargetRootClasses = classTypes;
	}

	public static void SetFieldProperties(UIField field, FieldInfo fieldInfo)
	{
		if (Attribute.IsDefined(fieldInfo, typeof(VisibilityBasedOnRootClassAttribute)))
		{
			VisibilityBasedOnRootClassAttribute visibilityBasedOnRootClassAttribute = (VisibilityBasedOnRootClassAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(VisibilityBasedOnRootClassAttribute));
			field.CanHideBasedOnRootClass = true;
			field.HideBasedOnRootClasses = visibilityBasedOnRootClassAttribute.TargetRootClasses;
		}
	}
}
