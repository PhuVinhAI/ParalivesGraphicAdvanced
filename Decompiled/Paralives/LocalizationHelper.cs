using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Setting;
using UnityEngine;

public sealed class LocalizationHelper
{
	private struct ConflictingItem
	{
		public int Index;

		public TranslationItem ItemRef;

		public string ExportedOriginalValue;

		public string CurrentValue;

		public string OverridingValue;
	}

	public static Translations TranslationSettings => Settings.Get<Translations>();

	private static string LocalizationFileDir => Application.dataPath + "/Editor/LocalizationTSVFiles/";

	public static void PrepareForLocalizationCycle()
	{
		UI.Get<UIPrompt>().ShowYesNo("PREP FOR LOCALIZATION", "Are you certain?", delegate
		{
			_ = Settings.Get<GeneralOptions>().Language;
			ulong mainModGUID = ModManager.MainModGUID;
			int num = 0;
			int num2 = 0;
			TranslationItem[] items = TranslationSettings.Items;
			foreach (TranslationItem translationItem in items)
			{
				if (translationItem.DoNotTranslate)
				{
					num2++;
				}
				else if (translationItem.LocalizationState.HasFlag(LocalizationState.SentToLocalization))
				{
					num++;
					num2++;
				}
				else
				{
					if (translationItem.LocalizationState.HasFlag(LocalizationState.Localized))
					{
						if (translationItem.OriginalValue != translationItem.Value)
						{
							translationItem.LocalizationState |= LocalizationState.ManuallyChanged;
							translationItem.LocalizationState |= LocalizationState.ToRetranslate;
							Settings.TranslationsSetterAPI.InMod(mainModGUID).Items_GetArrayElement(num2, translationItem.GUID).SetOriginalValue(translationItem.Value);
							Settings.TranslationsSetterAPI.InMod(mainModGUID).Items_GetArrayElement(num2, translationItem.GUID).SetLocalizationState(translationItem.LocalizationState);
						}
					}
					else if (!translationItem.LocalizationState.HasFlag(LocalizationState.New))
					{
						translationItem.LocalizationState |= LocalizationState.New;
						Settings.TranslationsSetterAPI.InMod(mainModGUID).Items_GetArrayElement(num2, translationItem.GUID).SetLocalizationState(translationItem.LocalizationState);
					}
					num2++;
				}
			}
			Debug.LogWarning(num + " items were skipped due to still having SentToLocalization flag. Please make sure CloseLocalizationCycle was called.");
		}, defaultIsYes: true, null, 0uL, 0uL);
	}

