using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class Translations : SettingBase
{
	[Header("Translation Items")]
	public TranslationItem[] Items;

	[Header("Languages")]
	public Language[] Languages;

	[Header("Tab Separated Values File Import and Export")]
	public Action ActionPlayerImportTranslations;

	public Action ActionExportAll;

	[InspectorColor("#00FF00")]
	public Action ActionExportToTSVFile;

	public Action ActionImportFromTSVFile;

	public Action ActionExportCurrentLanguageToTSVFile;

	[Header("Set string states")]
	[Tooltip("Change the localization state of multiple translations at once by copying a list of GUIDs")]
	[InspectorColor("#1993E5")]
	public Action ActionSetStringState;

	[Header("Print stats")]
	public Action ActionPrintNumberOfUntranslatedWords;

	public Action ActionPrintNumberOfTranslatedWords;

	private Hashtable KeyToIndexHashtable = new Hashtable();

	private Hashtable GuidToIndexHashtable = new Hashtable();

	public Dictionary<string, TranslationItem> Dictionary { get; set; } = new Dictionary<string, TranslationItem>();

	public override void OnCompiled()
	{
		RebuildDictionnary();
	}

	public override void Start()
	{
		ActionPlayerImportTranslations = TranslationManager.PlayerImportFromTSVFile;
		ActionExportAll = TranslationManager.ExportAll;
		ActionExportToTSVFile = TranslationManager.ExportToTSVFile;
		ActionImportFromTSVFile = TranslationManager.ImportFromTSVFile;
		ActionExportCurrentLanguageToTSVFile = TranslationManager.ExportCurrentLanguageToTSVFile;
		ActionSetStringState = TranslationManager.SetStringState;
		ActionPrintNumberOfTranslatedWords = PrintTranslatedWords;
		ActionPrintNumberOfUntranslatedWords = PrintUntranslatedWords;
	}

	private void PrintTranslatedWords()
	{
		PrintWords(translated: true);
	}

	private void PrintUntranslatedWords()
	{
		PrintWords(translated: false);
	}

	private void PrintWords(bool translated)
	{
		int num = 0;
		TranslationItem[] items = Items;
		foreach (TranslationItem translationItem in items)
		{
			string key = translationItem.Key;
			if (key != null && !(key == "") && key.Length != 0 && translationItem.Value != null && !translationItem.DoNotTranslate)
			{
				if (translated && translationItem.LocalizationState != LocalizationState.None && translationItem.LocalizationState != LocalizationState.New)
				{
					num += translationItem.Value.Split(' ').Length;
				}
				if (!translated && (translationItem.LocalizationState == LocalizationState.None || translationItem.LocalizationState == LocalizationState.New))
				{
					num += translationItem.Value.Split(' ').Length;
				}
			}
		}
		Debug.Log("Total " + (translated ? "translated" : "untranslated") + " words: " + num);
	}

	public void RebuildDictionnary()
	{
		Dictionary.Clear();
		GuidToIndexHashtable.Clear();
		KeyToIndexHashtable.Clear();
		int num = 0;
		TranslationItem[] items = Items;
		foreach (TranslationItem translationItem in items)
		{
			string key = translationItem.Key;
			if (key == null || key == "" || key.Length == 0 || translationItem.GUID == 0L)
			{
				continue;
			}
			if (Dictionary.ContainsKey(key))
			{
				if (Application.isEditor)
				{
					string currentLanguageName = TranslationManager.GetCurrentLanguageName();
					Debug.LogError("There are multiple TranslationItem with the Key " + key + " for " + currentLanguageName + " so they couldn't be registered.");
				}
			}
			else
			{
				Dictionary.Add(key, translationItem);
				GuidToIndexHashtable.Add(translationItem.GUID, num);
				KeyToIndexHashtable.Add(translationItem.Key, num);
				num++;
			}
		}
	}

	public int GetItemIndexFromKey(string key)
	{
		if (KeyToIndexHashtable.ContainsKey(key))
		{
			return (int)KeyToIndexHashtable[key];
		}
		return -1;
	}

	public int GetItemIndexFromGUID(ulong guid)
	{
		if (GuidToIndexHashtable.ContainsKey(guid))
		{
			return (int)GuidToIndexHashtable[guid];
		}
		return -1;
	}
}
