using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class TranslationManager
{
	private static SetStringState _setStringState = new SetStringState();

	public static Translations TranslationSettings => Settings.Get<Translations>();

	public static bool Has(string key)
	{
		if (key == null || key.Length == 0)
		{
			return false;
		}
		return TranslationSettings.Dictionary.ContainsKey(key);
	}

	public static string Get(string key, params string[] parameters)
	{
		if (!Has(key))
		{
			return key;
		}
		string text = TranslationSettings.Dictionary[key].Value;
		if (text == null)
		{
			return key;
		}
		if (parameters != null)
		{
			for (int i = 0; i < parameters.Length; i++)
			{
				text = text.Replace($"{{{i}}}", parameters[i]);
			}
		}
		text = ActionInputKeyInjection(text);
		if (text.Contains("$"))
		{
			text = text.Replace("$", "<sprite name=\"Money\" tint=1>");
		}
		return text;
	}

	public static string Get(string key, float4 parameters, params string[] extraParameters)
	{
		if (!Has(key))
		{
			return key;
		}
		string text = TranslationSettings.Dictionary[key].Value;
		if (text == null)
		{
			return key;
		}
		for (int i = 0; i < 4; i++)
		{
			text = text.Replace($"{{{i}}}", parameters[i].ToString());
		}
		if (extraParameters != null)
		{
			for (int j = 0; j < extraParameters.Length; j++)
			{
				text = text.Replace($"{{{j + 4}}}", extraParameters[j]);
			}
		}
		return text;
	}

	public static string Get(string key, ulong genderGUID, params string[] parameters)
	{
		int genderVariationIndex = Settings.Get<Genders>().GetGenderVariationIndex(genderGUID);
		if (!Has(key))
		{
			return key;
		}
		string text = TranslationSettings.Dictionary[key].Value;
		if (text == null)
		{
			return key;
		}
		int num = text.IndexOf("[");
		int num2 = text.IndexOf("]");
		string text2 = "";
		if (num >= 0 && num2 >= 0)
		{
			string[] array = text.Substring(num, num2 - num).Trim('[', ']').Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
			text2 = ((array.Length == 1) ? array[0] : ((array.Length - 1 >= genderVariationIndex) ? array[genderVariationIndex] : ((array.Length - 1 >= genderVariationIndex || array.Length != 3) ? array[0] : array[2])));
			text = text.Remove(num, num2 - num + 1).Insert(num, text2);
		}
		if (parameters != null)
		{
			for (int i = 0; i < parameters.Length; i++)
			{
				text = text.Replace($"{{{i}}}", parameters[i]);
			}
		}
		return ActionInputKeyInjection(text);
	}

	public static string Get(ulong guid, params string[] parameters)
	{
		Translations translationSettings = TranslationSettings;
		for (int i = 0; i < translationSettings.Items.Length; i++)
		{
			if (translationSettings.Items[i].GUID == guid)
			{
				return Get(translationSettings.Items[i].Value, parameters);
			}
		}
		return $"[Translation not found: {guid}]";
	}

	public static string GetKeyOfTranslationItemByGUID(ulong guid)
	{
		Translations translationSettings = TranslationSettings;
		for (int i = 0; i < translationSettings.Items.Length; i++)
		{
			if (translationSettings.Items[i].GUID == guid)
			{
				return translationSettings.Items[i].Key;
			}
		}
		return null;
	}

	public static Language GetCurrentLanguage()
	{
		if (!Settings.Exists(typeof(GeneralOptions)) || !Settings.Exists(typeof(Translations)))
		{
			return null;
		}
		ulong language = Settings.Get<GeneralOptions>().Language;
		Language[] languages = TranslationSettings.Languages;
		foreach (Language language2 in languages)
		{
			if (language2.GUID == language && language2.LanguageModPackage != 0L)
			{
				return language2;
			}
		}
		return null;
	}

	public static string GetCurrentLanguageName()
	{
		return GetCurrentLanguage()?.DisplayName;
	}

	public static string GetCurrentLocale()
	{
		Language currentLanguage = GetCurrentLanguage();
		if (currentLanguage != null)
		{
			return currentLanguage.Locale;
		}
		return "en";
	}

	public static TranslationItem GetTranslationItem(string key)
	{
		if (key == null || !Has(key))
		{
			return null;
		}
		return TranslationSettings.Dictionary[key];
	}

	public static TranslationItem GetTranslationItem(ulong guid)
	{
		Translations translationSettings = TranslationSettings;
		for (int i = 0; i < translationSettings.Items.Length; i++)
		{
			if (translationSettings.Items[i].GUID == guid)
			{
				return translationSettings.Items[i];
			}
		}
		return null;
	}

	public static int IndexOf(string key)
	{
		return TranslationSettings.GetItemIndexFromKey(key);
	}

	public static int IndexOf(ulong guid)
	{
		return TranslationSettings.GetItemIndexFromGUID(guid);
	}

	public static void OpenEditTranslationPopup(int playerIndex, ulong translationItemGUID, Action callback = null, bool allowKeyEditing = false)
	{
		OpenEditTranslationPopup(playerIndex, GetTranslationItem(translationItemGUID)?.Key, callback, allowKeyEditing);
	}

	public static void OpenEditTranslationPopup(int playerIndex, string translationKey, Action callback = null, bool allowKeyEditing = false)
	{
		if (translationKey == "")
		{
			return;
		}
		Translations translationSettings = TranslationSettings;
		TranslationItem translationItem = GetTranslationItem(translationKey);
		ulong guid = translationItem?.GUID ?? AssetManager.GetNewGUID();
		ulong language = Settings.Get<GeneralOptions>().Language;
		ulong modGUID = ModManager.MainModGUID;
		string text = "English";
		bool currentlyEditingMainModOtherLanguage = false;
		if (ModManager.Instance.IsMainModBeingEdited)
		{
			Language[] languages = translationSettings.Languages;
			foreach (Language language2 in languages)
			{
				if (language2.GUID == language && language2.LanguageModPackage != 0)
				{
					modGUID = language2.LanguageModPackage;
					text = language2.DisplayName;
					break;
				}
			}
			currentlyEditingMainModOtherLanguage = modGUID != ModManager.MainModGUID;
		}
		else if (ModManager.Instance.ModBeingEdited != 0L)
		{
			modGUID = ModManager.Instance.ModBeingEdited;
		}
		else
		{
			modGUID = ModManager.Instance.LocalMod.GUID;
		}
		ModManager.Instance.IsEditingOtherLanguageTranslationInMainMod = currentlyEditingMainModOtherLanguage;
		string oldValue = "";
		bool isNewItem = false;
		if (translationItem == null)
		{
			isNewItem = true;
			int index = translationSettings.Items.Length;
			Settings.TranslationsSetterAPI.InMod(modGUID).Items_SetArraySize(translationSettings.Items.Length + 1);
			Settings.TranslationsSetterAPI.InMod(modGUID).Items_GetArrayElement(index, guid).SetGUID(guid);
			Settings.TranslationsSetterAPI.InMod(modGUID).Items_GetArrayElement(index, guid).SetKey(translationKey);
			translationSettings.RebuildDictionnary();
			translationItem = GetTranslationItem(guid);
		}
		else
		{
			oldValue = translationItem.Value;
		}
		ModManager.Instance.IsEditingOtherLanguageTranslationInMainMod = false;
		string titleKey = (ModManager.Instance.IsMainModBeingEdited ? ("EDIT TRANSLATION (" + text + ")") : ("EDIT TRANSLATION (" + ModManager.Instance.GetAssetModByGUID(modGUID).ModName + ")"));
		UI.Get<UIForm>(playerIndex).Show(titleKey, new UIFormItemData
		{
			LabelKey = "Key",
			InputFieldText = translationItem.Key,
			SetAction = OnValidate,
			ReadOnly = !allowKeyEditing
		}, new UIFormItemData
		{
			LabelKey = "Translated text",
			InputFieldText = translationItem.Value,
			SetAction = OnValidate,
			Multiline = true
		}, new UIFormItemData
		{
			LabelKey = "Additional info for translators",
			InputFieldText = translationItem.InfoForTranslators,
			SetAction = OnValidate,
			Multiline = true
		});
		void OnValidate(int fieldIndex, string newValue)
		{
			ModManager.Instance.IsEditingOtherLanguageTranslationInMainMod = currentlyEditingMainModOtherLanguage;
			int num = IndexOf(guid);
			if (num == -1)
			{
				Debug.Log($"Translation item with GUID {guid} doesn't exist.");
			}
			else
			{
				if (fieldIndex == 0 && !currentlyEditingMainModOtherLanguage)
				{
					Settings.TranslationsSetterAPI.InMod(modGUID).Items_GetArrayElement(num, guid).SetKey(newValue);
					translationSettings.RebuildDictionnary();
				}
				else
				{
					switch (fieldIndex)
					{
					case 1:
						if (!currentlyEditingMainModOtherLanguage)
						{
							Settings.TranslationsSetterAPI.InMod(modGUID).Items_GetArrayElement(num, guid).SetKey(translationKey);
							if (newValue != oldValue && !isNewItem)
							{
								Settings.TranslationsSetterAPI.InMod(modGUID).Items_GetArrayElement(num, guid).SetLocalizationState(LocalizationState.ToRetranslate);
							}
						}
						Settings.TranslationsSetterAPI.InMod(modGUID).Items_GetArrayElement(num, guid).SetValue(newValue);
						break;
					case 2:
						Settings.TranslationsSetterAPI.InMod(modGUID).Items_GetArrayElement(num, guid).SetInfoForTranslators(newValue);
						break;
					}
				}
				ModManager.Instance.IsEditingOtherLanguageTranslationInMainMod = false;
				callback?.Invoke();
			}
		}
	}

	public static void ExportAll()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("GUID\tKey\tValue\tOriginalValue\tInfo for translators\tDo Not Translate\tLocalization State");
		TranslationItem[] items = TranslationSettings.Items;
		foreach (TranslationItem translationItem in items)
		{
			string text = translationItem.Value;
			if (translationItem.OriginalValue != null)
			{
				text = translationItem.OriginalValue;
			}
			stringBuilder.AppendLine($"{translationItem.GUID}\t{translationItem.Key}\t" + ReplaceLineBreaks(translationItem.Value) + "\t" + ReplaceLineBreaks(text) + "\t" + $"{ReplaceLineBreaks(translationItem.InfoForTranslators)}\t{translationItem.DoNotTranslate}\t{translationItem.LocalizationState}");
		}
		string text2 = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "/AllParalivesTranslationItems.tsv";
		AssetManager.WriteAllText(text2, stringBuilder.ToString());
		UIPrompt uIPrompt = UI.Get<UIPrompt>();
		uIPrompt.ShowOk("UIPrompt_Success", "UIPrompt_TSVFileSavedAt", null, 0uL);
		uIPrompt.AddMessageParameters(new string[1] { text2 });
	}

	public static void ExportToTSVFile()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("GUID\tKey\tValue\tOriginalValue\tInfo for translators\tString status");
		ulong mainModGUID = ModManager.MainModGUID;
		for (int i = 0; i < TranslationSettings.Items.Length; i++)
		{
			TranslationItem translationItem = TranslationSettings.Items[i];
			if (!translationItem.DoNotTranslate)
			{
				string text = translationItem.OriginalValue;
				string text2 = "";
				bool flag = translationItem.OriginalValue == null || translationItem.OriginalValue == "";
				if (translationItem.LocalizationState.HasFlag(LocalizationState.ToRetranslate))
				{
					text2 = "Changed by the Paralives team";
					flag = true;
				}
				else if (!translationItem.LocalizationState.HasFlag(LocalizationState.ChangedOnProofreadingImport) && !translationItem.LocalizationState.HasFlag(LocalizationState.Localized) && (translationItem.LocalizationState == LocalizationState.None || translationItem.LocalizationState.HasFlag(LocalizationState.New)))
				{
					text2 = "New";
				}
				if (flag)
				{
					text = translationItem.Value;
					Settings.TranslationsSetterAPI.InMod(mainModGUID).Items_GetArrayElement(i, translationItem.GUID).SetOriginalValue(text);
				}
				stringBuilder.AppendLine($"{translationItem.GUID}\t{translationItem.Key}\t{ReplaceLineBreaks(translationItem.Value)}\t{ReplaceLineBreaks(text)}\t{ReplaceLineBreaks(translationItem.InfoForTranslators)}\t{text2}");
			}
		}
		string text3 = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "/ParalivesTranslations.tsv";
		AssetManager.WriteAllText(text3, stringBuilder.ToString());
		UIPrompt uIPrompt = UI.Get<UIPrompt>();
		uIPrompt.ShowOk("UIPrompt_Success", "UIPrompt_TSVFileSavedAt", null, 0uL);
		uIPrompt.AddMessageParameters(new string[1] { text3 });
	}

	public static void ExportCurrentLanguageToTSVFile()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("GUID\tKey\tValue\tInfo for translators");
		TranslationItem[] items = TranslationSettings.Items;
		foreach (TranslationItem translationItem in items)
		{
			TranslationItem translationItem2 = GetTranslationItem(translationItem.Key);
			if (translationItem2 != null)
			{
				stringBuilder.AppendLine($"{translationItem.GUID}\t{translationItem.Key}\t{ReplaceLineBreaks(translationItem2.Value)}\t{ReplaceLineBreaks(translationItem.InfoForTranslators)}");
			}
			else
			{
				stringBuilder.AppendLine(string.Format("{0}\t{1}\t{2}\t{3}", translationItem.GUID, translationItem.Key, ReplaceLineBreaks("!!MISSING!!"), ReplaceLineBreaks(translationItem.InfoForTranslators)));
			}
		}
		string text = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "/ParalivesTranslations-" + GetCurrentLanguageName() + ".tsv";
		AssetManager.WriteAllText(text, stringBuilder.ToString());
		UI.Get<UIPrompt>().ShowOk("Success", "TSV file saved at path: " + text, null, 0uL);
	}

	public static void PlayerImportFromTSVFile()
	{
		if (ModManager.Instance.IsMainModBeingEdited)
		{
			UI.Get<UIPrompt>().ShowOk("Dev Note", "This action was made to be used by players. It assumes the Main.mod is not being edited. To test, please stop editing the Maid.mod.", null, 0uL);
			return;
		}
		UI.Get<UIFileSelection>().Show(PlayerTSVFileSelected, "Select a TSV file.", UIFileSelection.SelectionType.File, "", new List<string> { ".tsv" });
	}

	private static void PlayerTSVFileSelected(string filePath)
	{
		ulong modBeingEdited = ModManager.Instance.ModBeingEdited;
		if (Path.GetExtension(filePath) != ".tsv")
		{
			UI.Get<UIPrompt>().ShowOk("Invalid Format", "Expected TSV file.", null, 0uL);
			return;
		}
		int num = 0;
		int num2 = 0;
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
				if (array.Length >= 2)
				{
					ulong guid = ulong.Parse(array[0], CultureInfo.InvariantCulture);
					string text = array[2];
					int index = IndexOf(guid);
					if (text != null && text.Trim().Length > 0)
					{
						Settings.TranslationsSetterAPI.InMod(modBeingEdited).Items_GetArrayElement(index, guid).SetValue(text);
					}
					num++;
				}
			}
			catch (Exception ex)
			{
				num2++;
				Debug.Log("Could not import line: " + item + Environment.NewLine + ex.Message);
			}
			num3++;
		}
	}

	public static void ImportFromTSVFile()
	{
		string currentLanguageName = GetCurrentLanguageName();
		UI.Get<UIFileSelection>().Show(OnTSVFileToImportSelected, "Select a TSV to import into " + currentLanguageName, UIFileSelection.SelectionType.File, "", new List<string> { ".tsv" });
	}

	private static void OnTSVFileToImportSelected(string filePath)
	{
		ulong language = Settings.Get<GeneralOptions>().Language;
		ulong num = ModManager.MainModGUID;
		bool flag = false;
		bool flag2 = false;
		bool isMainModBeingEdited = ModManager.Instance.IsMainModBeingEdited;
		Language[] languages = TranslationSettings.Languages;
		foreach (Language language2 in languages)
		{
			if (language2.GUID == language && language2.LanguageModPackage != 0L)
			{
				num = language2.LanguageModPackage;
				if (isMainModBeingEdited)
				{
					ModManager.Instance.SetEditedMod(num);
				}
				flag = true;
				flag2 = true;
				break;
			}
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		bool flag3 = false;
		List<string> list = new List<string>();
		if (num == ModManager.MainModGUID)
		{
			TranslationItem[] items = TranslationSettings.Items;
			foreach (TranslationItem translationItem in items)
			{
				if (translationItem.InfoForTranslators != null && translationItem.InfoForTranslators.ToLower() == "do not translate")
				{
					list.Add(translationItem.Key);
				}
			}
		}
		string extension = Path.GetExtension(filePath);
		if (extension != ".tsv")
		{
			UI.Get<UIPrompt>().ShowOk("Invalid Format", "Expected TSV file.", null, 0uL);
		}
		if (extension == ".tsv")
		{
			int num5 = 0;
			foreach (string item in File.ReadLines(filePath))
			{
				if (num5 == 0)
				{
					num5++;
					continue;
				}
				try
				{
					string[] array = item.Split('\t');
					if (array.Length >= 2)
					{
						ulong num6 = ulong.Parse(array[0], CultureInfo.InvariantCulture);
						string text = array[1];
						string text2 = array[2];
						string text3 = ((array.Length > 3) ? array[3] : "");
						string text4 = ((array.Length > 4) ? array[4] : "");
						int num7 = IndexOf(num6);
						if (num6 == 0L)
						{
							num7 = -1;
						}
						if (num != ModManager.MainModGUID)
						{
							Settings.TranslationsSetterAPI.InMod(num).Items_GetArrayElement(num7, num6).SetValue(text2);
							continue;
						}
						if (num7 == -1)
						{
							continue;
						}
						if (text != null && text.Trim().Length > 0)
						{
							Settings.TranslationsSetterAPI.InMod(num).Items_GetArrayElement(num7, num6).SetKey(text);
						}
						if (text2 != null && text2.Trim().Length > 0 && TranslationSettings.Items[num7].Value != text2)
						{
							Settings.TranslationsSetterAPI.InMod(num).Items_GetArrayElement(num7, num6).SetValue(text2);
						}
						if (!flag && flag3 && num == ModManager.MainModGUID && text3 != null && text3.Trim().Length > 0)
						{
							Settings.TranslationsSetterAPI.InMod(num).Items_GetArrayElement(num7, num6).SetOriginalValue(text3);
						}
						if (!flag2 && num == ModManager.MainModGUID && text4 != null && text4.Trim().Length > 0)
						{
							Settings.TranslationsSetterAPI.InMod(num).Items_GetArrayElement(num7, num6).SetInfoForTranslators(text4);
						}
						num2++;
					}
				}
				catch (Exception ex)
				{
					num4++;
					Debug.Log("Could not import line: " + item + Environment.NewLine + ex.Message);
				}
				num5++;
			}
			if (isMainModBeingEdited && !ModManager.Instance.IsMainModBeingEdited)
			{
				ModManager.Instance.SetEditedMod(ModManager.MainModGUID);
			}
		}
		string text5 = $"{num2} translation items were successfully imported and updated.";
		if (num3 > 0)
		{
			text5 += $"{Environment.NewLine}{num3} translation items had a key that was not registered yet but have now been added.";
		}
		if (num4 > 0)
		{
			text5 += $"{Environment.NewLine}{Environment.NewLine}{num4} translation items could not be imported. See the console logs for more details.";
		}
		UI.Get<UIPrompt>().ShowOk("UIPrompt_TSVFileImportResult", text5, null, 0uL);
		TranslationSettings.RebuildDictionnary();
	}

	public static void DeleteEntiresFromFile()
	{
		UI.Get<UIFileSelection>().Show(OnDeleteFromFileSelected, "Select a file with entries to delete.");
	}

	private static void OnDeleteFromFileSelected(string filePath)
	{
		ulong language = Settings.Get<GeneralOptions>().Language;
		_ = ModManager.MainModGUID;
		Language[] languages = TranslationSettings.Languages;
		foreach (Language language2 in languages)
		{
			if (language2.GUID == language && language2.LanguageModPackage != 0L)
			{
				_ = language2.LanguageModPackage;
				break;
			}
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		List<string> list = new List<string>();
		foreach (string item2 in File.ReadLines(filePath))
		{
			string item = item2.Split('\t')[0];
			list.Add(item);
		}
		foreach (string item3 in list.Distinct().ToList())
		{
			try
			{
				int num4 = IndexOf(item3);
				Debug.Log(item3);
				if (num4 == -1)
				{
					continue;
				}
				Debug.Log(num4);
				Settings.TranslationsSetterAPI.Items_RemoveAtIndex(num4);
				num++;
				goto IL_0140;
			}
			catch (Exception ex)
			{
				num2++;
				Debug.Log("Could not delete line:" + Environment.NewLine + item3 + Environment.NewLine + ex.Message);
				goto IL_0140;
			}
			IL_0140:
			num3++;
		}
		string text = $"{num} translation items were successfully deleted.";
		if (num2 > 0)
		{
			text += $"{Environment.NewLine}{Environment.NewLine}{num2} translation items could not be found. See the console logs for more details.";
		}
		UI.Get<UIPrompt>().ShowOk("UIPrompt_TSVFileImportResult", text, null, 0uL);
		TranslationSettings.RebuildDictionnary();
	}

	private static void ImportOutputLog(List<string> additions, List<string> changes, List<string> couldNotImport)
	{
		string persistentDataPath = Application.persistentDataPath;
		string text = "/ImportOutputLog.txt";
		additions.Sort();
		changes.Sort();
		couldNotImport.Sort();
		List<string> list = new List<string>();
		list.Add("ADDITIONS");
		list.AddRange(additions);
		list.Add("\nCHANGES");
		list.AddRange(changes);
		list.Add("\nCOULD NOT IMPORT");
		list.AddRange(couldNotImport);
		File.WriteAllLines(persistentDataPath + text, list);
	}

	private static string ActionInputKeyInjection(string translatedText)
	{
		string text = "/{";
		string text2 = "}";
		while (translatedText.Contains(text))
		{
			int num = translatedText.IndexOf(text);
			int num2 = translatedText.IndexOf(text2);
			if (num != -1 && num2 == -1)
			{
				translatedText = translatedText.Replace(text, "");
			}
			else
			{
				if (num == -1 || num2 == -1)
				{
					continue;
				}
				if (num2 - num - text.Length <= 0)
				{
					translatedText = translatedText.Replace(text, "");
					continue;
				}
				string text3 = translatedText.Substring(num + text.Length, num2 - num - text.Length);
				HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(0);
				string newValue = "*CANNOT FIND INPUT ACTION " + text3 + "*";
				foreach (InputAction action in hybridPlayer.PlayerInput.actions)
				{
					if (action.name == text3)
					{
						int bindingIndex = KeyRebindingManager.GetBindingIndex(action, hybridPlayer.IsUsingGamePad, 0);
						if (bindingIndex != -1)
						{
							newValue = action.GetBindingDisplayString(bindingIndex, out var _, out var _);
						}
					}
				}
				translatedText = translatedText.Replace(text + text3 + text2, newValue);
			}
		}
		return translatedText;
	}

	private static string ReplaceLineBreaks(string text)
	{
		return FormatService.MakeStringLineBreaksFileWritingFriendly(text);
	}

	public static void SetStringState()
	{
		_setStringState.StringGUIDs = string.Empty;
		_setStringState.LocalizationState = LocalizationState.None;
		UI.Get<UIInspectorPopup>().Show(_setStringState, "Set string state", null, null, OnSetStringState);
	}

	public static void OnSetStringState()
	{
		string[] array = _setStringState.StringGUIDs.Split('\n');
		int num = 0;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (ulong.TryParse(array2[i], out var result) && GetTranslationItem(result) != null)
			{
				Settings.TranslationsSetterAPI.Items_GetArrayElement(IndexOf(result), result).SetLocalizationState(_setStringState.LocalizationState);
				num++;
			}
		}
		UI.Get<UIPrompt>().ShowOk("Result", $"Changed {num} strings to state {_setStringState.LocalizationState}.", null, 0uL);
	}
}