	public static void ExportForLocalization()
	{
		ulong mainModGUID = ModManager.MainModGUID;
		Language currentLanguage = TranslationManager.GetCurrentLanguage();
		if (currentLanguage != null)
		{
			mainModGUID = currentLanguage.LanguageModPackage;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("GUID\tKey\tValue\tOriginalValue\tInfo for translators");
		int num = 0;
		TranslationItem[] items = TranslationSettings.Items;
		foreach (TranslationItem translationItem in items)
		{
			if (!translationItem.DoNotTranslate && (translationItem.LocalizationState == LocalizationState.None || translationItem.LocalizationState.HasFlag(LocalizationState.New) || translationItem.LocalizationState.HasFlag(LocalizationState.ToRetranslate) || translationItem.LocalizationState.HasFlag(LocalizationState.MissingTranslation)))
			{
				string text = translationItem.Value;
				if (translationItem.OriginalValue != null)
				{
					text = translationItem.OriginalValue;
				}
				stringBuilder.AppendLine($"{translationItem.GUID}\t{translationItem.Key}\t{ReplaceLineBreaks(translationItem.Value)}\t{ReplaceLineBreaks(text)}\t{ReplaceLineBreaks(translationItem.InfoForTranslators)}");
			}
			num++;
		}
		AssetManager.WriteAllText(Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "/ExportForLocalization_" + DateTime.Now.ToString("MMM d") + ".tsv", stringBuilder.ToString());
	}

	public static void CloseLocalizationCycle()
	{
		UI.Get<UIPrompt>().ShowYesNo("CLOSE LOCALIZATION CYCLE", "This will remove SentToLocalization, ManuallyChanged, ChangedOnProofreadingImport, ToRetranslate flags.\nNon-New translation items will have their OriginalValue set to their Value.\nIt should be done when a cycle is complete.\nContinue?", delegate
		{
			_ = Settings.Get<GeneralOptions>().Language;
			ulong mainModGUID = ModManager.MainModGUID;
			int num = 0;
			TranslationItem[] items = TranslationSettings.Items;
			foreach (TranslationItem translationItem in items)
			{
				if (!translationItem.DoNotTranslate)
				{
					LocalizationState localizationState = translationItem.LocalizationState;
					translationItem.LocalizationState &= ~LocalizationState.SentToLocalization;
					translationItem.LocalizationState &= ~LocalizationState.ManuallyChanged;
					translationItem.LocalizationState &= ~LocalizationState.ChangedOnProofreadingImport;
					translationItem.LocalizationState &= ~LocalizationState.ToRetranslate;
					if (translationItem.LocalizationState != localizationState)
					{
						Settings.TranslationsSetterAPI.InMod(mainModGUID).Items_GetArrayElement(num, translationItem.GUID).SetLocalizationState(translationItem.LocalizationState);
					}
					if (translationItem.LocalizationState.HasFlag(LocalizationState.New) && translationItem.OriginalValue != translationItem.Value)
					{
						Settings.TranslationsSetterAPI.InMod(mainModGUID).Items_GetArrayElement(num, translationItem.GUID).SetOriginalValue(translationItem.Value);
					}
					num++;
				}
			}
		}, defaultIsYes: true, null, 0uL, 0uL);
	}

	public static void ForceSentToLocalization()
	{
		UI.Get<UIFileSelection>().Show(OnFileSelected, "Select a file with entries to set Localization Status to SentToLocalization.", UIFileSelection.SelectionType.File, LocalizationFileDir, new List<string> { ".tsv" });
		static void OnFileSelected(string filePath)
		{
			ulong language = Settings.Get<GeneralOptions>().Language;
			ulong modGUID = ModManager.MainModGUID;
			Language[] languages = TranslationSettings.Languages;
			foreach (Language language2 in languages)
			{
				if (language2.GUID == language && language2.LanguageModPackage != 0L)
				{
					modGUID = language2.LanguageModPackage;
					break;
				}
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			foreach (string item in File.ReadLines(filePath))
			{
				try
				{
					string[] array = item.Split('\t');
					ulong guid = ulong.Parse(array[0], CultureInfo.InvariantCulture);
					int num4 = TranslationManager.IndexOf(array[1]);
					if (num4 != -1)
					{
						Settings.TranslationsSetterAPI.InMod(modGUID).Items_GetArrayElement(num4, guid).SetLocalizationState(LocalizationState.SentToLocalization);
						num++;
						goto IL_010a;
					}
				}
				catch (Exception ex)
				{
					num2++;
					Debug.Log("Could not set localization state for line:" + Environment.NewLine + item + Environment.NewLine + ex.Message);
					goto IL_010a;
				}
				continue;
				IL_010a:
				num3++;
			}
			int num5 = 0;
			TranslationItem[] items = TranslationSettings.Items;
			foreach (TranslationItem translationItem in items)
			{
				if (!translationItem.DoNotTranslate && translationItem.LocalizationState != LocalizationState.SentToLocalization)
				{
					Settings.TranslationsSetterAPI.InMod(modGUID).Items_GetArrayElement(num5, translationItem.GUID).SetLocalizationState(LocalizationState.New);
				}
				num5++;
			}
			TranslationSettings.RebuildDictionnary();
		}
	}

	public static void ImportLocalization()
	{
		if (!ModManager.Instance.IsMainModBeingEdited)
		{
			UI.Get<UIPrompt>().ShowOk("Warning - Main Mod", "Though the function is likely to work even if Main.mod isn't being edited. It does set the Main.mod as being edited afterwards.\nTo avoid any surprises. Please make sure you are editing Maid.mod.", null, 0uL);
			return;
		}
		string currentLanguageName = TranslationManager.GetCurrentLanguageName();
		if (currentLanguageName == null)
		{
			UI.Get<UIPrompt>().ShowOk("Error", "Your option settings is set to English. Importing localization requires a language other than English to be set.", null, 0uL);
			return;
		}
		UI.Get<UIFileSelection>().Show(OnImportLocalization, "Select a TSV to import into " + currentLanguageName, UIFileSelection.SelectionType.File, LocalizationFileDir, new List<string> { ".tsv" });
	}

	private static void OnImportLocalization(string filePath)
	{
		ulong languageModPackage = TranslationManager.GetCurrentLanguage().LanguageModPackage;
		ModManager.Instance.SetEditedMod(languageModPackage);
		int num = 0;
		int num2 = 0;
		HashSet<ulong> hashSet = new HashSet<ulong>();
		string extension = Path.GetExtension(filePath);
		if (extension != ".tsv")
		{
			UI.Get<UIPrompt>().ShowOk("Invalid Format", "Expected TSV file.", null, 0uL);
		}
		if (extension == ".tsv")
		{
			int num3 = 0;
			foreach (string item in File.ReadLines(filePath))
			{
				if (num3 == 0)
				{
					num3++;
					continue;
				}
				try
				{
					string[] array = item.Split('\t');
					if (array.Length < 2)
					{
						continue;
					}
					ulong num4 = ulong.Parse(array[0], CultureInfo.InvariantCulture);
					_ = array[1];
					string text = array[2];
					int num5 = TranslationManager.IndexOf(num4);
					if (num5 == -1)
					{
						continue;
					}
					TranslationItem translationItem = TranslationSettings.Items[num5];
					if (text != null && text.Trim().Length > 0)
					{
						Settings.TranslationsSetterAPI.InMod(languageModPackage).Items_GetArrayElement(num5, num4).SetValue(text);
						if (!translationItem.DoNotTranslate && !translationItem.LocalizationState.HasFlag(LocalizationState.Localized))
						{
							translationItem.LocalizationState |= LocalizationState.Localized;
							hashSet.Add(num4);
						}
					}
					num++;
					goto IL_0178;
				}
				catch (Exception ex)
				{
					num2++;
					Debug.Log("Could not import line: " + item + Environment.NewLine + ex.Message);
					goto IL_0178;
				}
				IL_0178:
				num3++;
			}
		}
		if (!ModManager.Instance.IsMainModBeingEdited)
		{
			ModManager.Instance.SetEditedMod(ModManager.MainModGUID);
		}
		ulong languageModPackage2 = TranslationSettings.Languages[0].LanguageModPackage;
		foreach (ulong item2 in hashSet)
		{
			int num6 = TranslationManager.IndexOf(item2);
			LocalizationState localizationState = TranslationSettings.Items[num6].LocalizationState;
			Settings.TranslationsSetterAPI.InMod(languageModPackage2).Items_GetArrayElement(num6, item2).SetLocalizationState(localizationState);
		}
	}

	public static void ProofreadingCarefulReimport()
	{
		if (TranslationManager.GetCurrentLanguageName() != null)
		{
			UI.Get<UIPrompt>().ShowOk("Error", "Your option settings is NOT set to English. Importing proofreading requires to have the language set to English.", null, 0uL);
			return;
		}
		UI.Get<UIFileSelection>().Show(OnProofreadingCarefulReimport, "Proofreading Import", UIFileSelection.SelectionType.File, LocalizationFileDir, new List<string> { ".tsv" });
	}

	private static async void OnProofreadingCarefulReimport(string filePath)
	{
		_ = Settings.Get<GeneralOptions>().Language;
		ulong modGUID = ModManager.MainModGUID;
		int changes = 0;
		int error = 0;
		List<ConflictingItem> list = new List<ConflictingItem>();
		int overrides = 0;
		int overridesSkipped = 0;
		string extension = Path.GetExtension(filePath);
		if (extension != ".tsv")
		{
			UI.Get<UIPrompt>().ShowOk("Invalid Format", "Expected TSV file.", null, 0uL);
		}
		if (extension == ".tsv")
		{
			int num = 0;
			foreach (string item in File.ReadLines(filePath))
			{
				if (num == 0)
				{
					num++;
					continue;
				}
				try
				{
					string[] array = item.Split('\t');
					if (array.Length >= 4)
					{
						ulong guid = ulong.Parse(array[0], CultureInfo.InvariantCulture);
						string text = array[2];
						string text2 = array[3];
						int num2 = TranslationManager.IndexOf(guid);
						if (num2 == -1)
						{
							continue;
						}
						TranslationItem translationItem = TranslationManager.TranslationSettings.Items[num2];
						string text3 = ReplaceLineBreaks(translationItem.Value);
						if (text == null || text.Trim().Length <= 0 || text == null || text.Trim().Length <= 0 || text3 == text)
						{
							continue;
						}
						if (text3 != text2)
						{
							list.Add(new ConflictingItem
							{
								Index = num2,
								ItemRef = translationItem,
								CurrentValue = text3,
								ExportedOriginalValue = text2,
								OverridingValue = text
							});
						}
						else
						{
							translationItem.LocalizationState |= LocalizationState.ChangedOnProofreadingImport;
							Settings.TranslationsSetterAPI.InMod(modGUID).Items_GetArrayElement(num2, guid).SetValue(text);
							Settings.TranslationsSetterAPI.InMod(modGUID).Items_GetArrayElement(num2, guid).SetLocalizationState(translationItem.LocalizationState);
							changes++;
						}
					}
				}
				catch (Exception ex)
				{
					error++;
					Debug.Log("Could not import line: " + item + Environment.NewLine + ex.Message);
				}
				num++;
			}
		}
		foreach (ConflictingItem conflictingItem in list)
		{
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			string message = conflictingItem.CurrentValue + "\nFOR\n" + conflictingItem.OverridingValue + "\nExported Original Value: " + conflictingItem.ExportedOriginalValue;
			UI.Get<UIPrompt>().ShowYesNo("Override?", message, delegate
			{
				conflictingItem.ItemRef.LocalizationState |= LocalizationState.ChangedOnProofreadingImport;
				Settings.TranslationsSetterAPI.InMod(modGUID).Items_GetArrayElement(conflictingItem.Index, conflictingItem.ItemRef.GUID).SetValue(conflictingItem.OverridingValue);
				Settings.TranslationsSetterAPI.InMod(modGUID).Items_GetArrayElement(conflictingItem.Index, conflictingItem.ItemRef.GUID).SetLocalizationState(conflictingItem.ItemRef.LocalizationState);
				int num3 = overrides;
				overrides = num3 + 1;
				tcs.SetResult(result: true);
			}, defaultIsYes: false, delegate
			{
				int num3 = overridesSkipped;
				overridesSkipped = num3 + 1;
				tcs.SetResult(result: true);
			}, 0uL, 0uL);
			await tcs.Task;
		}
		string text4 = $"{changes} translation items were modified on import.";
		if (overrides > 0)
		{
			text4 += $"{Environment.NewLine}{overrides} translation items were overridden on import.";
		}
		if (overridesSkipped > 0)
		{
			text4 += $"{Environment.NewLine}{overridesSkipped} potential override(s) were skipped.";
		}
		if (error > 0)
		{
			text4 += $"{Environment.NewLine}{Environment.NewLine}{error} translation items could not be imported. See the console logs for more details.";
		}
		UI.Get<UIPrompt>().ShowOk("UIPrompt_TSVFileImportResult", text4, null, 0uL);
		TranslationSettings.RebuildDictionnary();
	}

	public static void CheckForMissingLocalizations()
	{
		UI.Get<UIPrompt>().ShowYesNo("NOTE", "This action currently only prints which tsv file in Assets/Editor/LocalizationTSVFiles/ is missing a given GUID.\nIdeally, the content of these files has already been imported but this cannot be verified.\nUnderstood?", delegate
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(LocalizationFileDir);
			Dictionary<ulong, List<string>> dictionary = new Dictionary<ulong, List<string>>();
			FileInfo[] files = directoryInfo.GetFiles("*.tsv");
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				int num = 0;
				foreach (string item in File.ReadLines(fileInfo.FullName))
				{
					if (num == 0)
					{
						num++;
					}
					else
					{
						try
						{
							string[] array2 = item.Split('\t');
							if (array2.Length != 0)
							{
								ulong key = ulong.Parse(array2[0], CultureInfo.InvariantCulture);
								if (!dictionary.ContainsKey(key))
								{
									dictionary.Add(key, new List<string>());
								}
								dictionary[key].Add(fileInfo.Name);
							}
						}
						catch (Exception ex)
						{
							Debug.Log(ex.Message);
						}
					}
				}
			}
			int num2 = files.Length;
			foreach (KeyValuePair<ulong, List<string>> item2 in dictionary)
			{
				if (item2.Value.Count < num2)
				{
					array = files;
					foreach (FileInfo fileInfo2 in array)
					{
						if (!item2.Value.Contains(fileInfo2.Name))
						{
							Debug.Log("Potential Missing Localization: " + item2.Key + " is missing in " + fileInfo2.Name);
						}
					}
				}
			}
		}, defaultIsYes: true, null, 0uL, 0uL);
	}

