using System;
using System.Collections.Generic;
using Setting;

public class TranslationsSetter : SetterBase
{
	public ActionSetter ActionPlayerImportTranslations
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("ActionPlayerImportTranslations", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = this
			};
		}
	}

	public ActionSetter ActionExportAll
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("ActionExportAll", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = this
			};
		}
	}

	public ActionSetter ActionExportToTSVFile
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("ActionExportToTSVFile", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = this
			};
		}
	}

	public ActionSetter ActionImportFromTSVFile
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("ActionImportFromTSVFile", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = this
			};
		}
	}

	public ActionSetter ActionExportCurrentLanguageToTSVFile
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("ActionExportCurrentLanguageToTSVFile", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = this
			};
		}
	}

	public ActionSetter ActionPrintNumberOfUntranslatedWords
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("ActionPrintNumberOfUntranslatedWords", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = this
			};
		}
	}

	public ActionSetter ActionPrintNumberOfTranslatedWords
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("ActionPrintNumberOfTranslatedWords", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = this
			};
		}
	}

	public TranslationsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Translations>();
		Type = typeof(Translations);
	}

	public TranslationItemSetter Items_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(TranslationItem[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(TranslationItem), index, guid));
		return new TranslationItemSetter
		{
			Setter = this
		};
	}

	public void Items_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(TranslationItem[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void Items_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Items", typeof(TranslationItem[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public LanguageSetter Languages_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Languages", typeof(Language[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("Languages", typeof(Language), index, guid));
		return new LanguageSetter
		{
			Setter = this
		};
	}

	public void Languages_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Languages", typeof(Language[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void Languages_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("Languages", typeof(Language[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public TranslationsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
