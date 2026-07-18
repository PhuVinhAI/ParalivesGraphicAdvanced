using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class CharacterNames : SettingBase
{
	public CharacterName[] AllNames;

	[Header("Import")]
	[Tooltip("Import patreon item names")]
	[IgnoreGenerateSettingAPI]
	public Action ActionImportPatreonNames;

	public override void Start()
	{
		SetImportAction();
	}

	public void SetImportAction()
	{
		ActionImportPatreonNames = delegate
		{
			List<string> stringOfNames = new List<string>();
			CharacterName[] allNames = AllNames;
			foreach (CharacterName characterName in allNames)
			{
				stringOfNames.Add(characterName.FirstName + " " + characterName.LastName);
			}
			Genders genderSettings = Settings.Get<Genders>();
			Species speciesSettings = Settings.Get<Species>();
			UI.Get<UIFileSelection>().Show(delegate(string filePath)
			{
				int num = 0;
				foreach (string item in File.ReadLines(filePath))
				{
					if (num == 0)
					{
						num++;
					}
					else
					{
						try
						{
							string[] array = item.Split('\t');
							string text = array[1].Trim();
							string text2 = array[2].Trim();
							string text3 = array[3].Trim();
							ulong num2 = 0uL;
							if (text == "Parafolks")
							{
								num2 = speciesSettings.HumanSpecies;
							}
							if (num2 == speciesSettings.HumanSpecies && !stringOfNames.Contains(text2 + " " + text3))
							{
								string text4 = array[6].Trim();
								ulong gender = 0uL;
								Gender[] allGenders = genderSettings.AllGenders;
								foreach (Gender gender2 in allGenders)
								{
									if (text4 == gender2.DisplayName)
									{
										gender = gender2.GUID;
									}
								}
								bool isCopyrighted = array[7].Trim().Length > 0;
								int index = AllNames.Length;
								ulong newGUID = AssetManager.GetNewGUID();
								Settings.CharacterNamesSetterAPI.AllNames_SetArraySize(AllNames.Length + 1);
								Settings.CharacterNamesSetterAPI.AllNames_GetArrayElement(index, newGUID).SetGUID(newGUID);
								Settings.CharacterNamesSetterAPI.AllNames_GetArrayElement(index, newGUID).SetFirstName(text2);
								Settings.CharacterNamesSetterAPI.AllNames_GetArrayElement(index, newGUID).SetLastName(text3);
								Settings.CharacterNamesSetterAPI.AllNames_GetArrayElement(index, newGUID).SetSpecies(num2);
								Settings.CharacterNamesSetterAPI.AllNames_GetArrayElement(index, newGUID).SetGender(gender);
								Settings.CharacterNamesSetterAPI.AllNames_GetArrayElement(index, newGUID).SetIsCopyrighted(isCopyrighted);
							}
						}
						catch (Exception ex)
						{
							Debug.Log("Could not import line:" + Environment.NewLine + item + Environment.NewLine + ex.Message);
						}
					}
				}
				num++;
			}, "Select the \"Valid Emails Final\" TSV");
		};
	}
}