	public static void GenerateAggregatedTSVFileWithOnlyLocalized()
	{
		if (TranslationManager.GetCurrentLanguageName() != null)
		{
			UI.Get<UIPrompt>().ShowOk("Error", "Your option settings is NOT set to English. Generating aggregated value would have the wrong value. Please set your language to the base English option in settings.", null, 0uL);
		}
		else
		{
			OnGenerateAggregatedTSVFile();
		}
	}

	public static void GenerateAggregatedTSVFileWithEverything()
	{
		if (TranslationManager.GetCurrentLanguageName() != null)
		{
			UI.Get<UIPrompt>().ShowOk("Error", "Your option settings is NOT set to English. Generating aggregated value would have the wrong value. Please set your language to the base English option in settings.", null, 0uL);
		}
		else
		{
			OnGenerateAggregatedTSVFile(includeEverything: true);
		}
	}

	private static void OnGenerateAggregatedTSVFile(bool includeEverything = false)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(LocalizationFileDir);
		Dictionary<ulong, string> dictionary = new Dictionary<ulong, string>();
		FileInfo[] files = directoryInfo.GetFiles("*.tsv");
		string text = "\t";
		FileInfo[] array = files;
		foreach (FileInfo fileInfo in array)
		{
			int num = 0;
			text = text + fileInfo.Name + "\t";
			foreach (string item in File.ReadLines(fileInfo.FullName))
			{
				if (num == 0)
				{
					num++;
					continue;
				}
				try
				{
					string[] array2 = item.Split('\t');
					if (array2.Length != 0)
					{
						ulong num2 = ulong.Parse(array2[0], CultureInfo.InvariantCulture);
						string text2 = array2[2];
						if (!dictionary.ContainsKey(num2))
						{
							dictionary.Add(num2, "");
						}
						if (text2 == null)
						{
							text2 = "";
						}
						Dictionary<ulong, string> dictionary2 = dictionary;
						ulong key = num2;
						dictionary2[key] = dictionary2[key] + ReplaceLineBreaks(text2) + "\t";
					}
				}
				catch (Exception ex)
				{
					Debug.Log(ex.Message);
				}
			}
		}
		_ = ModManager.MainModGUID;
		_ = TranslationManager.GetCurrentLanguage()?.LanguageModPackage;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("GUID\tKey\tValue\tOriginalValue\tInfo for translators" + text);
		TranslationItem[] items = TranslationSettings.Items;
		foreach (TranslationItem translationItem in items)
		{
			if (!translationItem.DoNotTranslate)
			{
				string text3 = translationItem.Value;
				if (translationItem.OriginalValue != null)
				{
					text3 = translationItem.OriginalValue;
				}
				if (dictionary.ContainsKey(translationItem.GUID))
				{
					string text4 = dictionary[translationItem.GUID];
					stringBuilder.AppendLine($"{translationItem.GUID}\t{translationItem.Key}\t{ReplaceLineBreaks(translationItem.Value)}\t{ReplaceLineBreaks(text3)}\t{ReplaceLineBreaks(translationItem.InfoForTranslators)}\t{text4}");
				}
				else if (includeEverything)
				{
					stringBuilder.AppendLine($"{translationItem.GUID}\t{translationItem.Key}\t{ReplaceLineBreaks(translationItem.Value)}\t{ReplaceLineBreaks(text3)}\t{ReplaceLineBreaks(translationItem.InfoForTranslators)}");
				}
			}
		}
		AssetManager.WriteAllText(Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "/AggregatedLocalization_" + DateTime.Now.ToString("MMM d") + ".tsv", stringBuilder.ToString());
	}

	public static void ExportChangedOnImport()
	{
		OnFlagSpecificExport(LocalizationState.ChangedOnProofreadingImport);
	}

	public static void ExportToRework()
	{
		OnFlagSpecificExport(LocalizationState.ToRework);
	}

	public static void ExportToRetranslate()
	{
		OnFlagSpecificExport(LocalizationState.ToRetranslate);
	}

	public static void ExportDoNotTranslate()
	{
		OnFlagSpecificExport(LocalizationState.None, exportDoNotTranslate: true);
	}

	private static void OnFlagSpecificExport(LocalizationState flag, bool exportDoNotTranslate = false)
	{
		_ = ModManager.MainModGUID;
		_ = TranslationManager.GetCurrentLanguage()?.LanguageModPackage;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("GUID\tKey\tValue\tOriginalValue\tInfo for translators");
		string text = flag.ToString();
		TranslationItem[] items = TranslationSettings.Items;
		foreach (TranslationItem translationItem in items)
		{
			if (exportDoNotTranslate)
			{
				text = "DoNotTranslate";
				if (!translationItem.DoNotTranslate)
				{
					continue;
				}
			}
			else if (translationItem.DoNotTranslate || !translationItem.LocalizationState.HasFlag(flag))
			{
				continue;
			}
			string text2 = translationItem.Value;
			if (translationItem.OriginalValue != null)
			{
				text2 = translationItem.OriginalValue;
			}
			stringBuilder.AppendLine($"{translationItem.GUID}\t{translationItem.Key}\t{ReplaceLineBreaks(translationItem.Value)}\t{ReplaceLineBreaks(text2)}\t{ReplaceLineBreaks(translationItem.InfoForTranslators)}\t");
		}
		AssetManager.WriteAllText(Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "/ExportOfTranslationItemWith_" + text + "_" + DateTime.Now.ToString("MMM d") + ".tsv", stringBuilder.ToString());
	}

	private static string ReplaceLineBreaks(string text)
	{
		return FormatService.MakeStringLineBreaksFileWritingFriendly(text);
	}

	public static void ExtractUniqueChineseCharacters()
	{
		UI.Get<UIFileSelection>().Show(delegate(string filePath)
		{
			string source = File.ReadAllText(filePath);
			string contents = string.Join("", source.Distinct());
			AssetManager.WriteAllText(Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "/ChineseCharacters.txt", contents);
		}, "File with chinese characters");
	}
}
