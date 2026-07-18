using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using GameSettings;
using Setting;
using Steamworks.Ugc;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ProcessCheatCommandEvent : ParaMessageSystem<MessageProcessCheatCommand>
{
	public class AssetTextureInformationForDebug
	{
		public int UsageCount;

		public string Resolution;

		public float SizeInMemory;

		public float Area;

		public float RatioSizeArea;

		public bool IsItem;

		public AssetTexture AssetTexture;
	}

	[AttributeUsage(AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
	public class CommandCategory : Attribute
	{
		public string TranslationTag;

		public CommandCategory(string tag = "Missing tag")
		{
			TranslationTag = tag;
		}
	}

	private string _debugDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "/ParalivesDebugImages/";

	private static int _currentCommandID;

	private static int _currentPlayerIndex;

	private static string _arguments;

	[CommandCategory("CommandCategory_Animation")]
	public void PLAY()
	{
		Player player = PlayerManager.Instance.Players[_currentPlayerIndex];
		CharacterAnimator characterAnimator = ((player.State == GameStates.CharacterCreator) ? CharacterManager.Instance.GetCharacterCreatorVisual(player.GetSelectedCharacterGUID()).CharacterAnimator : CharacterManager.Instance.GetLoadedCharacterVisual(player.GetSelectedCharacterGUID()).CharacterAnimator);
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetAnimation>();
		AssetData[] allAnimationAssets = assetsOfType.Item1;
		int count = assetsOfType.Item2;
		AssetAnimation animation = null;
		TryFindByName(_arguments);
		if (animation == null)
		{
			string text = _arguments;
			if (!text.CustomStartsWith("Human"))
			{
				text = "Human" + text;
			}
			if (!text.CustomEndsWith("Animation"))
			{
				text += "Animation";
			}
			TryFindByName(text);
		}
		if (animation == null)
		{
			PrintError("Couldn't find this animation :(");
		}
		else
		{
			Print("Playing " + _arguments);
			characterAnimator.IsPlayingCheatAnimation = true;
			characterAnimator.PlayAnimation(animation.GUID).Events.OnEnd = delegate
			{
				characterAnimator.IsPlayingCheatAnimation = false;
			};
		}
		UI.Get<UIDeveloperTools>(_currentPlayerIndex).Hide();
		void TryFindByName(string animationName)
		{
			for (int i = 0; i < count; i++)
			{
				AssetAnimation assetAnimation = (AssetAnimation)allAnimationAssets[i];
				UnityEngine.Debug.Log(assetAnimation.FileName + "   " + assetAnimation.FileNameNoExtension);
				if (assetAnimation.FileNameNoExtension == animationName)
				{
					animation = assetAnimation;
					break;
				}
			}
		}
	}

	[CommandCategory("CommandCategory_Animation")]
	public void SHOWANIMATIONS()
	{
		Player player = PlayerManager.Instance.Players[_currentPlayerIndex];
		CharacterAnimator characterAnimator = ((player.State == GameStates.CharacterCreator) ? CharacterManager.Instance.GetCharacterCreatorVisual(player.GetSelectedCharacterGUID()).CharacterAnimator : CharacterManager.Instance.GetLoadedCharacterVisual(player.GetSelectedCharacterGUID()).CharacterAnimator);
		List<CurrentlyPlayingAnimationContainer> list = new List<CurrentlyPlayingAnimationContainer>();
		list.AddRange(characterAnimator.CurrentlyPlayingAnimationContainers);
		list.Sort((CurrentlyPlayingAnimationContainer x, CurrentlyPlayingAnimationContainer y) => x.AnimancerLayerIndex.CompareTo(y.AnimancerLayerIndex));
		string text = "";
		foreach (CurrentlyPlayingAnimationContainer item in list)
		{
			CurrentlyPlayingAnimationContainer animation = item;
			text += string.Format("{0}{1} - {2} - {3}\n", (animation.AnimancerLayerIndex == 0) ? "BaseLayer" : "Layer", animation.AnimancerLayerIndex, AssetManager.Instance.GetAsset(animation.AnimationAssetGUID).FileNameNoExtension, (Time.time - animation.StartUpTime).ToString("0.00"));
			text = text + "    Masked parts: " + ((animation.AvatarMask == null) ? "No avatar mask" : GetMaskedParts()) + "\n";
			string GetMaskedParts()
			{
				string text2 = "";
				for (int i = 0; i < 13; i++)
				{
					AvatarMaskBodyPart index = (AvatarMaskBodyPart)i;
					if (!animation.AvatarMask.GetHumanoidBodyPartActive(index))
					{
						if (text2 != "")
						{
							text2 += ", ";
						}
						text2 = text2 + index.ToString() + " ";
					}
				}
				return text2;
			}
		}
		Print(text);
	}

	[CommandCategory("CommandCategory_Animation")]
	public void SHOWANIMATIONSCONTAINERS()
	{
		Player player = PlayerManager.Instance.Players[_currentPlayerIndex];
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(player.GetSelectedCharacterGUID());
		if (characterByGUID == null)
		{
			PrintError("Select a character.");
			return;
		}
		string text = "";
		if (characterByGUID.Data.AnimationContainerCarryingCharacter != null)
		{
			text += "Animation Container:AnimationContainerCarryingCharacter\n";
			text += GetPrintForContainer(characterByGUID.Data.AnimationContainerCarryingCharacter);
		}
		if (characterByGUID.Data.AnimationContainerNotTiedToAnAction != null)
		{
			text += "Animation Container: AnimationContainerNotTiedToAnAction\n";
			text += GetPrintForContainer(characterByGUID.Data.AnimationContainerNotTiedToAnAction);
		}
		if (characterByGUID.Data.AnimationContainerEmotion != null)
		{
			text += "Animation Container: AnimationContainerEmotion\n";
			text += GetPrintForContainer(characterByGUID.Data.AnimationContainerEmotion);
		}
		if (characterByGUID.Data.AnimationContainerCarryingItem != null)
		{
			text += "Animation Container: AnimationContainerCarryingItem\n";
			text += GetPrintForContainer(characterByGUID.Data.AnimationContainerCarryingItem);
		}
		Print(text);
	}

	private string GetPrintForContainer(AnimationContainerPlayingData animationContainerCarryingCharacter)
	{
		string text = "";
		text += $"  Currently Playing Animation Timer: {animationContainerCarryingCharacter.CurrentlyPlayingAnimationTimer}\n";
		text += "  Animations Waiting To Be Played:\n";
		foreach (AnimationUnit item in animationContainerCarryingCharacter.AnimationsWaitingToBePlayed)
		{
			text = text + "    - " + item.DisplayName + "\n";
		}
		text += "  Animations Playing:\n";
		if (animationContainerCarryingCharacter.CurrentlyPlayingAnimation != null)
		{
			text = text + "    - " + animationContainerCarryingCharacter.CurrentlyPlayingAnimation.DisplayName + "\n";
		}
		return text;
	}

	[CommandCategory("CommandCategory_Animation")]
	public void LOADALLANIMATIONS()
	{
		AnimationUnit[] animations = Settings.Get<Animations>().AllAnimations;
		if (_arguments != "")
		{
			if (ulong.TryParse(_arguments, out var result))
			{
				LoadAllAnimationsByModelGUID(result);
			}
			else if (LoadAllAnimationsByModelName(_arguments, out result))
			{
				LoadAllAnimationsByModelGUID(result);
			}
			else
			{
				PrintError("Enter a valid character model name or GUID, or no arguments at all");
			}
		}
		else
		{
			CharacterModel[] models = Settings.Get<CharacterModels>().Models;
			for (int i = 0; i < models.Length; i++)
			{
				LoadAllAnimationsByModelName(models[i].DisplayName, out var _);
			}
			Print("All animations loaded!");
		}
		void LoadAllAnimationsByModelGUID(ulong num)
		{
			CharacterModel[] models2 = Settings.Get<CharacterModels>().Models;
			for (int j = 0; j < models2.Length; j++)
			{
				if (models2[j].GUID == num)
				{
					int num2 = 0;
					AnimationUnit[] array = animations;
					foreach (AnimationUnit animationUnit in array)
					{
						if (animationUnit.CharacterModel == num)
						{
							AssetManager.Instance.GetAnimation(animationUnit.GUID);
							num2++;
						}
					}
					Print(num2 + " animations loaded for character model " + num);
				}
			}
		}
		static bool LoadAllAnimationsByModelName(string characterModelName, out ulong reference)
		{
			CharacterModel[] models2 = Settings.Get<CharacterModels>().Models;
			foreach (CharacterModel characterModel in models2)
			{
				if (characterModel.DisplayName.ToLower() == characterModelName.ToLower())
				{
					reference = characterModel.GUID;
					return true;
				}
			}
			reference = 0uL;
			return false;
		}
	}

	[CommandCategory("CommandCategory_Assets")]
	public void ASSETCOUNT()
	{
		Dictionary<Type, int> dictionary = new Dictionary<Type, int>();
		(AssetData[], int) assets = AssetManager.Instance.GetAssets();
		for (int i = 0; i < assets.Item2; i++)
		{
			Type type = assets.Item1[i].GetType();
			dictionary[type] = ((!dictionary.ContainsKey(type)) ? 1 : (dictionary[type] + 1));
		}
		List<(Type, int)> list = new List<(Type, int)>();
		foreach (KeyValuePair<Type, int> item2 in dictionary)
		{
			list.Add((item2.Key, item2.Value));
		}
		list = list.OrderByDescending<(Type, int), int>(((Type type, int count) x) => x.count).ToList();
		string newLine = Environment.NewLine;
		string text = assets.Item2 + " ASSETS" + newLine;
		foreach (var item3 in list)
		{
			string[] obj = new string[6]
			{
				text,
				"   ",
				item3.Item1.ToString(),
				": ",
				null,
				null
			};
			int item = item3.Item2;
			obj[4] = item.ToString();
			obj[5] = newLine;
			text = string.Concat(obj);
		}
		Print(text);
	}

	[CommandCategory("CommandCategory_Assets")]
	public void ASSETCOUNTBYSIZE()
	{
		Dictionary<Type, (int, float)> dictionary = new Dictionary<Type, (int, float)>();
		(AssetData[], int) assets = AssetManager.Instance.GetAssets();
		float num = 0f;
		for (int i = 0; i < assets.Item2; i++)
		{
			AssetData obj = assets.Item1[i];
			Type type = obj.GetType();
			float fileSize = obj.GetFileSize();
			num += fileSize;
			if (dictionary.ContainsKey(type))
			{
				dictionary[type] = (dictionary[type].Item1 + 1, dictionary[type].Item2 + fileSize);
			}
			else
			{
				dictionary[type] = (1, fileSize);
			}
		}
		List<(Type, int, float)> list = new List<(Type, int, float)>();
		foreach (KeyValuePair<Type, (int, float)> item2 in dictionary)
		{
			list.Add((item2.Key, item2.Value.Item1, item2.Value.Item2));
		}
		list = list.OrderByDescending<(Type, int, float), float>(((Type type, int count, float totalSizeInBytes) x) => x.totalSizeInBytes).ToList();
		string newLine = Environment.NewLine;
		string text = assets.Item2 + " ASSETS (" + FormatService.GetFileSize(num) + ")" + newLine;
		foreach (var item3 in list)
		{
			string[] obj2 = new string[9]
			{
				text,
				"   ",
				item3.Item1.ToString(),
				": ",
				FormatService.GetFileSize(item3.Item3),
				" (",
				null,
				null,
				null
			};
			int item = item3.Item2;
			obj2[6] = item.ToString();
			obj2[7] = " items)";
			obj2[8] = newLine;
			text = string.Concat(obj2);
		}
		Print(text);
	}

	[CommandCategory("CommandCategory_Assets")]
	public void ASSETSBYSIZE()
	{
		List<(string, float)> list = new List<(string, float)>();
		(AssetData[], int) assets = AssetManager.Instance.GetAssets();
		for (int i = 0; i < assets.Item2; i++)
		{
			AssetData assetData = assets.Item1[i];
			float fileSize = assetData.GetFileSize();
			list.Add((assetData.FileName, fileSize));
		}
		list = list.OrderBy<(string, float), float>(((string fileName, float size) x) => x.size).ToList();
		string newLine = Environment.NewLine;
		string text = assets.Item2 + " ASSETS" + newLine;
		foreach (var item in list)
		{
			text = text + "   " + item.Item1.ToString() + ": " + FormatService.GetFileSize(item.Item2) + newLine;
		}
		Print(text);
	}

	[CommandCategory("CommandCategory_Assets")]
	public void GENERATEASSETOPTIMIZATIONREPORTS()
	{
		Surfaces surfaces = Settings.Get<Surfaces>();
		Moldings moldings = Settings.Get<Moldings>();
		Dictionary<ulong, AssetTextureInformationForDebug> assetDict = new Dictionary<ulong, AssetTextureInformationForDebug>();
		foreach (ItemObjectRoot allItem in ItemManager.Instance.AllItems)
		{
			if (allItem.CubeTransform == null)
			{
				continue;
			}
			float area = GetArea(allItem.CubeTransform.Size);
			foreach (ItemMeshReference child in allItem.GetChildren<ItemMeshReference>())
			{
				foreach (UlongAndGuid surface3 in child.Surfaces)
				{
					Surface surfaceByGUID = surfaces.GetSurfaceByGUID(surface3.GUID);
					if (surfaceByGUID != null)
					{
						AddTextureToDictOrIncrement(surfaceByGUID.Texture, area, isItem: true);
						AddTextureToDictOrIncrement(surfaceByGUID.SmoothnessMap, area, isItem: true);
						AddTextureToDictOrIncrement(surfaceByGUID.NormalAndAmbientOcclusionMap, area, isItem: true);
					}
				}
				AddTextureToDictOrIncrement(child.ColorZoneMap, area, isItem: true);
				AddTextureToDictOrIncrement(child.DetailMap, area, isItem: true);
				AddTextureToDictOrIncrement(child.DecalMap, area, isItem: true);
				AddTextureToDictOrIncrement(child.DirtyOverlay, area, isItem: true);
			}
		}
		foreach (AssetLot lot in LotManager.Instance.Lots)
		{
			foreach (AssetLotDataWall wall in lot.Data.Walls)
			{
				foreach (AssetLotDataWallSection wallSection in wall.WallSections)
				{
					Surface surface = ((wallSection.ParaMaterialGUIDA == 0L) ? surfaces.GetSurfaceByGUID(surfaces.DefaultWallSurface) : surfaces.GetSurfaceByGUID(wallSection.ParaMaterialGUIDA));
					Surface surface2 = ((wallSection.ParaMaterialGUIDB == 0L) ? surfaces.GetSurfaceByGUID(surfaces.DefaultWallSurface) : surfaces.GetSurfaceByGUID(wallSection.ParaMaterialGUIDB));
					AddSurfaceTexturesToDictOrIncrement(surface);
					AddSurfaceTexturesToDictOrIncrement(surface2);
					foreach (AssetLotDataWallMolding molding in wallSection.Moldings)
					{
						MoldingElement moldingByGUID = moldings.GetMoldingByGUID(molding.GUID);
						if (moldingByGUID != null)
						{
							AddTextureToDictOrIncrement(moldingByGUID.ColorZoneMap, 0f, isItem: false);
						}
					}
				}
			}
			foreach (AssetLotDataZone zone in lot.Data.Zones)
			{
				foreach (AssetLotDataZonePlatform zonePlatform in zone.ZonePlatforms)
				{
					AddSurfaceTexturesToDictOrIncrement(surfaces.GetSurfaceByGUID(zonePlatform.ParaMaterialGUID));
				}
			}
		}
		List<KeyValuePair<ulong, AssetTextureInformationForDebug>> list = (from pair in assetDict
			orderby pair.Value.UsageCount, pair.Value.SizeInMemory descending, pair.Value.AssetTexture.FileName
			select pair).ToList();
		List<KeyValuePair<ulong, AssetTextureInformationForDebug>> list2 = assetDict.OrderByDescending((KeyValuePair<ulong, AssetTextureInformationForDebug> pair) => pair.Value.RatioSizeArea).ToList();
		string text = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\\AssetOptimizationReports\\";
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		string path = text + "CurrentSaveFileTextureUsageCountReport.tsv";
		string path2 = text + "CurrentSaveFileItemTextureSizePerVolumeRatioReport.tsv";
		string text2 = string.Join("\t", "NAME", "USAGE COUNT", "RESOLUTION", "SIZE IN MEMORY") + "\n";
		string text3 = string.Join("\t", "NAME", "USAGE COUNT", "RESOLUTION", "SIZE IN MEMORY", "AREA", "RATIO") + "\n";
		foreach (KeyValuePair<ulong, AssetTextureInformationForDebug> item in list)
		{
			AssetTextureInformationForDebug value = item.Value;
			float sizeInMemory = value.SizeInMemory;
			string text4 = ((sizeInMemory < 1048576f) ? ((sizeInMemory / 1024f).ToString("F2") + "KB") : ((sizeInMemory / 1048576f).ToString("F2") + "MB"));
			text2 = text2 + string.Join("\t", value.AssetTexture.FileName, value.UsageCount.ToString(), value.Resolution, text4) + "\n";
		}
		AssetManager.WriteAllText(path, text2);
		foreach (KeyValuePair<ulong, AssetTextureInformationForDebug> item2 in list2)
		{
			AssetTextureInformationForDebug value2 = item2.Value;
			if (value2.IsItem)
			{
				float sizeInMemory2 = value2.SizeInMemory;
				string text5 = ((sizeInMemory2 < 1048576f) ? ((sizeInMemory2 / 1024f).ToString("F2") + "KB") : ((sizeInMemory2 / 1048576f).ToString("F2") + "MB"));
				text3 = text3 + string.Join("\t", value2.AssetTexture.FileName, value2.UsageCount.ToString(), value2.Resolution, text5, value2.Area.ToString("F2") + "m²", value2.RatioSizeArea.ToString("F2")) + "\n";
			}
		}
		AssetManager.WriteAllText(path2, text3);
		Print("Generated files in " + text);
		void AddSurfaceTexturesToDictOrIncrement(Surface surface3)
		{
			if (surface3 != null)
			{
				AddTextureToDictOrIncrement(surface3.Texture, 0f, isItem: false);
				AddTextureToDictOrIncrement(surface3.SmoothnessMap, 0f, isItem: false);
				AddTextureToDictOrIncrement(surface3.NormalAndAmbientOcclusionMap, 0f, isItem: false);
				AddTextureToDictOrIncrement(surface3.ColorZoneMap, 0f, isItem: false);
			}
		}
		void AddTextureToDictOrIncrement(ulong textureGUID, float num, bool isItem)
		{
			if (assetDict.ContainsKey(textureGUID))
			{
				assetDict[textureGUID].UsageCount++;
			}
			else
			{
				AssetData asset = AssetManager.Instance.GetAsset(textureGUID);
				if (asset != null)
				{
					AssetTexture assetTexture = asset as AssetTexture;
					string resolution = $"{assetTexture.Texture.width} x {assetTexture.Texture.height}";
					long runtimeMemorySizeLong = Profiler.GetRuntimeMemorySizeLong(assetTexture.Texture);
					float ratioSizeArea = ((num == 0f) ? 0f : ((float)(runtimeMemorySizeLong / 1024) / num));
					AssetTextureInformationForDebug value3 = new AssetTextureInformationForDebug
					{
						UsageCount = 1,
						Resolution = resolution,
						SizeInMemory = runtimeMemorySizeLong,
						Area = num,
						RatioSizeArea = ratioSizeArea,
						IsItem = isItem,
						AssetTexture = assetTexture
					};
					assetDict.Add(textureGUID, value3);
				}
			}
		}
		static float GetArea(Vector3 size)
		{
			List<float> list3 = new List<float> { size.x, size.y, size.z };
			list3.Sort();
			return list3[1] * list3[2];
		}
	}

	[CommandCategory("CommandCategory_Assets")]
	public void SAVEDIRTYASSETS()
	{
		string newLine = Environment.NewLine;
		string text = "";
		int num = 0;
		(AssetData[], int) assets = AssetManager.Instance.GetAssets();
		for (int i = 0; i < assets.Item2; i++)
		{
			AssetData assetData = assets.Item1[i];
			if (assetData.IsSaveDirty)
			{
				text = text + "   " + assetData.FileName + newLine;
				num++;
			}
		}
		text = num + " DIRTY ASSETS" + newLine + text;
		Print(text);
	}

	[CommandCategory("CommandCategory_Assets")]
	public void UNITYOBJECTCOUNT()
	{
		string newLine = Environment.NewLine;
		string text = "OBJECT COUNT" + newLine;
		text = text + "   GameObjects: " + UnityEngine.Object.FindObjectsOfType<GameObject>().Length + newLine;
		text = text + "   Meshes: " + UnityEngine.Object.FindObjectsOfType<Mesh>().Length + newLine;
		text = text + "   Materials: " + UnityEngine.Object.FindObjectsOfType<Material>().Length + newLine;
		text = text + "   Textures: " + UnityEngine.Object.FindObjectsOfType<Texture>().Length + newLine;
		text = text + "   RenderTextures: " + UnityEngine.Object.FindObjectsOfType<RenderTexture>().Length + newLine;
		text = text + "   AnimationClips: " + UnityEngine.Object.FindObjectsOfType<AnimationClip>().Length + newLine;
		Print(text);
	}

	[CommandCategory("CommandCategory_Assets")]
	public void REIMPORTALL()
	{
		(AssetData[], int) assets = AssetManager.Instance.GetAssets();
		for (int i = 0; i < assets.Item2; i++)
		{
			AssetData assetData = assets.Item1[i];
			if (assetData.IsReimportable)
			{
				assetData.IsImportDirty = true;
			}
		}
		AssetManager.Instance.ReimportNeeded = true;
		Print("Reimport done. Finally!");
	}

	[CommandCategory("CommandCategory_Assets")]
	public void REIMPORTALLDEFORMATIONS()
	{
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetMeshDeformationTarget>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			assetsOfType.Item1[i].IsImportDirty = true;
		}
		AssetManager.Instance.ReimportNeeded = true;
		Print("Deformation reimport done. Finally!");
	}

	[CommandCategory("CommandCategory_Assets")]
	public void REIMPORTALLTEXTURES()
	{
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetTexture>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			assetsOfType.Item1[i].IsImportDirty = true;
		}
		AssetManager.Instance.ReimportNeeded = true;
		Print("Textures reimport done. Finally!");
	}

	[CommandCategory("CommandCategory_Assets")]
	public void REIMPORTCATTEXTURE()
	{
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetTexture>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			AssetData assetData = assetsOfType.Item1[i];
			if (assetData.FileNameNoExtension == "Cat")
			{
				assetData.IsImportDirty = true;
				break;
			}
		}
		AssetManager.Instance.ReimportNeeded = true;
		Print("Cat reimported.");
	}

	[CommandCategory("CommandCategory_Assets")]
	public void TESTREIMPORTALLDEFORMATIONS()
	{
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetMeshDeformationTarget>();
		List<int> list = new List<int> { 0, 0, 0, 0, 0 };
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			list[((AssetMeshDeformationTarget)assetsOfType.Item1[i]).TestReimport()]++;
		}
		Print("Deformation reimport test done.");
		if (list[0] > 0)
		{
			PrintError(list[0] + "/" + assetsOfType.Item2 + " deformations have no BaseMesh");
		}
		if (list[1] > 0)
		{
			PrintError(list[1] + "/" + assetsOfType.Item2 + " deformations have a null Mesh");
		}
		if (list[2] > 0)
		{
			PrintError(list[2] + "/" + assetsOfType.Item2 + " deformations have a different number of vertices than their BaseMesh");
		}
		if (list[3] > 0)
		{
			PrintError(list[3] + "/" + assetsOfType.Item2 + " deformations have UV mismatching");
		}
		if (list[4] > 0)
		{
			Print(list[4] + "/" + assetsOfType.Item2 + " deformations would import correctly");
		}
	}

	[CommandCategory("CommandCategory_Assets")]
	public void REIMPORTALLMESHES()
	{
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetMesh>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			assetsOfType.Item1[i].IsImportDirty = true;
		}
		AssetManager.Instance.ReimportNeeded = true;
		Print("Mesh reimport done. Finally!");
	}

	[CommandCategory("CommandCategory_Assets")]
	public void TESTALLDEFORMATIONS()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		List<string> list4 = new List<string>();
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetMeshDeformationTarget>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			AssetData assetData = assetsOfType.Item1[i];
			switch (DeformationTestManager.Instance.ValidateDeformation(assetData.GUID, automated: true))
			{
			case DeformationTestManager.ValidationResult.Valid:
				list.Add(assetData.FileNameNoExtension);
				break;
			case DeformationTestManager.ValidationResult.NoModel:
				list2.Add(assetData.FileNameNoExtension);
				break;
			case DeformationTestManager.ValidationResult.VerticesLength:
				list3.Add(assetData.FileNameNoExtension);
				break;
			default:
				list4.Add(assetData.FileNameNoExtension);
				break;
			}
		}
		if (list.Count > 0)
		{
			Print("--- Valid ---");
			foreach (string item in list)
			{
				Print(item);
			}
			Print("");
		}
		if (list2.Count > 0)
		{
			PrintError("--- Without Model ---");
			foreach (string item2 in list2)
			{
				PrintError(item2);
			}
			Print("");
		}
		if (list3.Count > 0)
		{
			PrintError("--- Vertice Mismatches ---");
			foreach (string item3 in list3)
			{
				PrintError(item3);
			}
			Print("");
		}
		if (list4.Count <= 0)
		{
			return;
		}
		PrintError("--- Invalid ---");
		foreach (string item4 in list4)
		{
			PrintError(item4);
		}
		Print("");
	}

	[CommandCategory("CommandCategory_Assets")]
	public void SHOWTHUMBNAIL()
	{
		if (ulong.TryParse(_arguments, out var result))
		{
			AssetData asset = AssetManager.Instance.GetAsset(result);
			if (asset == null)
			{
				PrintError("This asset does not exists.");
				return;
			}
			Texture2D thumbnailTexture = asset.ThumbnailTexture;
			if (thumbnailTexture == null)
			{
				PrintError("This asset has no thumbnail image.");
			}
			else
			{
				PrintImage(thumbnailTexture);
			}
			return;
		}
		(AssetData[], int) assets = AssetManager.Instance.GetAssets();
		for (int i = 0; i < assets.Item2; i++)
		{
			AssetData assetData = assets.Item1[i];
			if (assetData.FileName.ToLower() == _arguments.ToLower() || assetData.FileNameNoExtension.ToLower() == _arguments.ToLower())
			{
				Texture2D thumbnailTexture2 = assetData.ThumbnailTexture;
				if (thumbnailTexture2 == null)
				{
					PrintError("This asset has no thumbnail image.");
				}
				else
				{
					PrintImage(thumbnailTexture2);
				}
				return;
			}
		}
		PrintError("Cannot find asset " + _arguments);
	}

	[CommandCategory("CommandCategory_Assets")]
	public void SHOWTEXTURE()
	{
		if (ulong.TryParse(_arguments, out var result))
		{
			Texture2D texture = AssetManager.Instance.GetTexture(result);
			if (texture == null)
			{
				PrintError("This asset does not exists or has no texture.");
			}
			else
			{
				PrintImage(texture);
			}
			return;
		}
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetTexture>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			AssetData assetData = assetsOfType.Item1[i];
			if (assetData.FileName.ToLower() == _arguments.ToLower() || assetData.FileNameNoExtension.ToLower() == _arguments.ToLower())
			{
				Texture2D texture2 = AssetManager.Instance.GetTexture(assetData.GUID);
				if (texture2 == null)
				{
					PrintError("This asset does not exists or has no texture.");
				}
				else
				{
					PrintImage(texture2);
				}
				return;
			}
		}
		PrintError("Cannot find asset " + _arguments);
	}

	public void FINDASSET()
	{
		if (ulong.TryParse(_arguments, out var result))
		{
			AssetData asset = AssetManager.Instance.GetAsset(result);
			if (asset == null)
			{
				Print("Asset not found");
			}
			else
			{
				Print("FOUND: " + asset.FileName + " and is type " + asset.AssetType);
			}
		}
	}

	public void REFRESHLOTTHUMBNAIL()
	{
		UILotInfo orNull = UI.GetOrNull<UILotInfo>(0);
		if (orNull == null)
		{
			PrintError("UILotInfo is null");
			return;
		}
		ulong lotGUID = orNull.GetLotGUID();
		if (lotGUID == 0L)
		{
			PrintError("SELECT A LOT FIRST VIA UILOTINFO");
			return;
		}
		AssetLot lotAsset = LotManager.Instance.GetLotByGUID(lotGUID);
		PremadeLotThumbnailManager.Instance.CreateRequest(lotGUID, delegate
		{
			lotAsset.SaveThumbnailTexture(PremadeLotThumbnailManager.Instance.CurrentThumbnail);
		});
	}

	public void SETCAMERAPOSFORTHUMBNAIL()
	{
		UILotInfo orNull = UI.GetOrNull<UILotInfo>(0);
		if (orNull == null)
		{
			PrintError("UILotInfo is null");
			return;
		}
		ulong lotGUID = orNull.GetLotGUID();
		if (lotGUID == 0L)
		{
			PrintError("SELECT A LOT FIRST VIA UILOTINFO");
			return;
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(0);
		LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(lotGUID);
		lotPerimeterZoneObjectByGUID.CameraPositionForThumbnail = hybridPlayer.MainCameraTransform.position;
		lotPerimeterZoneObjectByGUID.CameraRotationForThumbnail = hybridPlayer.MainCameraTransform.rotation;
		TownManager.Instance.CurrentTown.LotPerimeters.IsSaveDirty = true;
		Print($"CAMERA SET TO POSITION {lotPerimeterZoneObjectByGUID.CameraPositionForThumbnail} AND ROTATION {lotPerimeterZoneObjectByGUID.CameraRotationForThumbnail}");
	}

	public void RESETCAMERAPOSFORTHUBMANIL()
	{
		UILotInfo orNull = UI.GetOrNull<UILotInfo>(0);
		if (orNull == null)
		{
			PrintError("UILotInfo is null");
			return;
		}
		ulong lotGUID = orNull.GetLotGUID();
		if (lotGUID == 0L)
		{
			PrintError("SELECT A LOT FIRST VIA UILOTINFO");
			return;
		}
		LotPerimeterZoneObject lotPerimeterZoneObjectByGUID = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(lotGUID);
		lotPerimeterZoneObjectByGUID.CameraPositionForThumbnail = default(Vector3);
		lotPerimeterZoneObjectByGUID.CameraRotationForThumbnail = default(Quaternion);
	}

	[CommandCategory("CommandCategory_Character")]
	public void SHOWAUDIO()
	{
		string text = "";
		text += $"{AudioManager.Instance.ActiveAudioUnits.Count} active audio units.";
		foreach (ActiveAudioUnit activeAudioUnit in AudioManager.Instance.ActiveAudioUnits)
		{
			text = text + Environment.NewLine + "   Container: " + activeAudioUnit.RootBranch.AudioUnit.DisplayName;
			foreach (AudioInstance item in AudioManager.Instance.ActiveAudioInstance)
			{
				if (item.AudioUnitInstanceID == activeAudioUnit.InstanceID)
				{
					AssetData asset = AssetManager.Instance.GetAsset(item.AssetAudioToPlay);
					text = ((asset != null) ? (text + Environment.NewLine + string.Format("      {0}  (Time: {1}  Volume: {2}  Pitch: {3})", asset.FileName, item.AudioSource.time.ToString("0.0"), Math.Round(item.AudioSource.volume, 2), Math.Round(item.AudioSource.pitch, 2))) : (text + Environment.NewLine + $"      WARNING: NO AUDIO ASSET WITH GUID {item.AssetAudioToPlay}"));
				}
			}
		}
		Print(text);
	}

	public void SHOWAUDIODETAIL()
	{
		string text = "";
		Print($"AUDIO MANAGER: ACTIVE COUNT {AudioManager.Instance.ActiveAudioInstance.Count}");
		foreach (ActiveAudioUnit activeAudioUnit in AudioManager.Instance.ActiveAudioUnits)
		{
			UnityEngine.Random.InitState(activeAudioUnit.InstanceID);
			Color color = UnityEngine.Random.ColorHSV();
			text += $"\n   Container: <color=\"yellow\">{activeAudioUnit.RootBranch.AudioUnit.DisplayName}</color> - <#{ColorUtility.ToHtmlStringRGB(color)}>{activeAudioUnit.InstanceID}</color>";
			foreach (AudioInstance item in AudioManager.Instance.ActiveAudioInstance)
			{
				if (item.AudioUnitInstanceID == activeAudioUnit.InstanceID)
				{
					AssetData asset = AssetManager.Instance.GetAsset(item.AssetAudioToPlay);
					if (asset == null)
					{
						text += $"\n\tWARNING: NO AUDIO ASSET WITH GUID {item.AssetAudioToPlay}";
						continue;
					}
					AudioLowPassFilter component = item.AudioSource.gameObject.GetComponent<AudioLowPassFilter>();
					AudioHighPassFilter component2 = item.AudioSource.gameObject.GetComponent<AudioHighPassFilter>();
					text += $"\n\t <#FFDB58>{asset.FileName}</color> - <#{ColorUtility.ToHtmlStringRGB(color)}>{item.AudioUnitInstanceID}</color> : <b>{item.name}</b>";
					text += string.Format("\n\t\t<b>Time: {0}</b>  Volume: {1}  Pitch: {2} lowpass {3} cutoff {4} highpass {5} cutoff {6})", item.AudioSource.time.ToString("0.0"), Math.Round(item.AudioSource.volume, 2), Math.Round(item.AudioSource.pitch, 2), component.isActiveAndEnabled, component.cutoffFrequency, component2.isActiveAndEnabled, component2.cutoffFrequency);
				}
			}
		}
		Print(text);
	}

	public void STOPALLAUDIOS()
	{
		AudioManager.Instance.StopAll();
		Print("ALL AUDIOS STOPPED");
	}

	public void VOCHECK()
	{
		VoiceOvers voiceOvers = Settings.Get<VoiceOvers>();
		VoiceOverManager instance = VoiceOverManager.Instance;
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetAudio>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			AssetData assetData = assetsOfType.Item1[i];
			if (!assetData.FileNameNoExtension.CustomStartsWith("VO_"))
			{
				continue;
			}
			string[] array = assetData.FileNameNoExtension.Split('_');
			if (array.Length < 3)
			{
				continue;
			}
			string empty = string.Empty;
			if (array[1].Length <= 0)
			{
				continue;
			}
			empty = array[1];
			Actor[] actors = voiceOvers.Actors;
			foreach (Actor actor in actors)
			{
				if (instance.AllVoiceOverAudioAssets.ContainsKey((empty, actor.ActorIdentifier)))
				{
					List<ulong> list = instance.AllVoiceOverAudioAssets[(empty, actor.ActorIdentifier)];
					if (list == null || list.Count == 0)
					{
						Print("VOICE ASSETS IS NULL OR EMPTY FOR (<#FFDB58>" + empty + "</color>,<color=\"yellow\">" + actor.DisplayName + "</color>)");
					}
				}
				else
				{
					Print("VOICE ASSETS DOES NOT CONTAIN (<#FFDB58>" + empty + "</color>,<color=\"yellow\">" + actor.DisplayName + "</color>)");
				}
			}
		}
		Print("CHECKED ALL VOs");
	}

	[CommandCategory("CommandCategory_BuildMode")]
	public void NODECURSOR()
	{
		NodeCursorData nodeCursor = PlayerManager.Instance.GetHybridPlayer(0).Player.NodeCursor;
		if (nodeCursor == null)
		{
			Print("Cursor Null");
			return;
		}
		Print("Stick to node: " + ((nodeCursor.StickToNode == null) ? "NULL" : nodeCursor.StickToNode.InstanceID.ToString()) + "\n");
		Print("Stick to segment: " + ((nodeCursor.StickToSegment == null) ? "NULL" : nodeCursor.StickToSegment.InstanceID.ToString()) + "\n");
		Print("Stick to cluster: " + nodeCursor.StickToCluster + "\n");
		Print("Can play snap audio: " + nodeCursor.CanPlaySnapAudio + "\n");
		Print("Position illegal: " + nodeCursor.PositionIllegal);
	}

	public void TOGGLEEDITTOWN()
	{
		if (!PlayerManager.Instance.Players[0].IsEditingTown)
		{
			AssetTown currentTown = TownManager.Instance.CurrentTown;
			if (currentTown.IsUsingProxyPremadeLot)
			{
				currentTown.IsUsingProxyPremadeLot = false;
				currentTown.TownLotGUID = LotManager.Instance.CopyProxyLot(currentTown.ProxyPremadeLotGUID, 0uL);
				AssetManager.Instance.WriteMetaFile(currentTown);
			}
			PlayerManager.Instance.Players[0].IsEditingTown = true;
			Print("Town Edit Mode Activated");
		}
		else
		{
			PlayerManager.Instance.Players[0].IsEditingTown = false;
			Print("Town Edit Mode Deactivated");
		}
		SegmentManager.Instance.ChangeLotPerimeterVisibility(PlayerManager.Instance.HybridPlayer1);
	}

	public void TOGGLEALIGNGRIDWITHWORLD()
	{
		if (!PlayerManager.Instance.Players[0].AlignGridWithWorld)
		{
			PlayerManager.Instance.Players[0].AlignGridWithWorld = true;
			Print("Align Grid with World Mode Activated");
		}
		else
		{
			PlayerManager.Instance.Players[0].AlignGridWithWorld = false;
			PlayerManager.Instance.Players[0].LotBuiltOnAnywhere = 0uL;
			Print("Align Grid with World Mode Deactivated");
		}
		SegmentManager.Instance.ChangeLotPerimeterVisibility(PlayerManager.Instance.HybridPlayer1);
	}

	public void LOADPREMADELOT()
	{
		if (ulong.TryParse(_arguments.Trim(), out var result))
		{
			AssetLot assetLot = (AssetLot)AssetManager.Instance.GetAsset(result);
			if (assetLot == null)
			{
				PrintError("THE LOT WITH THIS GUID DOES NOT EXISTS");
			}
			else
			{
				LotManager.Instance.LoadPremadeLot(assetLot, HouseholdManager.Instance.CurrentPlayerHouseholdLots[0].GUID, 0, 0);
			}
		}
		else
		{
			ErrorInvalidArgument();
		}
	}

	public void EXPORTWALLSTOMESH()
	{
		Mesh mesh = new Mesh();
		mesh.indexFormat = IndexFormat.UInt32;
		List<CombineInstance> list = new List<CombineInstance>();
		foreach (SegmentObject allSegment in SegmentManager.Instance.AllSegments)
		{
			if (allSegment.SegmentType != SegmentTypes.Wall)
			{
				continue;
			}
			foreach (SegmentWallSectionObject wallSection in (allSegment as SegmentWallObject).WallSections)
			{
				CombineMesh(list, wallSection.SideA.MeshFilter.sharedMesh, wallSection.SideA.transform);
				CombineMesh(list, wallSection.SideB.MeshFilter.sharedMesh, wallSection.SideB.transform);
				CombineMesh(list, wallSection.Top.MeshFilter.sharedMesh, wallSection.Top.transform);
			}
		}
		mesh.CombineMeshes(list.ToArray());
		string results = CustomMeshFileUtils.ExportAllWallsMeshesToOBJ(mesh);
		Print(results);
		static void CombineMesh(List<CombineInstance> meshesToCombine, Mesh mesh2, Transform transform)
		{
			meshesToCombine.Add(new CombineInstance
			{
				mesh = mesh2,
				transform = transform.localToWorldMatrix
			});
		}
	}

	public void HIDESEGMENTBYINSTANCEID()
	{
		if (int.TryParse(_arguments.Trim(), out var result))
		{
			SegmentObject segmentObject = null;
			foreach (SegmentObject allSegment in SegmentManager.Instance.AllSegments)
			{
				if (allSegment.InstanceID == result)
				{
					segmentObject = allSegment;
					break;
				}
			}
			if (segmentObject == null)
			{
				PrintError("THE SEGMENT WITH THIS INTANCEID DOES NOT EXIST");
				return;
			}
			segmentObject.InvisibleBecauseOfCamera = true;
			segmentObject.InvisibleBecauseOfLayers = true;
			segmentObject.InvisibleBecauseOfWallMode = true;
			SegmentManager.Instance.DirtyVisibilities.Add(segmentObject);
		}
		else
		{
			ErrorInvalidArgument();
		}
	}

	public void LOADSPECIALLOT()
	{
		if (ulong.TryParse(_arguments.Trim(), out var result))
		{
			SystemManager.Instance.RegisterMessage(new MessageLoadSpecialLot
			{
				LotGUID = result,
				PlayerIndex = 0
			});
		}
		else
		{
			ErrorInvalidArgument();
		}
	}

	public void UNLOADSPECIALLOT()
	{
		LotManager.Instance.UnloadSpecialLot();
	}

	public void TOGGLESHOWTRANSPARENTITEMS()
	{
		ItemTransparentVisualManager.Instance.ToggleShowTransparentItems();
		Print($"Toggle Transparent Items: {ItemTransparentVisualManager.Instance.ShowTransparentItems}");
	}

	public void TOGGLESEEFRONTDOORS()
	{
		ItemManager.Instance.SeeFrontDoors = !ItemManager.Instance.SeeFrontDoors;
		foreach (ItemObjectDoor door in ItemManager.Instance.Doors)
		{
			foreach (ItemMeshReference child in door.Item.Root.GetChildren<ItemMeshReference>())
			{
				ItemManager.Instance.DirtyMaterials.AddUnique(child);
			}
		}
		Print($"Toggle See Front Doors: {ItemManager.Instance.SeeFrontDoors}");
		if (!ItemManager.Instance.SeeFrontDoors)
		{
			return;
		}
		foreach (AssetLot lot in LotManager.Instance.Lots)
		{
			ItemObjectRoot itemObjectRoot = LotManager.Instance.FindLotFrontDoor(lot.GUID);
			if (itemObjectRoot == null)
			{
				Print("Lot " + lot.GUID + " has no front door");
			}
			else
			{
				Print("Lot " + lot.GUID + " has front door " + itemObjectRoot.InstanceID);
			}
		}
	}

	public void TOGGLESHOWCOLLECTIBLEITEMS()
	{
		DonationsManager.Instance.ToggleShowCollectibleItems();
		Print($"Toggle Collectable Items: {DonationsManager.Instance.ShowCollectibleItems}");
	}

	public void STARTINTRO()
	{
		SavedGameManager.Instance.StartIntroduction();
	}

	public void STOPINTRO()
	{
		SavedGameManager.Instance.StopIntroduction();
	}

	public void PRINTOWNLOTHEIGHTS()
	{
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		if (currentHousehold == null)
		{
			PrintError("You must have a selected household");
		}
		foreach (ulong ownedLot in currentHousehold.Data.OwnedLots)
		{
			Print("Lot: " + ownedLot + "\n");
			foreach (KeyValuePair<(ulong, int), (int, int)> placedOnHeight in WallHeightManager.Instance.PlacedOnHeights)
			{
				if (placedOnHeight.Key.Item1 != ownedLot)
				{
					continue;
				}
				Print("Cluster " + placedOnHeight.Key.Item2 + "'s lowest layer " + placedOnHeight.Value.Item1 + " at height " + placedOnHeight.Value.Item2 + "\n");
				foreach (KeyValuePair<(ulong, int), Dictionary<int, int>> wallHeight in WallHeightManager.Instance.WallHeights)
				{
					if (wallHeight.Key.Item1 != ownedLot || wallHeight.Key.Item2 != placedOnHeight.Key.Item2)
					{
						continue;
					}
					foreach (KeyValuePair<int, int> item in wallHeight.Value)
					{
						Print("Layer " + item.Key + " at height " + WallHeightManager.Instance.GetFloorHeight(ownedLot, placedOnHeight.Key.Item2, item.Key) + "\n");
					}
				}
			}
			Print("\n");
		}
	}

	public void UNVISITALLLOTS()
	{
		LotManager.Instance.ReplaceNonOwnedNonVisitedRealLotsWithImpostors(new List<ulong>());
		SavedGameManager.Instance.VisitedLots.Clear();
	}

	public void SAVEALLPREMADEIMPOSTORS()
	{
		List<AssetSegmentDataZone> zones = AssetManager.Instance.GetAssetOfTypeInPackage<AssetLotPerimeters>(TownManager.Instance.CurrentTownGUID).Data.Zones;
		for (int i = 0; i < zones.Count; i++)
		{
			AssetSegmentDataLotSegmentZone lotData = zones[i].LotData;
			if (lotData.IsUsingProxyPremadeLot && AssetManager.Instance.GetAsset(lotData.ProxyPremadeLotGUID) is AssetLot assetLot && !(assetLot.ImpostorObject != null))
			{
				LotManager.Instance.SaveImpostor(assetLot);
			}
		}
	}

	private bool GetCharacterModelGUIDByDisplayName(string displayName, out ulong characterModelGUID)
	{
		CharacterModel[] models = Settings.Get<CharacterModels>().Models;
		foreach (CharacterModel characterModel in models)
		{
			if (characterModel.DisplayName.ToLower() == displayName.ToLower())
			{
				characterModelGUID = characterModel.GUID;
				return true;
			}
		}
		characterModelGUID = 0uL;
		return false;
	}

	[CommandCategory("CommandCategory_Character")]
	public void CREATECHARACTER()
	{
		if (ulong.TryParse(_arguments, out var result))
		{
			CharacterManager.Instance.CreateCharacterByModelGUID(result);
			PrintError("Character created successfuly");
		}
		else if (GetCharacterModelGUIDByDisplayName(_arguments, out result))
		{
			CharacterManager.Instance.CreateCharacterByModelGUID(result);
			PrintError("Character created successfuly");
		}
		else
		{
			PrintError("Enter a valid character model name or GUID");
		}
	}

	[CommandCategory("CommandCategory_Character")]
	public void CREATECHARACTERS()
	{
		string[] array = _arguments.Split(' ');
		if (int.TryParse(array[0], out var result))
		{
			if (ulong.TryParse(array[1], out var result2))
			{
				for (int i = 0; i < result; i++)
				{
					CharacterManager.Instance.CreateCharacterByModelGUID(result2);
				}
				PrintError("Characters created successfuly");
			}
			else if (GetCharacterModelGUIDByDisplayName(array[1], out result2))
			{
				for (int j = 0; j < result; j++)
				{
					CharacterManager.Instance.CreateCharacterByModelGUID(result2);
				}
				PrintError("Characters created successfuly");
			}
			else
			{
				PrintError("Enter a valid character model name or GUID");
			}
		}
		else
		{
			PrintError("Enter a valid number");
		}
	}

	[CommandCategory("CommandCategory_Character")]
	public void EXPORTCHARACTERTEXTURE()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		Texture mainTexture = CharacterManager.Instance.GetLoadedCharacterVisual(selectedCharacterGUID).GetComponentInChildren<SkinnedMeshRenderer>().materials[0].mainTexture;
		Texture2D texture2D = new Texture2D(mainTexture.width, mainTexture.height, TextureFormat.RGBA32, mipChain: false);
		RenderTexture renderTexture = new RenderTexture(mainTexture.width, mainTexture.height, 32);
		Graphics.Blit(mainTexture, renderTexture);
		RenderTexture.active = renderTexture;
		texture2D.ReadPixels(new Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0);
		texture2D.Apply();
		if (!Directory.Exists(_debugDirectory))
		{
			Directory.CreateDirectory(_debugDirectory);
		}
		File.WriteAllBytes(_debugDirectory + selectedCharacterGUID + ".png", texture2D.EncodeToPNG());
		Print("Texture " + _debugDirectory + selectedCharacterGUID + ".png exported!");
	}

	[CommandCategory("CommandCategory_Character")]
	public void GETEQUIPMENT()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		Print("Equipments");
		Print("----------------------------");
		int num = 0;
		foreach (SaveDataCharacterEquipment autoEquipedEquipment in character.Visual.Data.AutoEquipedEquipments)
		{
			EquipmentItem equipmentPieceByGUID = EquipmentManager.Instance.GetEquipmentPieceByGUID(autoEquipedEquipment.EquipmentGUID);
			Print($"Auto Equipped #{++num} - {equipmentPieceByGUID.DisplayName} (Side: {autoEquipedEquipment.Side})");
		}
		num = 0;
		foreach (SaveDataCharacterEquipment item in character.GetCurrentCharacterModel().CurrentEquipment)
		{
			EquipmentItem equipmentPieceByGUID2 = EquipmentManager.Instance.GetEquipmentPieceByGUID(item.EquipmentGUID);
			if (equipmentPieceByGUID2 == null)
			{
				PrintError($"EQUIPMENT WITH GUID {item.EquipmentGUID} DOES NOT EXIST ANYMORE");
			}
			else if (item.IsEquippedAsASecondaryLayerOf != 0L)
			{
				EquipmentItem equipmentPieceByGUID3 = EquipmentManager.Instance.GetEquipmentPieceByGUID(item.IsEquippedAsASecondaryLayerOf);
				Print($"#{++num} - {equipmentPieceByGUID2.DisplayName} (Side: {item.Side}, IsASecondaryLayerOf: {equipmentPieceByGUID3.DisplayName})");
			}
			else if (item.DecalSectionGUID != 0L)
			{
				EquipmentDecalSections decalSectionByGUID = Settings.Get<Decals>().GetDecalSectionByGUID(item.DecalSectionGUID);
				Print($"#{++num} - {equipmentPieceByGUID2.DisplayName} (Decal Section: {decalSectionByGUID.DisplayName})");
			}
			else
			{
				Print($"#{++num} - {equipmentPieceByGUID2.DisplayName} (Side: {item.Side})");
			}
		}
	}

	[CommandCategory("CommandCategory_Character")]
	public void LISTAUTOEQUIP()
	{
		EquipmentItem[] equipmentItems = Settings.Get<Equipment>().EquipmentItems;
		foreach (EquipmentItem equipmentItem in equipmentItems)
		{
			string text = "";
			if (equipmentItem.AutoEquipBasedOnSliderGroups != null && equipmentItem.AutoEquipBasedOnSliderGroups.Length != 0)
			{
				text += equipmentItem.DisplayName;
				AutoEquipSliderLogicGroup[] autoEquipBasedOnSliderGroups = equipmentItem.AutoEquipBasedOnSliderGroups;
				foreach (AutoEquipSliderLogicGroup autoEquipSliderLogicGroup in autoEquipBasedOnSliderGroups)
				{
					if (autoEquipSliderLogicGroup.AutoEquipBasedOnSlider != null && autoEquipSliderLogicGroup.AutoEquipBasedOnSlider.Length != 0)
					{
						text = text + " autoequipbasedonslider: " + autoEquipSliderLogicGroup.AutoEquipBasedOnSlider.Length;
					}
					if (autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider != null && autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider.Length != 0)
					{
						text = text + " autoDelta: " + autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider.Length;
					}
					text += Environment.NewLine;
				}
			}
			if (text != "")
			{
				Print(text);
			}
		}
	}

	[CommandCategory("CommandCategory_Character")]
	public void TESTCHARACTERSKIN()
	{
		Equipment equipment = Settings.Get<Equipment>();
		List<EquipmentItem> list = new List<EquipmentItem>();
		Texture2D texture2D = new Texture2D(101, 101);
		texture2D.filterMode = FilterMode.Point;
		Color[] array = new Color[8]
		{
			Color.blue,
			Color.red,
			Color.green,
			new Color(1f, 0f, 0.56078434f),
			Color.cyan,
			Color.magenta,
			new Color(49f / 51f, 49f / 51f, 44f / 51f),
			new Color(0.972549f, 0.5137255f, 1f / 51f)
		};
		int num = 0;
		EquipmentItem[] equipmentItems = equipment.EquipmentItems;
		foreach (EquipmentItem equipmentItem in equipmentItems)
		{
			if (equipmentItem.DisplayName == "SkinSkinny" || equipmentItem.DisplayName == "SkinAverageSkinny" || equipmentItem.DisplayName == "SkinAverage" || equipmentItem.DisplayName == "SkinMuscular" || equipmentItem.DisplayName == "SkinAverageMuscular" || equipmentItem.DisplayName == "SkinFat" || equipmentItem.DisplayName == "SkinAverageFat" || equipmentItem.DisplayName == "SkinFatMuscular")
			{
				list.Add(equipmentItem);
			}
		}
		int num2 = 0;
		foreach (EquipmentItem item in list)
		{
			DebugVisualizer.DebugLogColor(item.DisplayName.Bold(), array[num2]);
			num2++;
		}
		for (int j = 0; j <= 100; j++)
		{
			for (int k = 0; k <= 100; k++)
			{
				float num3 = (float)j / 100f;
				float num4 = (float)k / 100f;
				int num5 = 0;
				Color color = new Color(0f, 0f, 0f, 0f);
				int num6 = 0;
				foreach (EquipmentItem item2 in list)
				{
					float num7 = 1f;
					bool flag = false;
					if (item2.AutoEquipBasedOnSliderGroups != null && item2.AutoEquipBasedOnSliderGroups.Length != 0)
					{
						AutoEquipSliderLogicGroup[] autoEquipBasedOnSliderGroups = item2.AutoEquipBasedOnSliderGroups;
						foreach (AutoEquipSliderLogicGroup autoEquipSliderLogicGroup in autoEquipBasedOnSliderGroups)
						{
							bool flag2 = true;
							if (autoEquipSliderLogicGroup.AutoEquipBasedOnSlider != null && autoEquipSliderLogicGroup.AutoEquipBasedOnSlider.Length != 0)
							{
								AutoEquipSliderLogic[] autoEquipBasedOnSlider = autoEquipSliderLogicGroup.AutoEquipBasedOnSlider;
								foreach (AutoEquipSliderLogic autoEquipSliderLogic in autoEquipBasedOnSlider)
								{
									float num8 = 0f;
									if (autoEquipSliderLogic.Slider == 3652957835332363277L)
									{
										num8 = num4;
									}
									else if (autoEquipSliderLogic.Slider == 4209124625896373465L)
									{
										num8 = num3;
									}
									else
									{
										flag2 = false;
									}
									switch (autoEquipSliderLogic.SliderThresholdOperation)
									{
									case ComparaisonOperator.LessThan:
										flag2 &= num8 < autoEquipSliderLogic.SliderThreshold;
										break;
									case ComparaisonOperator.LessOrEqualThan:
										flag2 &= num8 <= autoEquipSliderLogic.SliderThreshold;
										break;
									case ComparaisonOperator.GreaterThan:
										flag2 &= num8 > autoEquipSliderLogic.SliderThreshold;
										break;
									case ComparaisonOperator.GreaterOrEqualThan:
										flag2 &= num8 >= autoEquipSliderLogic.SliderThreshold;
										break;
									default:
										UnityEngine.Debug.LogWarning("Slider threshold operation not set/invalid!");
										flag2 = false;
										break;
									}
								}
							}
							if (autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider != null && autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider.Length != 0)
							{
								AutoEquipSliderDeltaLogic[] autoEquipBasedOnDeltaSlider = autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider;
								foreach (AutoEquipSliderDeltaLogic autoEquipSliderDeltaLogic in autoEquipBasedOnDeltaSlider)
								{
									float num9 = 0f;
									if (autoEquipSliderDeltaLogic.Slider1 == 3652957835332363277L)
									{
										num9 = num4;
									}
									else if (autoEquipSliderDeltaLogic.Slider1 == 4209124625896373465L)
									{
										num9 = num3;
									}
									else
									{
										flag2 = false;
									}
									float num10 = 0f;
									if (autoEquipSliderDeltaLogic.Slider2 == 3652957835332363277L)
									{
										num10 = num4;
									}
									else if (autoEquipSliderDeltaLogic.Slider2 == 4209124625896373465L)
									{
										num10 = num3;
									}
									else
									{
										flag2 = false;
									}
									float num11 = num10 - num9;
									switch (autoEquipSliderDeltaLogic.SliderThresholdOperation)
									{
									case ComparaisonOperator.LessThan:
										flag2 &= num11 < autoEquipSliderDeltaLogic.SliderDeltaThreshold;
										break;
									case ComparaisonOperator.LessOrEqualThan:
										flag2 &= num11 <= autoEquipSliderDeltaLogic.SliderDeltaThreshold;
										break;
									case ComparaisonOperator.GreaterThan:
										flag2 &= num11 > autoEquipSliderDeltaLogic.SliderDeltaThreshold;
										break;
									case ComparaisonOperator.GreaterOrEqualThan:
										flag2 &= num11 >= autoEquipSliderDeltaLogic.SliderDeltaThreshold;
										break;
									case ComparaisonOperator.InAbsoluteRange:
										flag2 &= num11 < autoEquipSliderDeltaLogic.SliderDeltaThreshold && num11 > autoEquipSliderDeltaLogic.SliderDeltaThreshold * -1f;
										break;
									default:
										UnityEngine.Debug.LogWarning("Slider threshold operation not set/invalid!");
										flag2 = false;
										break;
									}
								}
							}
							if (!flag2)
							{
								continue;
							}
							flag = true;
							float num12 = 1f;
							if (autoEquipSliderLogicGroup.AutoEquipBasedOnSlider != null && autoEquipSliderLogicGroup.AutoEquipBasedOnSlider.Length != 0)
							{
								AutoEquipSliderLogic[] autoEquipBasedOnSlider = autoEquipSliderLogicGroup.AutoEquipBasedOnSlider;
								foreach (AutoEquipSliderLogic autoEquipSliderLogic2 in autoEquipBasedOnSlider)
								{
									if (autoEquipSliderLogic2.FadeRange != 0f)
									{
										float num13 = 0f;
										float sliderThreshold = autoEquipSliderLogic2.SliderThreshold;
										num13 = ((autoEquipSliderLogic2.SliderThresholdOperation != ComparaisonOperator.LessOrEqualThan && autoEquipSliderLogic2.SliderThresholdOperation != ComparaisonOperator.LessThan) ? (sliderThreshold + autoEquipSliderLogic2.FadeRange) : (sliderThreshold - autoEquipSliderLogic2.FadeRange));
										float value = 1f;
										if (autoEquipSliderLogic2.Slider == 3652957835332363277L)
										{
											value = num4;
										}
										else if (autoEquipSliderLogic2.Slider == 4209124625896373465L)
										{
											value = num3;
										}
										float num14 = Mathf.Clamp(Mathf.Abs(value.GetRatio(sliderThreshold, num13)), 0f, 1f);
										if (num14 < num12)
										{
											num12 = num14;
										}
									}
								}
							}
							if (autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider != null && autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider.Length != 0)
							{
								AutoEquipSliderDeltaLogic[] autoEquipBasedOnDeltaSlider = autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider;
								foreach (AutoEquipSliderDeltaLogic autoEquipSliderDeltaLogic2 in autoEquipBasedOnDeltaSlider)
								{
									if (autoEquipSliderDeltaLogic2.FadeRange != 0f)
									{
										float num15 = 0f;
										float sliderDeltaThreshold = autoEquipSliderDeltaLogic2.SliderDeltaThreshold;
										num15 = ((autoEquipSliderDeltaLogic2.SliderThresholdOperation != ComparaisonOperator.LessOrEqualThan && autoEquipSliderDeltaLogic2.SliderThresholdOperation != ComparaisonOperator.LessThan) ? (sliderDeltaThreshold + autoEquipSliderDeltaLogic2.FadeRange) : (sliderDeltaThreshold - autoEquipSliderDeltaLogic2.FadeRange));
										float num16 = 0f;
										if (autoEquipSliderDeltaLogic2.Slider1 == 3652957835332363277L)
										{
											num16 = num4;
										}
										else if (autoEquipSliderDeltaLogic2.Slider1 == 4209124625896373465L)
										{
											num16 = num3;
										}
										float num17 = 0f;
										if (autoEquipSliderDeltaLogic2.Slider2 == 3652957835332363277L)
										{
											num17 = num4;
										}
										else if (autoEquipSliderDeltaLogic2.Slider2 == 4209124625896373465L)
										{
											num17 = num3;
										}
										float num18 = num17 - num16;
										if (autoEquipSliderDeltaLogic2.SliderThresholdOperation == ComparaisonOperator.InAbsoluteRange)
										{
											num18 = Mathf.Abs(num18);
										}
										float num19 = Mathf.Clamp(Mathf.Abs(num18.GetRatio(sliderDeltaThreshold, num15)), 0f, 1f);
										if (num19 < num12)
										{
											num12 = num19;
										}
									}
								}
							}
							if (num12 < num7)
							{
								num7 = num12;
							}
						}
					}
					if (flag)
					{
						color += array[num5];
						num6++;
					}
					num5++;
				}
				if (num6 > 0)
				{
					color /= (float)num6;
					texture2D.SetPixel(k, j, color);
				}
				else
				{
					texture2D.SetPixel(k, j, Color.black);
				}
				num++;
			}
		}
		texture2D.Apply();
		texture2D.filterMode = FilterMode.Point;
		texture2D.mipMapBias = 0f;
		if (!Directory.Exists(_debugDirectory))
		{
			Directory.CreateDirectory(_debugDirectory);
		}
		byte[] bytes = texture2D.EncodeToPNG();
		File.WriteAllBytes(_debugDirectory + "SkinTest.png", bytes);
		PrintImage(texture2D);
	}

	[CommandCategory("CommandCategory_Character")]
	public void GETCHARACTERDEFORMATIONS()
	{
		DeformationSliders deformationSliders = Settings.Get<DeformationSliders>();
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		Print("Deformations");
		Print("----------------------------");
		DeformationSlider[] sliders = deformationSliders.Sliders;
		foreach (DeformationSlider deformationSlider in sliders)
		{
			if (deformationSlider.CharacterModelGUID != character.Data.CurrentCharacterModelGUID)
			{
				continue;
			}
			float characterSliderValue = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(character, deformationSlider.GUID);
			if (characterSliderValue == -1f || (deformationSlider.OnlyApplyIfDeformationIsActive != 0L && CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(character, deformationSlider.OnlyApplyIfDeformationIsActive) != 1f))
			{
				continue;
			}
			characterSliderValue = CharacterDeformationSliderManager.Instance.RemapDeformationSliderValuesWithRangeLimiting(deformationSlider, characterSliderValue, character);
			if (characterSliderValue != deformationSlider.DefaultValue)
			{
				MeshDeformationSliderItem item = CharacterDeformationSliderManager.Instance.GetMeshDeformationSliderItemAndValue(deformationSlider, characterSliderValue).Item1;
				if (item != null)
				{
					Print(deformationSlider.DisplayName + ": " + characterSliderValue + " (" + AssetManager.Instance.GetAsset(item.DeformationTargetGUID).FileNameNoExtension.Replace("Human", "").Replace("Deformation", "") + ((item.Multiplier != 1f) ? (" x" + item.Multiplier) : "") + ")");
				}
			}
		}
	}

	[CommandCategory("CommandCategory_Character")]
	public void SETAGE()
	{
		if (int.TryParse(_arguments.Trim(), out var result))
		{
			ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
			AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
			character.Data.Age = result;
			character.IsSaveDirty = true;
			CharacterManager.Instance.RefreshCharacterLifestage(character, doRefreshVisual: true);
			PersonalityManager.Instance.RefreshLifestagePersonality(character);
			RelationshipManager.Instance.CleanRelationshipLabelsForLifestage(character);
			Print($"The selected character is now {result} years old.");
		}
		else
		{
			ErrorInvalidArgument();
		}
	}

	[CommandCategory("CommandCategory_Character")]
	public void PRINTAGE()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		Print(character.Data.FullName + " is " + character.Data.Age);
	}

	[CommandCategory("CommandCategory_Character")]
	public void CLEARALLONSELECTEDCHARACTERS()
	{
		RELIEFALLNEEDS();
		RELIEFALLWANTS();
		DELETESELECTEDCHARACTERSINTERACTIONS();
		CLEARSELECTEDCHARACTERSBILLS();
		CLEARMEMORIES();
		CLEARWANTCOOLDOWNS();
		CLEARSTATUSEFFECTS();
	}

	[CommandCategory("CommandCategory_Character")]
	public void SHOWCURRENTTOGETHERHAND()
	{
		if (PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID() == 0L)
		{
			Print("Select a character to see their current hand");
		}
		else
		{
			Print("Selected character is not in a group");
		}
	}

	[CommandCategory("CommandCategory_Character")]
	public void SHOWCHARACTERPOSITION()
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		if (selectedCharactersGUID.Count == 0)
		{
			Print("Select a character to see their current position");
			return;
		}
		if (selectedCharactersGUID.Count > 1)
		{
			Print("Select only one character to see their current position");
			return;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharactersGUID[0]);
		AssetCharacterData data = character.Data;
		Print("Character " + character.Data.FullName);
		Print($"\n- Position: {data.Position}");
		Print($"\n- Rotation: {data.Rotation.eulerAngles}");
		Posture postureByGUID = Settings.Get<Actions>().GetPostureByGUID(data.CurrentPosture);
		Print("\n- Posture: " + ((postureByGUID != null) ? postureByGUID.DisplayName : "None"));
		PrettyPrint("\n- Is On Terrain", data.IsOnTerrain.ToString(), data.IsOnTerrain);
		if (data.OnLotPerimeterZone != null)
		{
			if (data.OnLotPerimeterZone.IsGlobal)
			{
				PrettyPrint("\n- On Lot: ", $"{data.OnLotPerimeterZone.RealLotGUID}(Global)", data.OnLotPerimeterZone.IsGlobal);
			}
			else
			{
				PrettyPrint("\n- On Lot: ", $"{data.OnLotPerimeterZone.RealLotGUID}(Local)", valueIsHighlight: false);
			}
		}
		else
		{
			PrettyPrint("\n- On Lot: ", "None", valueIsHighlight: false);
		}
		if (data.OnZoneWallObject != null)
		{
			PrettyPrint("\n- On Zone: ", data.OnZoneWallObject.name, valueIsHighlight: true);
			PrettyPrint("\n- Zone Type: ", data.OnZoneWallObject.SegmentType.ToString(), valueIsHighlight: true);
			PrettyPrint("\n- Layer: ", data.OnZoneWallObject.Layer.ToString(), valueIsHighlight: true);
		}
		else
		{
			PrettyPrint("\n- On Zone: ", "None", valueIsHighlight: false);
		}
		if (data.OnZoneWallPlatformObject != null)
		{
			PrettyPrint("\n- On Zone Wall Platform: ", data.OnZoneWallPlatformObject.name, valueIsHighlight: true);
		}
		else
		{
			PrettyPrint("\n- On Zone Wall Platform: ", "None", valueIsHighlight: false);
		}
		if (data.OnTerrain3DMesh != null)
		{
			PrettyPrint("\n- On Terrain 3D Mesh: ", data.OnTerrain3DMesh.DisplayName, valueIsHighlight: true);
		}
		else
		{
			PrettyPrint("\n- On Terrain 3D Mesh: ", "None", valueIsHighlight: false);
		}
		if (data.OnItemRoot != null)
		{
			PrettyPrint("\n- On Item Root: ", data.OnItemRoot.name, valueIsHighlight: true);
		}
		else
		{
			PrettyPrint("\n- On Item Root: ", "None", valueIsHighlight: false);
		}
		if (data.CarriedByCharacterGUID != 0)
		{
			AssetCharacter character2 = AssetManager.Instance.GetCharacter(data.CarriedByCharacterGUID);
			if (character2 == null)
			{
				PrettyPrint($"\n- Carried By: Character {data.CarriedByCharacterGUID} not found", "", valueIsHighlight: false);
			}
			else
			{
				PrettyPrint("\n- Carried By: " + character2.Data.FullName, "", valueIsHighlight: true);
			}
			PrettyPrint(string.Format("\n    - {0}: {1}, {2} : {3}", "CharacterCarriedStates", data.CarriedState, "CarriedLocatorStateStartTime", data.CarriedLocatorStateStartTime), "", valueIsHighlight: true);
		}
		else
		{
			PrettyPrint("\n- Carried By: None", "", valueIsHighlight: false);
			if (data.CarriedState != CharacterCarriedStates.None)
			{
				PrettyPrint(string.Format("\n    - {0}: {1}, {2} : {3}", "CharacterCarriedStates", data.CarriedState, "CarriedLocatorStateStartTime", data.CarriedLocatorStateStartTime), "", valueIsHighlight: true);
			}
		}
		if (data.CarryingCharacterGUID != 0)
		{
			AssetCharacter character3 = AssetManager.Instance.GetCharacter(data.CarryingCharacterGUID);
			if (character3 == null)
			{
				PrettyPrint($"\n- Carrying: Character {data.CarryingCharacterGUID} not found", "", valueIsHighlight: false);
			}
			else
			{
				PrettyPrint("\n- Carrying: " + character3.Data.FullName, "", valueIsHighlight: true);
				PrettyPrint(string.Format("\n    - {0}: {1}, {2} : {3}", "CharacterCarriedStates", character3.Data.CarriedState, "CarriedLocatorStateStartTime", character3.Data.CarriedLocatorStateStartTime), "", valueIsHighlight: true);
			}
		}
		else
		{
			PrettyPrint("\n- Carrying: None", "", valueIsHighlight: false);
		}
		if (data.RestrictedOnItem.IsSome(out var value))
		{
			ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(value.ItemInstanceID);
			if (itemByInstanceID == null)
			{
				PrettyPrint($"\n- Restricted On: Item {data.RestrictedOnItem} not found", "", valueIsHighlight: false);
			}
			else
			{
				PrettyPrint($"\n- Restricted On: {itemByInstanceID.name} ({data.RestrictedOnItem})", "", valueIsHighlight: true);
			}
		}
		else
		{
			PrettyPrint("\n- Restricted On: None", "", valueIsHighlight: false);
		}
	}

	public void PrettyPrint(string label, string value, bool valueIsHighlight)
	{
		if (valueIsHighlight)
		{
			Print(label + ": " + value.Color("#eeeeee"));
		}
		else
		{
			Print(label + ": " + value);
		}
	}

	[CommandCategory("CommandCategory_Character")]
	public void SHOWCHARACTERCURRENTITEMSLOT()
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		if (selectedCharactersGUID.Count == 0)
		{
			Print("Select a character to see their current item slot");
			return;
		}
		if (selectedCharactersGUID.Count > 1)
		{
			Print("Select only one character to see their current item slot");
			return;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharactersGUID[0]);
		Print("Character " + character.Data.FullName);
		ItemSlots itemSlots = Settings.Get<ItemSlots>();
		foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
		{
			if (item.State != AssetCharacterDataInteractionState.Running)
			{
				continue;
			}
			InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(item.InteractionSettingGUID);
			if (interactionByGUID == null)
			{
				continue;
			}
			Print("\nCurrent Interaction: " + interactionByGUID.DisplayName);
			if (item.TargetItem.IsSome(out var value))
			{
				ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(value.ItemInstanceID);
				Print("\n-TargetItem: " + itemByInstanceID.name);
				Print($"\n\tPosition: {value.LocatorPosition}");
				Print($"\n\tRotation: {value.LocatorRotation}");
				if (value.ItemSlotGUID == null || value.ItemSlotGUID.Count == 0)
				{
					Print("\n\tSlots: None");
				}
				else
				{
					List<string> list = new List<string>();
					foreach (ulong item2 in value.ItemSlotGUID)
					{
						if (item2 != 0L)
						{
							ItemObjectSlot itemObjectSlotByGUID = ItemSlotManager.Instance.GetItemObjectSlotByGUID(value.ItemInstanceID, item2);
							if (itemObjectSlotByGUID == null)
							{
								string slotDisplayName = itemSlots.GetSlotDisplayName(itemObjectSlotByGUID.SlotType);
								list.Add($"{slotDisplayName}(SlotType:{itemObjectSlotByGUID.SlotType},slotGuid:{item2})");
							}
						}
					}
					Print("\n\tSlots: " + string.Join(", ", list));
				}
			}
			else
			{
				Print("\n-TargetItem: Null");
			}
			if (item.UsedItem.IsSome(out var value2))
			{
				ItemObjectRoot itemByInstanceID2 = ItemManager.Instance.GetItemByInstanceID(value2.ItemInstanceID);
				Print("\n-UsedItem: " + itemByInstanceID2.name);
				Print($"\n\tPosition: {value2.LocatorPosition}");
				Print($"\n\tRotation: {value2.LocatorRotation}");
				if (value2.ItemSlotGUID == null || value2.ItemSlotGUID.Count == 0)
				{
					Print("\n\tSlots: None");
					continue;
				}
				List<string> list2 = new List<string>();
				foreach (ulong item3 in value2.ItemSlotGUID)
				{
					if (item3 != 0L)
					{
						ItemObjectSlot itemObjectSlotByGUID2 = ItemSlotManager.Instance.GetItemObjectSlotByGUID(value2.ItemInstanceID, item3);
						if (itemObjectSlotByGUID2 == null)
						{
							string slotDisplayName2 = itemSlots.GetSlotDisplayName(itemObjectSlotByGUID2.SlotType);
							list2.Add($"{slotDisplayName2}(SlotType:{itemObjectSlotByGUID2.SlotType},slotGuid:{item3})");
						}
					}
				}
				Print("\n\tSlots: " + string.Join(", ", list2));
			}
			else
			{
				Print("\n-UsedItem: Null");
			}
		}
	}

	[CommandCategory("CommandCategory_Character")]
	public void KICKCURRENTHOUSEHOLDINTONEWHOUSEHOLD()
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			PrintError("You do not currently have an household");
			return;
		}
		List<ulong> characters = HouseholdManager.Instance.CurrentHousehold.Data.Characters;
		if (characters == null || characters.Count == 0)
		{
			PrintError("No characters in current household");
			return;
		}
		List<ulong> list = new List<ulong>();
		foreach (ulong item in characters)
		{
			list.Add(item);
		}
		foreach (ulong item2 in list)
		{
			HouseholdManager.Instance.CurrentHousehold.Data.Characters.Remove(item2);
		}
		HouseholdManager.Instance.CurrentHousehold.IsSaveDirty = true;
		HouseholdManager.Instance.CurrentHousehold.TriggerSave();
		HouseholdManager.Instance.CreateNewHouseholdWithCharacters(list);
	}

	[CommandCategory("CommandCategory_Character")]
	public void KICKSELECTEDCHARACTERSFROMHOUSEHOLD()
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			PrintError("You do not currently have an household");
			return;
		}
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		if (selectedCharactersGUID.Count == 0)
		{
			PrintError("Select at least one character to kick out of your household");
			return;
		}
		foreach (ulong item in selectedCharactersGUID)
		{
			if (HouseholdManager.Instance.CurrentHousehold.Data.Characters.Contains(item))
			{
				AssetCharacterData data = AssetManager.Instance.GetCharacter(item).Data;
				Print("Kicked out " + data.FullName + " from the household");
				HouseholdManager.Instance.CurrentHousehold.Data.Characters.Remove(item);
			}
		}
		HouseholdManager.Instance.CurrentHousehold.IsSaveDirty = true;
		HouseholdManager.Instance.CurrentHousehold.TriggerSave();
	}

	[CommandCategory("CommandCategory_Character")]
	public void ADDSELECTEDCHARACTERSTOHOUSEHOLD()
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			PrintError("You do not currently have an household");
			return;
		}
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		if (selectedCharactersGUID.Count == 0)
		{
			PrintError("Select at least one character to add to your household");
			return;
		}
		foreach (ulong item in selectedCharactersGUID)
		{
			if (!HouseholdManager.Instance.CurrentHousehold.Data.Characters.Contains(item))
			{
				AssetCharacterData data = AssetManager.Instance.GetCharacter(item).Data;
				Print("Added " + data.FullName + " to the household");
				HouseholdManager.Instance.CurrentHousehold.Data.Characters.Add(item);
			}
		}
		HouseholdManager.Instance.CurrentHousehold.IsSaveDirty = true;
		HouseholdManager.Instance.CurrentHousehold.TriggerSave();
	}

	[CommandCategory("CommandCategory_Character")]
	public void VIEWMEMORYLOG()
	{
		if (PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID.Count != 1)
		{
			PrintError("Select one character");
			return;
		}
		foreach (AssetCharacterMemoryLogSaveData memoryLogSaveDatum in AssetManager.Instance.GetCharacter(PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID[0]).Data.MemoryLogSaveData)
		{
			(string, List<string>, Sprite) uIMemoriesItem = MemoryManager.Instance.GetUIMemoriesItem(memoryLogSaveDatum, usesStartTime: true);
			Print(memoryLogSaveDatum.MemoryLogType.ToString() + ": " + string.Join(" ", uIMemoriesItem.Item2) + " (" + FormatService.GetTimeOfDay(memoryLogSaveDatum.StartTime, hour24Mode: true) + " to " + FormatService.GetTimeOfDay(memoryLogSaveDatum.EndTime, hour24Mode: true) + ")\n");
		}
	}

	public void CLEARMEMORIESONALLCHARACTERS()
	{
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			character.Data.MemoryLogSaveData.Clear();
		}
		Print("All memories cleared");
	}

	public void CLEARMEMORIES()
	{
		if (PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID.Count != 1)
		{
			PrintError("Select one character");
		}
		else
		{
			AssetManager.Instance.GetCharacter(PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID[0]).Data.MemoryLogSaveData.Clear();
		}
	}

	public void SHOWSTATUSEFFECTS()
	{
		if (PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID.Count == 0)
		{
			PrintError("Select at least one character");
			return;
		}
		foreach (ulong item in PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID)
		{
			AssetCharacterData data = AssetManager.Instance.GetCharacter(item).Data;
			Print(data.FullName + " HAS: \n");
			if (data.StatusEffectSaveData.Count == 0)
			{
				Print(" NO STATUS EFFECTS\n");
			}
			foreach (AssetCharacterStatusEffectSaveData statusEffectSaveDatum in data.StatusEffectSaveData)
			{
				StatusEffect statusEffectByGUID = Settings.Get<StatusEffects>().GetStatusEffectByGUID(statusEffectSaveDatum.StatusEffectGUID);
				Print(" - " + statusEffectByGUID.DisplayName + " " + ((!statusEffectSaveDatum.Active) ? "[Consumed]" : "") + "\n");
			}
		}
	}

	public void CLEARSTATUSEFFECTS()
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		if (selectedCharactersGUID.Count == 0)
		{
			PrintError("Select at least one character");
			return;
		}
		foreach (ulong item in selectedCharactersGUID)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			character.Data.StatusEffectSaveData.Clear();
			character.IsSaveDirty = true;
			Print("Status effects cleared for " + character.Data.FullName);
		}
	}

	public void CLEARSTATUSEFFECTSONALLCHARACTERS()
	{
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			character.Data.StatusEffectSaveData.Clear();
			character.IsSaveDirty = true;
		}
		Print("All status effects cleared");
	}

	public void CLEARWANTCOOLDOWNS()
	{
		if (PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID.Count != 1)
		{
			PrintError("Select one character");
			return;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID[0]);
		character.Data.BrainLogicForWantsUsedToday.Clear();
		character.Data.LastTimePickedWantForEmotions.Clear();
		character.Data.WantCooldowns.Clear();
		character.IsSaveDirty = true;
		Print("Want brain logic and emotion datas cleared");
	}

	public void COMPLETECURRENTWANTS()
	{
		if (PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID.Count != 1)
		{
			PrintError("Select one character");
			return;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID[0]);
		for (int num = character.Data.Wants.Count - 1; num >= 0; num--)
		{
			WantsManager.Instance.CompleteWant(character, num);
		}
		Print("All wants completed");
	}

	public void SHOWCHARACTERREQUIREMENTS()
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		if (selectedCharactersGUID.Count != 1)
		{
			PrintError("Select one character");
			return;
		}
		List<string> list = new List<string>();
		CharacterRequirement[] allCharacterRequirements = Settings.Get<CharacterRequirements>().AllCharacterRequirements;
		foreach (CharacterRequirement characterRequirement in allCharacterRequirements)
		{
			if (CharacterManager.Instance.CharacterHasCharacterRequirement(selectedCharactersGUID[0], characterRequirement.GUID))
			{
				list.Add(characterRequirement.DisplayName);
			}
		}
		ulong assetGuid = selectedCharactersGUID[0];
		AssetCharacter character = AssetManager.Instance.GetCharacter(assetGuid);
		Print("Character " + character.Data.FullName + " is of type: " + string.Join(", ", list.Select((string x) => x.ToString()).ToArray()));
	}

	public void KILLCHARACTER()
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		if (selectedCharactersGUID.Count != 1)
		{
			PrintError("Select one character");
			return;
		}
		SystemManager.Instance.RegisterMessage(new MessageDeath
		{
			CharacterGUID = selectedCharactersGUID[0],
			PlayerIndex = 0
		});
	}

	public void BECOMEACQUAINTANCEWITHEVERYONE()
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		if (selectedCharactersGUID.Count != 1)
		{
			PrintError("Select one character");
			return;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharactersGUID[0]);
		int num = 0;
		foreach (AssetCharacter character2 in CharacterManager.Instance.Characters)
		{
			if (!character2.IsDummy && RelationshipManager.Instance.GetRelationshipLabel(character.GUID, character2.GUID, 163126251264411687uL, usesEquivalences: true) == null)
			{
				num++;
				RelationshipManager.Instance.UnlockLabel(character.GUID, character2.GUID, 163126251264411687uL, canAddInverseLabels: true);
			}
		}
		character.IsSaveDirty = true;
		Print($"{num} acquaintances labels added");
	}

	public void RESETRELATIONSHIPSFORSELECTEDCHARACTER()
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		if (selectedCharactersGUID.Count != 1)
		{
			PrintError("Select one character");
			return;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharactersGUID[0]);
		List<ulong> list = new List<ulong>();
		for (int num = character.Data.Relationships.Count - 1; num >= 0; num--)
		{
			AssetCharacterRelationshipData assetCharacterRelationshipData = character.Data.Relationships[num];
			list.Add(assetCharacterRelationshipData.With);
			for (int num2 = assetCharacterRelationshipData.RelationshipLabelData.Count - 1; num2 >= 0; num2--)
			{
				AssetCharacterRelationshipLabelData assetCharacterRelationshipLabelData = assetCharacterRelationshipData.RelationshipLabelData[num2];
				RelationshipManager.Instance.RemoveRelationshipLabel(character.GUID, assetCharacterRelationshipData.With, assetCharacterRelationshipLabelData.LabelGUID, canRemoveSymmetricalLabel: true);
			}
			character.Data.Relationships.RemoveAt(num);
			AssetCharacter character2 = AssetManager.Instance.GetCharacter(assetCharacterRelationshipData.With);
			if (character2 != null)
			{
				for (int num3 = character2.Data.Relationships.Count - 1; num3 >= 0; num3--)
				{
					if (character2.Data.Relationships[num3].With == character.GUID)
					{
						character2.Data.Relationships.RemoveAt(num3);
					}
				}
			}
		}
		foreach (ulong item in list)
		{
			if (CharacterManager.Instance.GetCharacterByGUID(item) != null)
			{
				RelationshipManager.Instance.CreateNewRelationship(character.GUID, item);
			}
		}
	}

	public void SETSELECTEDCHARACTERSONFIRE()
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		if (selectedCharactersGUID.Count == 0)
		{
			PrintError("Select at least 1 character");
			return;
		}
		Fire fire = Settings.Get<Fire>();
		foreach (ulong item in selectedCharactersGUID)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			NeedManager.Instance.SetNeedToValue(fire.GetAwayFromFireNeed, character, 0f, force: true);
		}
	}

	public void EXTINGUISHSELECTEDCHARACTERSONFIRE()
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		if (selectedCharactersGUID.Count == 0)
		{
			PrintError("Select at least 1 character");
			return;
		}
		Settings.Get<Fire>();
		foreach (ulong item in selectedCharactersGUID)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			FireManager.Instance.ExtinguishFireOnCharacter(character.GUID);
			foreach (AssetCharacterDataInteraction item2 in character.Data.CurrentInteractionsInQueue)
			{
				item2.State = AssetCharacterDataInteractionState.ToBeCanceled;
			}
		}
	}

	public void SETCHARACTERSHOULDVISUALBELOADED()
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		if (selectedCharactersGUID.Count == 0)
		{
			PrintError("Select at least 1 character");
			return;
		}
		foreach (ulong item in selectedCharactersGUID)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			character.IsVisualLoaded = true;
			character.IsSaveDirty = true;
			Print("Set " + character.Data.FullName + " ShouldVisualBeLoaded to true");
		}
	}

	public void PRINTKNOWNSKINS()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			PrintError("Select a character");
			return;
		}
		Skins skins = Settings.Get<Skins>();
		foreach (ulong knownSkin in CharacterManager.Instance.GetCharacterByGUID(selectedCharacterGUID).Data.KnownSkins)
		{
			Skin skinByGUID = skins.GetSkinByGUID(knownSkin);
			Print(skinByGUID.DisplayName);
		}
	}

	public void LEARNALLSKINS()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			PrintError("Select a character");
			return;
		}
		string arguments = _arguments;
		if (arguments == "")
		{
			PrintError("Enter one skin type (i.e. LEARNALLSKINS Recipes)");
			return;
		}
		Skins skins = Settings.Get<Skins>();
		ulong num = 0uL;
		SkinType[] skinTypes = skins.SkinTypes;
		foreach (SkinType skinType in skinTypes)
		{
			if (skinType.DisplayName.ToLower() == arguments.ToLower())
			{
				num = skinType.GUID;
			}
		}
		if (num == 0L)
		{
			PrintError("No skin type found with name '" + arguments + "'");
			return;
		}
		int num2 = 0;
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(selectedCharacterGUID);
		Skin[] allSkins = skins.AllSkins;
		foreach (Skin skin in allSkins)
		{
			if (skin.SkinType == num && skin.IsVisibleInSkinSelectionMenu && !characterByGUID.Data.KnownSkins.Contains(skin.GUID))
			{
				characterByGUID.Data.KnownSkins.Add(skin.GUID);
				num2++;
			}
		}
		characterByGUID.IsSaveDirty = true;
		Print($"{num2} skins of type {arguments} learned");
	}

	[CommandCategory("CommandCategory_Characters")]
	public void UNSTUCK()
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		if (selectedCharactersGUID.Count == 0)
		{
			PrintError("Select at least 1 character");
			return;
		}
		foreach (ulong item in selectedCharactersGUID)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			CharacterManager.Instance.ReleaseFromCarrying(character);
			CharacterManager.Instance.ReleaseFromRestrictedItem(character);
			CharacterManager.Instance.CheckForInteractionValidityWithNewLifestage(character);
			PathfindingManager.Instance.Unstuck(character);
			Print("Unstucked " + character.Data.FullName);
		}
	}

	[CommandCategory("CommandCategory_Characters")]
	public void UNSTUCKALL()
	{
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			CharacterManager.Instance.ReleaseFromCarrying(character);
			CharacterManager.Instance.ReleaseFromRestrictedItem(character);
			PathfindingManager.Instance.Unstuck(character);
			CharacterManager.Instance.CheckForInteractionValidityWithNewLifestage(character);
			Print("Unstucked " + character.Data.FullName);
		}
	}

	public void MIGRATECHARACTERTOUTFIT()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			PrintError("Select a character");
			return;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		SaveDataCharacterModel currentCharacterModel = character.GetCurrentCharacterModel();
		LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character);
		OutfitLifeStage outfitLigeStageByLifeStage = Settings.Get<CharacterOutfits>().GetOutfitLigeStageByLifeStage(currentLifeStageOfCharacter.GUID);
		OutfitManager.Instance.ChangeCurrentOutfitForLifeStage(character, outfitLigeStageByLifeStage, emptyList: true);
		EquipmentManager.Instance.SetEquipments(character, currentCharacterModel.CurrentlyEquiped);
		Print("MIGRATED TO OUFITS OF: " + character.Data.FullName);
	}

	public void CLEARCHARACTEROUTFITS()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			PrintError("Select a character");
			return;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		SaveDataCharacterModel currentCharacterModel = character.GetCurrentCharacterModel();
		currentCharacterModel.Outfits.Clear();
		currentCharacterModel.CurrentOutfit = 0uL;
		Print("Cleared outfits of " + character.Data.FullName);
	}

	public void MIGRATEPREAMDECHARACTERSTOUTFITS()
	{
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetCharacter>();
		new List<ulong>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			AssetCharacter assetCharacter = assetsOfType.Item1[i] as AssetCharacter;
			if (assetCharacter.PremadeType == PremadeType.PremadeCharacter && !assetCharacter.IsDummy)
			{
				SaveDataCharacterModel currentCharacterModel = assetCharacter.GetCurrentCharacterModel();
				if (currentCharacterModel == null)
				{
					UnityEngine.Debug.Log("character model null " + assetCharacter.Data.FullName);
					continue;
				}
				LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(assetCharacter);
				OutfitLifeStage outfitLigeStageByLifeStage = Settings.Get<CharacterOutfits>().GetOutfitLigeStageByLifeStage(currentLifeStageOfCharacter.GUID);
				OutfitManager.Instance.ChangeCurrentOutfitForLifeStage(assetCharacter, outfitLigeStageByLifeStage, emptyList: true);
				EquipmentManager.Instance.SetEquipments(assetCharacter, currentCharacterModel.CurrentlyEquiped);
				assetCharacter.IsSaveDirty = true;
				assetCharacter.Visual.IsSaveDirty = true;
				assetCharacter.TriggerSave();
			}
		}
		Print("MIGRATED ALL PREMADE CHARACTERS");
	}

	public void CLEANPREMADENAMES()
	{
		(AssetData[] assets, int count) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetCharacter>();
		new List<ulong>();
		AssetData[] item = assetsOfType.assets;
		foreach (AssetData assetData in item)
		{
			if (assetData is AssetCharacter { PremadeType: PremadeType.PremadeCharacter, IsDummy: false } assetCharacter)
			{
				if (assetCharacter.Data.MiddleName == "" || assetCharacter.Data.MiddleName == "B")
				{
					UnityEngine.Debug.Log("Middlename: " + assetCharacter.Data.FullName);
					assetCharacter.Data.MiddleName = "";
					assetCharacter.Data.HasMiddleName = false;
				}
				if (assetCharacter.Data.NickName == "")
				{
					UnityEngine.Debug.Log("Nickname " + assetCharacter.Data.FullName);
					assetCharacter.Data.HasNickName = false;
				}
				assetData.IsSaveDirty = true;
				assetData.TriggerSave();
			}
		}
		Print("CLEANED ALL PREMADE CHARACTERS NAMES");
	}

	public void CLEARPREMADECHARACTEROUTFITS()
	{
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetCharacter>();
		new List<ulong>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			AssetCharacter assetCharacter = assetsOfType.Item1[i] as AssetCharacter;
			if (assetCharacter.PremadeType == PremadeType.PremadeCharacter && !assetCharacter.IsDummy)
			{
				SaveDataCharacterModel currentCharacterModel = assetCharacter.GetCurrentCharacterModel();
				if (currentCharacterModel == null)
				{
					UnityEngine.Debug.Log("character model null " + assetCharacter.Data.FullName);
					continue;
				}
				currentCharacterModel.Outfits.Clear();
				currentCharacterModel.CurrentOutfit = 0uL;
			}
		}
		Print("CLEARED OUTFITS OF PREAMDES");
	}

	public void NEXTLIFESTAGE()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			PrintError("Select a character");
			return;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(selectedCharacterGUID);
		LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(characterByGUID);
		LifeStage nextLifeStage = LifeStageManager.Instance.GetNextLifeStage(currentLifeStageOfCharacter);
		if (nextLifeStage == null)
		{
			PrintError("Character already at last lifestage");
			return;
		}
		characterByGUID.Data.Age = nextLifeStage.StartAge;
		PersonalityManager.Instance.RefreshLifestagePersonality(characterByGUID);
		CharacterManager.Instance.RefreshCharacterLifestage(characterByGUID, doRefreshVisual: true);
		MemoryManager.Instance.WriteMemory(characterByGUID, MemoryLogType.LifeStageIncrease, new MemoryData
		{
			LifeStageGUID = nextLifeStage.GUID
		});
		Print("Character lifestaged up to " + nextLifeStage.DisplayName);
	}

	public void NEXTGROWTHSPURT()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			PrintError("Select a character");
			return;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(selectedCharacterGUID);
		LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(characterByGUID);
		float lifeStageDurationInYears = LifeStageManager.Instance.GetLifeStageDurationInYears(currentLifeStageOfCharacter, characterByGUID.Data.CurrentSpeciesGUID);
		float nextGrowthSpurt = LifeStageManager.Instance.GetNextGrowthSpurt(currentLifeStageOfCharacter, characterByGUID.Data.LastGrowthSpurtHad);
		if (nextGrowthSpurt == 2f)
		{
			PrintError("Lifestage has no more growth spurts to go to");
			return;
		}
		characterByGUID.Data.Age = (float)currentLifeStageOfCharacter.StartAge + lifeStageDurationInYears * nextGrowthSpurt;
		CharacterManager.Instance.RefreshCharacterLifestage(characterByGUID, doRefreshVisual: true);
		Print("Character moved up to next growth spurt");
	}

	public void PREVIOUSLIFESTAGE()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			PrintError("Select a character");
			return;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(selectedCharacterGUID);
		LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(characterByGUID);
		LifeStage previousLifeStage = LifeStageManager.Instance.GetPreviousLifeStage(currentLifeStageOfCharacter);
		if (previousLifeStage == null)
		{
			PrintError("Character already at first lifestage");
			return;
		}
		characterByGUID.Data.Age = previousLifeStage.StartAge;
		PersonalityManager.Instance.RefreshLifestagePersonality(characterByGUID);
		CharacterManager.Instance.RefreshCharacterLifestage(characterByGUID, doRefreshVisual: true);
		RelationshipManager.Instance.CleanRelationshipLabelsForLifestage(characterByGUID);
		Print("Character lifestaged down to " + previousLifeStage.DisplayName);
	}

	public void PREVIOUSGROWTHSPURT()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			PrintError("Select a character");
			return;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(selectedCharacterGUID);
		LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(characterByGUID);
		float lifeStageDurationInYears = LifeStageManager.Instance.GetLifeStageDurationInYears(currentLifeStageOfCharacter, characterByGUID.Data.CurrentSpeciesGUID);
		float previousGrowthSpurt = LifeStageManager.Instance.GetPreviousGrowthSpurt(currentLifeStageOfCharacter, characterByGUID.Data.LastGrowthSpurtHad);
		if (previousGrowthSpurt == 0f)
		{
			PrintError("Lifestage has no more growth spurts to go to");
			return;
		}
		characterByGUID.Data.LastGrowthSpurtHad = previousGrowthSpurt;
		characterByGUID.Data.Age = (float)currentLifeStageOfCharacter.StartAge + lifeStageDurationInYears * previousGrowthSpurt;
		CharacterManager.Instance.RefreshCharacterLifestage(characterByGUID, doRefreshVisual: true);
		Print("Character moved up to previous growth spurt");
	}

	public void UPDATECHARACTERVISUALTORECENTPREMADE()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.Players[0].GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			PrintError("Select a character");
			return;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(selectedCharacterGUID);
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetCharacter>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			AssetCharacter assetCharacter = (AssetCharacter)assetsOfType.Item1[i];
			if (assetCharacter.PremadeType == PremadeType.PremadeCharacter && !assetCharacter.IsDummy && assetCharacter.GUID == characterByGUID.PremadeGUID)
			{
				characterByGUID.Data.VoiceActor = assetCharacter.Data.VoiceActor;
				characterByGUID.Visual.Data = assetCharacter.Visual.Data;
				characterByGUID.Visual.Data.IsTextureDirty = true;
				characterByGUID.Visual.Data.IsMeshCompositionDirty = true;
				characterByGUID.Visual.IsSaveDirty = true;
				Print("UPDATED CHARACTER TO PREMADE " + assetCharacter.Data.FullName);
				return;
			}
		}
		Print("NO PREMADE WAS FOUND FOR CHARACTER " + characterByGUID.Data.FullName);
	}

	public void UPDATEALLCHARACTERVISUALSTORECENTPREMADE()
	{
		List<AssetCharacter> characters = CharacterManager.Instance.Characters;
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetCharacter>();
		int num = 0;
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			AssetCharacter assetCharacter = (AssetCharacter)assetsOfType.Item1[i];
			if (assetCharacter.PremadeType != PremadeType.PremadeCharacter || assetCharacter.IsDummy)
			{
				continue;
			}
			foreach (AssetCharacter item in characters)
			{
				if (assetCharacter.GUID == item.PremadeGUID)
				{
					item.Data.VoiceActor = assetCharacter.Data.VoiceActor;
					item.Visual.Data = assetCharacter.Visual.Data;
					item.Visual.Data.IsTextureDirty = true;
					item.Visual.Data.IsMeshCompositionDirty = true;
					item.Visual.IsSaveDirty = true;
					num++;
				}
			}
		}
		Print($"UPDATED {num} CHARACTER(S) TO RECENT PREMADE VISUAL");
	}

	public void INVOKE()
	{
		if (PlayerManager.Instance.Players[0].State != GameStates.CharacterCreator)
		{
			PrintError("This cheat must be called in the Paramaker");
			return;
		}
		string text = _arguments.ToLower();
		if (text == "")
		{
			PrintError("Please enter a Patreon Key");
			return;
		}
		List<ulong> allCharactersInPatreonHousehold = CharacterManager.Instance.GetAllCharactersInPatreonHousehold(text);
		foreach (ulong item in allCharactersInPatreonHousehold)
		{
			CharacterManager.Instance.CreateNewCharacterByPremadeGUID(item, HouseholdManager.Instance.CurrentHousehold);
		}
		if (allCharactersInPatreonHousehold.Count > 0)
		{
			Print($"Loaded {allCharactersInPatreonHousehold.Count} Character(s) from Patreon");
		}
		else
		{
			Print("No characters were found with the Patreon Key " + text);
		}
	}

	public void CLEARALLNPCDESTINATIONANDLOTINFO()
	{
		foreach (AssetCharacter allNPC in CharacterManager.Instance.GetAllNPCs())
		{
			allNPC.Data.CurrentTownAutonomyTargetLot = 0uL;
			allNPC.Data.CurrentTownAutonomyRule = 0uL;
			allNPC.Data.TownAutonomyDestinationState = TownAutonomyDestinationState.Idle;
			allNPC.Data.CurrentTownAutonomyWalkPath.Clear();
			allNPC.Data.EndOfCurrentTownAutonomyAction = ParaTime.TotalMinutes;
			allNPC.Data.PathfindingData = null;
			allNPC.Data.CurrentInteractionsInQueue.Clear();
		}
		Print($"Cleared all {CharacterManager.Instance.Characters.Count} NPC destination and lot info");
	}

	public void SAVEOUTFITASPREMADE()
	{
		string arguments = _arguments;
		if (arguments == "")
		{
			PrintError("MUST SET A NAME TO OUTFITS ");
			return;
		}
		ulong selectedCharacterGUID = PlayerManager.Instance.Players[0].GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			PrintError("SELECT A CHARACTER");
			return;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(selectedCharacterGUID);
		characterByGUID.GetCurrentCharacterModel();
		SaveDataCharacterOutfit currentOutfit = OutfitManager.Instance.GetCurrentOutfit(characterByGUID);
		ulong num = OutfitManager.Instance.SaveOutfitAsPremade(currentOutfit, arguments);
		Print($"SAVED NEW OUTFIT {num}");
	}

	public void RESETTOWNAUTONOMY()
	{
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			CharacterManager.Instance.ResetTownAutonomy(character);
		}
	}

	private void RestoreCharacter(AssetCharacter character)
	{
		character.Data.StatusEffectSaveData.Clear();
		Need[] allNeeds = Settings.Get<Needs>().AllNeeds;
		foreach (Need need in allNeeds)
		{
			NeedManager.Instance.ForceReliefNeed(need.GUID, character);
		}
		character.Data.Age = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character).StartAge;
		AssetHousehold householdByGUID = HouseholdManager.Instance.GetHouseholdByGUID(character.Data.HouseholdLastIn);
		if (householdByGUID == null)
		{
			PrintError("Character's previous household is null, adding them back to the current household...");
			HouseholdManager.Instance.CurrentHousehold.Data.Characters.AddUnique(character.GUID);
		}
		else
		{
			householdByGUID.Data.Characters.AddUnique(character.GUID);
			householdByGUID.IsSaveDirty = true;
		}
	}

	public void REVIVEALLSELECTEDCHARACTERS()
	{
		foreach (ulong item in PlayerManager.Instance.HybridPlayer1.Player.SelectedCharactersGUID)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item);
			if (characterByGUID.Data.IsDead)
			{
				RestoreCharacter(characterByGUID);
				characterByGUID.Data.IsDead = false;
				Print(characterByGUID.Data.FullName + " revived!");
			}
		}
	}

	public void BRINGBACKSELECTEDCHARACTERSFROMSOCIALSERVICES()
	{
		foreach (ulong item in PlayerManager.Instance.HybridPlayer1.Player.SelectedCharactersGUID)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item);
			if (characterByGUID.Data.TakenAwayBySocialServices)
			{
				RestoreCharacter(characterByGUID);
				characterByGUID.Data.TakenAwayBySocialServices = false;
				Print(characterByGUID.Data.FullName + " was brought back from the social services!");
			}
		}
	}

	public void REMOVESTRANGERRELATIONSHIPS()
	{
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			List<AssetCharacterRelationshipData> relationships = character.Data.Relationships;
			for (int num = relationships.Count - 1; num >= 0; num--)
			{
				AssetCharacterRelationshipData assetCharacterRelationshipData = relationships[num];
				for (int num2 = assetCharacterRelationshipData.RelationshipLabelData.Count - 1; num2 >= 0; num2--)
				{
					if (assetCharacterRelationshipData.RelationshipLabelData[num2].LabelGUID == 5137536480899685557L)
					{
						assetCharacterRelationshipData.RelationshipLabelData.RemoveAt(num2);
					}
				}
				if (assetCharacterRelationshipData.RelationshipLabelData.Count == 0)
				{
					relationships.RemoveAt(num);
				}
			}
		}
		Print("All stranger relationship labels removed");
	}

	public void PRINTNULLCHARACTERS()
	{
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetCharacter>();
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			AssetCharacter assetCharacter = assetsOfType.Item1[i] as AssetCharacter;
			if (assetCharacter.Data.FullName == " ")
			{
				Print("Character at path " + assetCharacter.FilePath + " is potentially null");
			}
		}
	}

	[CommandCategory("CommandCategory_Player")]
	public void SHOWCURRENTCHARACTERGUID()
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		if (selectedCharactersGUID.Count == 0)
		{
			PrintError("Select at least one character");
			return;
		}
		foreach (ulong item in selectedCharactersGUID)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			Print("Character " + character.Data.FullName + " GUID: " + item);
		}
	}

	[CommandCategory("CommandCategory_Player")]
	public void EDITCHARACTER()
	{
		ulong currentCharacterGUID = PlayerManager.Instance.Players[0].GetSelectedCharacterGUID();
		if (currentCharacterGUID == 0L)
		{
			PrintError("CANNOT EDIT, NO CHARACTER SELECTED");
			return;
		}
		UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(0);
		uITransitionFade.ActionFadedIn = delegate
		{
			SystemManager.Instance.RegisterMessage(new MessageSetPlayerCharacterCreatorMode
			{
				PlayerIndex = 0
			});
			UI.Get<UICharacterCreator>(0).UpdateUI(AssetManager.Instance.GetCharacter(currentCharacterGUID));
			UI.Get<UIDeveloperTools>(0).IsVisible = false;
		};
		uITransitionFade.Show();
	}

	public void IMPORTPATREONCHARACTERS()
	{
		if (PlayerManager.Instance.HybridPlayer1.Player.State != GameStates.CharacterCreator)
		{
			PrintError(TranslationManager.Get("UIPrompt_ImportPatreonCharactersParamakerError"));
			return;
		}
		List<ulong> charactersToCreate = CharacterManager.Instance.GetAllCharactersInPatreonHousehold(_arguments);
		if (charactersToCreate.Count == 0)
		{
			PrintError(TranslationManager.Get("UIPrompt_ImportPatreonCharactersCodeError"));
			return;
		}
		List<UIPromptData> list = new List<UIPromptData>();
		bool flag = HouseholdManager.Instance.GetCharactersInCurrentHousehold().Count + charactersToCreate.Count > Settings.Get<Households>().MaxCharactersInHousehold;
		if (!flag)
		{
			list.Add(new UIPromptData
			{
				ButtonText = "UIPrompt_Merge",
				CallbackAction = delegate
				{
					HouseholdManager.Instance.MergeHousehold(0, charactersToCreate);
					Print(TranslationManager.Get("UIPrompt_ImportPatreonCharactersSuccess"));
				}
			});
		}
		list.Add(new UIPromptData
		{
			ButtonText = "UIPrompt_Replace",
			CallbackAction = delegate
			{
				UI.Get<UIPrompt>(0).ShowOkCancel("", "UIPrompt_ConfirmReplaceHousehold", delegate
				{
					HouseholdManager.Instance.ReplaceHousehold(0, HouseholdManager.Instance.CurrentHousehold);
					Print(TranslationManager.Get("UIPrompt_ImportPatreonCharactersSuccess"));
				}, defaultIsOK: true, null, 0uL, 0uL);
			}
		});
		list.Add(new UIPromptData
		{
			ButtonText = "UIPrompt_Cancel",
			IsDefaultSelected = true
		});
		UI.Get<UIPrompt>(0).Show("UIPrompt_MergeHousehold", (!flag) ? "UIPrompt_MergeHouseholdMessage" : "UIPrompt_OnlyReplaceHouseholdMessage", list.ToArray());
	}

	public void SHOWCHARACTERRELATIONSHIPS()
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		if (selectedCharactersGUID.Count == 0)
		{
			PrintError("Select at least one character");
			return;
		}
		foreach (ulong item in selectedCharactersGUID)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			Print("Relationships of " + character.Data.FullName + ": \n");
			if (character.Data.Relationships.Count == 0)
			{
				Print(" No relationships\n");
				continue;
			}
			foreach (AssetCharacterRelationshipData relationship in character.Data.Relationships)
			{
				AssetCharacter character2 = AssetManager.Instance.GetCharacter(relationship.With);
				string arg = ((character2 != null) ? character2.Data.FullName : "Unknown Character");
				Print($" - With {arg} ({relationship.With}): \n");
				foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in relationship.RelationshipLabelData)
				{
					RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(relationshipLabelDatum.LabelGUID);
					string arg2 = ((labelByGUID != null) ? labelByGUID.DisplayName : "Unknown Label");
					Print($"   - {arg2} {relationshipLabelDatum.Level}\n");
				}
			}
		}
	}

	public void REMOVERELATIONSHIP()
	{
		string text = _arguments.ToLower();
		if (!text.Contains(":"))
		{
			PrintError("Wrong format, use REMOVERELATIONSHIP From Name:To Name");
			return;
		}
		string[] array = text.Split(':');
		foreach (AssetCharacter character2 in CharacterManager.Instance.Characters)
		{
			if (character2.Data.FullName.ToLower() != array[0].ToLower())
			{
				continue;
			}
			for (int num = character2.Data.Relationships.Count - 1; num >= 0; num--)
			{
				AssetCharacterRelationshipData assetCharacterRelationshipData = character2.Data.Relationships[num];
				AssetCharacter character = AssetManager.Instance.GetCharacter(assetCharacterRelationshipData.With);
				if (character != null && !(character.Data.FullName.ToLower() != array[1].ToLower()))
				{
					for (int num2 = character.Data.Relationships.Count - 1; num2 >= 0; num2--)
					{
						if (character.Data.Relationships[num2].With == character2.GUID)
						{
							character.Data.Relationships.RemoveAt(num2);
							break;
						}
					}
					character2.IsSaveDirty = true;
					character.IsSaveDirty = true;
					character2.Data.Relationships.RemoveAt(num);
					Print("Removed relationship between " + array[0] + " and " + array[1]);
					return;
				}
			}
			PrintError("No relationship found with name " + array[1]);
			return;
		}
		PrintError("No character found with name " + array[0]);
	}

	public void SHOWALLUSABLEKNOWNSKINS()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			PrintError("Select a character");
			return;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(selectedCharacterGUID);
		string arguments = _arguments;
		if (arguments == "")
		{
			PrintError("Enter one skin type (i.e. SHOWALLUSABLEKNOWNSKINS Recipes)");
			return;
		}
		Skins skins = Settings.Get<Skins>();
		ulong num = 0uL;
		SkinType[] skinTypes = skins.SkinTypes;
		foreach (SkinType skinType in skinTypes)
		{
			if (skinType.DisplayName.ToLower() == arguments.ToLower())
			{
				num = skinType.GUID;
			}
		}
		if (num == 0L)
		{
			PrintError("No skin type found with name '" + arguments + "'");
			return;
		}
		List<Skin> usableKnownSkins = ItemManager.Instance.GetUsableKnownSkins(characterByGUID, num);
		Print($"There is {usableKnownSkins.Count} usable known skins of type {arguments} for {characterByGUID.Data.FullName}:");
		foreach (Skin item in usableKnownSkins)
		{
			Print(" - " + item.DisplayName);
		}
	}

	public void SHOWRANDOMUSABLEKNOWNSKINS()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			PrintError("Select a character");
			return;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(selectedCharacterGUID);
		string arguments = _arguments;
		if (arguments == "")
		{
			PrintError("Enter one skin type (i.e. SHOWALLUSABLEKNOWNSKINS Recipes)");
			return;
		}
		Skins skins = Settings.Get<Skins>();
		ulong num = 0uL;
		SkinType[] skinTypes = skins.SkinTypes;
		foreach (SkinType skinType in skinTypes)
		{
			if (skinType.DisplayName.ToLower() == arguments.ToLower())
			{
				num = skinType.GUID;
			}
		}
		if (num == 0L)
		{
			PrintError("No skin type found with name '" + arguments + "'");
			return;
		}
		List<Skin> usableKnownSkins = ItemManager.Instance.GetUsableKnownSkins(characterByGUID, num, returnRandomAndFirstOneOnly: true);
		Print($"There is {usableKnownSkins.Count} usable known skins of type {arguments} for {characterByGUID.Data.FullName}:");
		foreach (Skin item in usableKnownSkins)
		{
			Print(" - " + item.DisplayName);
		}
	}

	public void SHUFFLEOCCUPATIONEXTRAS()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			PrintError("Select a character");
			return;
		}
		foreach (AssetCharacterOccupationData occupation in CharacterManager.Instance.GetCharacterByGUID(selectedCharacterGUID).Data.Occupations)
		{
			occupation.PendingRandomizedUpgrades.Clear();
			occupation.CurrentPendingUpgradeLastGeneratedAtCount = 0;
		}
	}

	public void SETFILTER()
	{
		string arguments = _arguments;
		if (arguments.Trim().Length == 0 || arguments.Split(' ').Length != 2 || (arguments.Split(' ')[1].Trim().ToLower() != "on" && arguments.Split(' ')[1].Trim().ToLower() != "off"))
		{
			Print("Please enter <name or GUID of the filter> [on/off]");
			return;
		}
		PostProcessingPresets postProcessingPresets = Settings.Get<PostProcessingPresets>();
		if (!ulong.TryParse(arguments.Split(' ')[0].Trim(), out var result) && postProcessingPresets.GetPostProcessingPresetByName(arguments.Split(' ')[0].Trim()) != null)
		{
			result = postProcessingPresets.GetPostProcessingPresetByName(arguments.Split(' ')[0].Trim()).GUID;
		}
		if (result == 0L)
		{
			Print("Filter not found!");
		}
		else if (arguments.Split(' ')[1].Trim().ToLower() == "on")
		{
			PostProcessingManager.Instance.AddFilter(result);
		}
		else
		{
			PostProcessingManager.Instance.RemoveFilter(result);
		}
	}

	[CommandCategory("CommandCategory_Fun")]
	public void EIGHTBALL()
	{
		string[] array = new string[12]
		{
			"Damn right ;)", "The stars say no", "Meh, why not?", "error, failed to load response", "Ehhh, mmmm... yeah okay", "NOOOOOO", "Sure!", "Definitely", "hell yeah", "Nope.",
			"Not in a million years.", "Why you ask me? Do I look like I know?"
		};
		int num = UnityEngine.Random.Range(0, array.Length);
		Print(array[num]);
	}

	[CommandCategory("CommandCategory_Fun")]
	public void BEAR()
	{
		string results = " __         __\n/  \\.-\"\"\"-./  \\\n\\    -   -    /\n |   o   o   |\n \\  .-'''-.  /\n  '-\\__Y__/-'\n     `---`";
		Print(results);
	}

	[CommandCategory("CommandCategory_Fun")]
	public void HOTEL()
	{
		Print("Trivago");
	}

	[CommandCategory("CommandCategory_Fun")]
	public void EQUIFAX()
	{
		string results = "Plan complet supérieur(MD) Equifax - Pas de nouvelles, bonnes nouvelles!\n---\nCharlie Paralives,\nEquifax surveille votre dossier de crédit et nous sommes heureux de vous informer qu‘il n‘y a eu aucun événement d'importance rapporté le mois dernier. Dans ce cas-ci, pas de nouvelles, bonnes nouvelles!";
		Print(results);
	}

	[CommandCategory("CommandCategory_Fun")]
	public void RANDOMIZEALLDEFORMATIONS()
	{
		DeformationSliders deformationSliders = Settings.Get<DeformationSliders>();
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		DeformationSlider[] sliders = deformationSliders.Sliders;
		foreach (DeformationSlider deformationSlider in sliders)
		{
			if (deformationSlider.CharacterModelGUID == character.Data.CurrentCharacterModelGUID && !(deformationSlider.DisplayName == "Position"))
			{
				float value = UnityEngine.Random.Range(0f, 1f);
				CharacterDeformationSliderManager.Instance.SetCharacterSlider(character, deformationSlider.GUID, value);
			}
		}
	}

	[CommandCategory("CommandCategory_Fun")]
	public void SPIN()
	{
		UISuccessChanceWheel uISuccessChanceWheel = UI.Get<UISuccessChanceWheel>();
		float neededValue = 0.5f;
		if (_arguments.Length > 0)
		{
			if (float.TryParse(_arguments.Replace("%", ""), out var result))
			{
				if (result > 1f)
				{
					neededValue = Mathf.Clamp(result, 0f, 100f) / 100f;
				}
				else
				{
					neededValue = Mathf.Clamp(result, 0f, 1f);
				}
			}
			else
			{
				PrintError("You must type a number. For example: Spin 25%.");
			}
		}
		float rolledValue = UnityEngine.Random.Range(0f, 1f);
		RectTransform component = UI.Get<UIDeveloperTools>(_currentPlayerIndex).UICheatCommands.InputCommand.GetComponent<RectTransform>();
		uISuccessChanceWheel.Show(component, rolledValue, neededValue, AreStakesBig: false, delegate
		{
			OnSuccessChanceWheelFinished(rolledValue <= neededValue);
		});
		void OnSuccessChanceWheelFinished(bool success)
		{
			if (success)
			{
				Print("Congrats!");
			}
			else
			{
				Print("Better luck next time");
			}
		}
	}

	[CommandCategory("CommandCategory_Fun")]
	public void TESTFLYINGREWARDS()
	{
		UIFlyingRewards uIFlyingRewards = UI.Get<UIFlyingRewards>(0);
		Vector3 position = UI.Get<UIDeveloperTools>(_currentPlayerIndex).UICheatCommands.InputCommand.GetComponent<RectTransform>().position;
		uIFlyingRewards.Spawn(position, Vector3.zero, 4, null, 0f, 220f, 250f);
	}

	[CommandCategory("CommandCategory_General")]
	public void CLEAR()
	{
		UI.Get<UIDeveloperTools>(_currentPlayerIndex).UICheatCommands.ClearAll();
	}

	[CommandCategory("CommandCategory_General")]
	public void STOP()
	{
		UI.Get<UIDeveloperTools>(_currentPlayerIndex).UICheatCommands.SetScheduledCommand("");
	}

	[CommandCategory("CommandCategory_General")]
	public void HELP()
	{
		string newLine = Environment.NewLine;
		Dictionary<string, List<(string, string, bool)>> dictionary = new Dictionary<string, List<(string, string, bool)>>();
		MethodInfo[] methods = GetType().GetMethods();
		foreach (MethodInfo methodInfo in methods)
		{
			if (methodInfo.Name == methodInfo.Name.ToUpper())
			{
				string text = TranslationManager.Get("Command_" + methodInfo.Name);
				if (text == "Command_" + methodInfo.Name)
				{
					text = TranslationManager.Get("Command_Undefined");
				}
				IEnumerable<Attribute> customAttributes = methodInfo.GetCustomAttributes(typeof(CommandCategory));
				string key = "";
				if (customAttributes.Count() > 0)
				{
					key = ((CommandCategory)customAttributes.First()).TranslationTag;
				}
				if (!dictionary.ContainsKey(key))
				{
					dictionary[key] = new List<(string, string, bool)>();
				}
				dictionary[key].Add((methodInfo.Name, text, false));
			}
		}
		Cheats cheats = Settings.Get<Cheats>();
		if (cheats.Aliases.Length != 0 && !dictionary.ContainsKey("Alias"))
		{
			dictionary["Alias"] = new List<(string, string, bool)>();
		}
		CheatCommandAlias[] aliases = cheats.Aliases;
		foreach (CheatCommandAlias cheatCommandAlias in aliases)
		{
			if (cheatCommandAlias.Description == 0L)
			{
				dictionary["Alias"].Add((cheatCommandAlias.Alias.ToUpper(), TranslationManager.Get("Command_Undefined"), true));
			}
			else
			{
				dictionary["Alias"].Add((cheatCommandAlias.Alias.ToUpper(), TranslationManager.Get(cheatCommandAlias.Description), true));
			}
		}
		foreach (KeyValuePair<string, List<(string, string, bool)>> item in dictionary)
		{
			item.Value.Sort();
		}
		if (_arguments.Trim().Length > 0)
		{
			string compare = _arguments.Trim().ToUpper();
			string text2 = "";
			(string, string, bool) tuple = ("", "", false);
			foreach (KeyValuePair<string, List<(string, string, bool)>> item2 in dictionary)
			{
				(string, string, bool) tuple2 = item2.Value.FirstOrDefault(((string, string, bool) tuple3) => tuple3.Item1 == compare);
				if (tuple2.Item1 != null)
				{
					text2 = item2.Key;
					tuple = tuple2;
					break;
				}
			}
			if (tuple.Item1 != "")
			{
				string text3 = "";
				if (text2 != "")
				{
					text3 = text3 + TranslationManager.Get(text2) + " command ";
				}
				text3 = text3 + tuple.Item1 + newLine;
				text3 = ((tuple.Item2 == null) ? (text3 + "-No Description set") : (text3 + "-" + tuple.Item2));
				Print(text3);
			}
			else
			{
				PrintError("Command " + compare + " does not exist.");
			}
			return;
		}
		string text4 = "LIST OF COMMANDS" + newLine;
		foreach (KeyValuePair<string, List<(string, string, bool)>> item3 in dictionary)
		{
			text4 = ((!(item3.Key == "")) ? (text4 + TranslationManager.Get(item3.Key) + newLine) : (text4 + TranslationManager.Get("CommandCategory_Uncategorized") + newLine));
			foreach (var item4 in item3.Value)
			{
				text4 = text4 + "   " + item4.Item1 + newLine;
			}
		}
		Print(text4);
	}

	[CommandCategory("CommandCategory_General")]
	public void ALIASES()
	{
		string newLine = Environment.NewLine;
		string text = "LIST OF ALIASES" + newLine;
		CheatCommandAlias[] aliases = Settings.Get<Cheats>().Aliases;
		foreach (CheatCommandAlias cheatCommandAlias in aliases)
		{
			text = text + cheatCommandAlias.Alias + ":" + newLine;
			string[] array = cheatCommandAlias.Command.Split(';');
			foreach (string text2 in array)
			{
				text = text + "   " + text2 + newLine;
			}
		}
		Print(text);
	}

	[CommandCategory("CommandCategory_General")]
	public void SCHEDULE()
	{
		if (_arguments.Trim().Length > 0)
		{
			Print("Command scheduled successfully.");
			UI.Get<UIDeveloperTools>(_currentPlayerIndex).UICheatCommands.SetScheduledCommand(_arguments);
		}
		else
		{
			ErrorInvalidArgument();
		}
	}

	public void SEARCHSETTINGS()
	{
		ulong gUID = ulong.Parse(_arguments.Trim());
		SettingSearchManager.Instance.CreateDirectRequest(gUID, OnSearchCompleted);
		void OnSearchCompleted(List<string> results)
		{
			foreach (string result in results)
			{
				Print(result);
			}
		}
	}

	public void STARTCAMERATUTORIAL()
	{
		CameraTutorialManager.Instance.StartTutorial();
		Print("Starting camera tutorial");
	}

	public void STARTMULTISELECTTUTORIAL()
	{
		MultiselectTutorialManager.Instance.StartTutorial();
		Print("Starting multiselect tutorial");
	}

	public void PRINTTRANSLATABLEBRAINLOGICS()
	{
		BrainLogic brainLogic = Settings.Get<BrainLogic>();
		StatusEffects statusEffects = Settings.Get<StatusEffects>();
		string text = "";
		BrainTriggerAndLogic[] brainTriggersAndLogics = brainLogic.BrainTriggersAndLogics;
		foreach (BrainTriggerAndLogic brainTriggerAndLogic in brainTriggersAndLogics)
		{
			if (!brainTriggerAndLogic.Enabled || brainTriggerAndLogic.Logic == null)
			{
				continue;
			}
			bool flag = false;
			BrainLogicLine[] logic = brainTriggerAndLogic.Logic;
			foreach (BrainLogicLine brainLogicLine in logic)
			{
				if (brainLogicLine.LogicType != BrainLogicType.DO || brainLogicLine.Outcome == null)
				{
					continue;
				}
				if (brainLogicLine.Outcome.Type == OutcomeType.AddStatusEffect || brainLogicLine.Outcome.Type == OutcomeType.AddStatusEffectBasedOnKnownSkill || brainLogicLine.Outcome.Type == OutcomeType.AddStatusEffectBasedOnLastPracticedSkill)
				{
					StatusEffect statusEffectByGUID = statusEffects.GetStatusEffectByGUID(brainLogicLine.Outcome.StatusEffectGUID);
					if (statusEffectByGUID == null || statusEffectByGUID.Effects == null)
					{
						continue;
					}
					StatusEffectEffect[] effects = statusEffectByGUID.Effects;
					foreach (StatusEffectEffect statusEffectEffect in effects)
					{
						if (statusEffectEffect.EffectType == StatusEffectEffectTypes.ChangeJobPerformance || statusEffectEffect.EffectType == StatusEffectEffectTypes.Emotion || statusEffectEffect.EffectType == StatusEffectEffectTypes.MaskNeed || statusEffectEffect.EffectType == StatusEffectEffectTypes.NeedCapChange || statusEffectEffect.EffectType == StatusEffectEffectTypes.NeedValueOverride || statusEffectEffect.EffectType == StatusEffectEffectTypes.SkillLearningSpeed || statusEffectEffect.EffectType == StatusEffectEffectTypes.SkillLearningSpeedMultiplier || statusEffectEffect.EffectType == StatusEffectEffectTypes.SkillLearningSpeedOverride)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
				if (brainLogicLine.Outcome.Want != 0L)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				text = text + brainTriggerAndLogic.DisplayName + "\n";
			}
		}
		UnityEngine.Debug.Log(text);
		Print(text);
	}

	public void PRINTTRANSLATABLESTATUSEFFECTS()
	{
		string text = "";
		StatusEffect[] allStatusEffects = Settings.Get<StatusEffects>().AllStatusEffects;
		foreach (StatusEffect statusEffect in allStatusEffects)
		{
			bool flag = false;
			if (statusEffect.IsShownAsMainEmotion)
			{
				flag = true;
			}
			if (statusEffect.Effects != null)
			{
				StatusEffectEffect[] effects = statusEffect.Effects;
				foreach (StatusEffectEffect statusEffectEffect in effects)
				{
					if (statusEffectEffect.EffectType == StatusEffectEffectTypes.ChangeJobPerformance || statusEffectEffect.EffectType == StatusEffectEffectTypes.MaskEmotion || statusEffectEffect.EffectType == StatusEffectEffectTypes.MaskNeed)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				text = text + statusEffect.DisplayName + "\n";
			}
		}
		UnityEngine.Debug.Log(text);
		Print(text);
	}

	public void ADDMISSINGTRANSLATIONS()
	{
		Translations translations = Settings.Get<Translations>();
		BrainLogic brainLogic = Settings.Get<BrainLogic>();
		StatusEffects statusEffects = Settings.Get<StatusEffects>();
		BrainTriggerAndLogic[] brainTriggersAndLogics = brainLogic.BrainTriggersAndLogics;
		foreach (BrainTriggerAndLogic brainTriggerAndLogic in brainTriggersAndLogics)
		{
			if (!brainTriggerAndLogic.Enabled || brainTriggerAndLogic.Logic == null)
			{
				continue;
			}
			bool flag = false;
			BrainLogicLine[] logic = brainTriggerAndLogic.Logic;
			foreach (BrainLogicLine brainLogicLine in logic)
			{
				if (brainLogicLine.LogicType != BrainLogicType.DO || brainLogicLine.Outcome == null)
				{
					continue;
				}
				if (brainLogicLine.Outcome.Type == OutcomeType.AddStatusEffect || brainLogicLine.Outcome.Type == OutcomeType.AddStatusEffectBasedOnKnownSkill || brainLogicLine.Outcome.Type == OutcomeType.AddStatusEffectBasedOnLastPracticedSkill)
				{
					StatusEffect statusEffectByGUID = statusEffects.GetStatusEffectByGUID(brainLogicLine.Outcome.StatusEffectGUID);
					if (statusEffectByGUID == null || statusEffectByGUID.Effects == null)
					{
						continue;
					}
					StatusEffectEffect[] effects = statusEffectByGUID.Effects;
					foreach (StatusEffectEffect statusEffectEffect in effects)
					{
						if (statusEffectEffect.EffectType == StatusEffectEffectTypes.ChangeJobPerformance || statusEffectEffect.EffectType == StatusEffectEffectTypes.Emotion || statusEffectEffect.EffectType == StatusEffectEffectTypes.MaskNeed || statusEffectEffect.EffectType == StatusEffectEffectTypes.NeedCapChange || statusEffectEffect.EffectType == StatusEffectEffectTypes.NeedValueOverride || statusEffectEffect.EffectType == StatusEffectEffectTypes.SkillLearningSpeed || statusEffectEffect.EffectType == StatusEffectEffectTypes.SkillLearningSpeedMultiplier || statusEffectEffect.EffectType == StatusEffectEffectTypes.SkillLearningSpeedOverride)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
				if (brainLogicLine.Outcome.Want != 0L)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				string key = "BrainLogic_" + brainTriggerAndLogic.DisplayName;
				if (!TranslationManager.Has(key))
				{
					ulong newGUID = AssetManager.GetNewGUID();
					int index = translations.Items.Length;
					Settings.TranslationsSetterAPI.Items_SetArraySize(translations.Items.Length + 1);
					Settings.TranslationsSetterAPI.Items_GetArrayElement(index, newGUID).SetGUID(newGUID);
					Settings.TranslationsSetterAPI.Items_GetArrayElement(index, newGUID).SetKey(key);
					Settings.TranslationsSetterAPI.Items_GetArrayElement(index, newGUID).SetValue(FormatService.AddSpacesBetweenUpperCamelCaseWords(brainTriggerAndLogic.DisplayName));
					translations.RebuildDictionnary();
				}
			}
		}
	}

	public void DRAWCIRCLE()
	{
		float result;
		if (_arguments.Trim().Length == 0)
		{
			ErrorInvalidArgument();
			PrintError("Invalid argument for DrawCircle command. Please provide a radius. Example: DRAWCIRCLE 5");
		}
		else if (float.TryParse(_arguments.Trim(), out result))
		{
			Vector3 currentObjectRaycastWorldPosition = PlayerManager.Instance.Players[_currentPlayerIndex].CurrentObjectRaycastWorldPosition;
			GizmosManager.Instance.DrawCircle(currentObjectRaycastWorldPosition, result, 10f, Color.white);
			Print("Drawing gizmo circle of radius " + result);
		}
		else
		{
			ErrorInvalidArgument();
		}
	}

	public void DRAWSPHERE()
	{
		float result;
		if (_arguments.Trim().Length == 0)
		{
			ErrorInvalidArgument();
			PrintError("Invalid argument for DrawSphere command. Please provide a radius. Example: DRAWSPHERE 5");
		}
		else if (float.TryParse(_arguments.Trim(), out result))
		{
			Vector3 currentObjectRaycastWorldPosition = PlayerManager.Instance.Players[_currentPlayerIndex].CurrentObjectRaycastWorldPosition;
			GizmosManager.Instance.DrawWireSphere(currentObjectRaycastWorldPosition, result, 10f, Color.white);
			Print("Drawing gizmo sphere of radius " + result);
		}
		else
		{
			ErrorInvalidArgument();
		}
	}

	public void DRAWSPHEREAT()
	{
		string[] array = _arguments.Trim().Split(' ');
		if (array.Length != 4)
		{
			ErrorInvalidArgument();
			PrintError("Invalid argument for DrawSphereAt command. Please provide a radius. Example: DRAWSPHEREAT 10 0 10 5 (where the first 3 numbers are the position and the last one is the radius)");
			return;
		}
		array = array.Select((string a) => a.Replace(",", "")).ToArray();
		if (float.TryParse(array[0], out var result) && float.TryParse(array[1], out var result2) && float.TryParse(array[2], out var result3) && float.TryParse(array[3], out var result4))
		{
			Vector3 vector = new Vector3(result, result2, result3);
			GizmosManager.Instance.DrawWireSphere(vector, result4, 10f, Color.white);
			string text = result4.ToString();
			Vector3 vector2 = vector;
			Print("Drawing gizmo sphere of radius " + text + " at position " + vector2.ToString());
		}
		else
		{
			ErrorInvalidArgument();
		}
	}

	public void CLEARALLDEBUGGZMOS()
	{
		GizmosManager.Instance.ClearAllDebugGizmos();
		Print("All debug gizmos cleared.");
	}

	public void CLEARPLAYERPREFS()
	{
		PlayerPrefs.DeleteAll();
	}

	public void UNLOCKALLCOLLECTIBLEELEMENTS()
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return;
		}
		List<ulong> collectibles = HouseholdManager.Instance.CurrentHousehold.Data.Collectibles;
		CollectibleElement[] allCollectibleElements = Settings.Get<Collectibles>().AllCollectibleElements;
		foreach (CollectibleElement collectibleElement in allCollectibleElements)
		{
			if (!collectibles.Contains(collectibleElement.GUID))
			{
				collectibles.Add(collectibleElement.GUID);
			}
		}
	}

	public void CLEARCOLLECTIBLEELEMENTS()
	{
		if (HouseholdManager.Instance.HasCurrentHousehold)
		{
			HouseholdManager.Instance.CurrentHousehold.Data.Collectibles.Clear();
		}
	}

	public void SHOWALLCALENDAREVENTS()
	{
		if (SavedGameManager.Instance.CurrentSavedGame == null)
		{
			PrintError("No save game loaded.");
			return;
		}
		CalendarEvents calendarEvents = Settings.Get<CalendarEvents>();
		List<AssetSavedGameCalendarEvent> calendarEvents2 = SavedGameManager.Instance.CurrentSavedGame.Data.CalendarEvents;
		Print($"There are {calendarEvents2.Count} calendar events:");
		foreach (AssetSavedGameCalendarEvent item in calendarEvents2)
		{
			CalendarEvent calendarEventByGUID = calendarEvents.GetCalendarEventByGUID(item.CalendarEventGUID);
			if (calendarEventByGUID != null)
			{
				AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(item.Lot);
				string logDebugName = LotManager.Instance.GetLogDebugName(lotByGUID);
				Print($" - {calendarEventByGUID.DisplayName}, StartParaTime: {item.StartParaTime}, Duration: {item.Duration}, Lot: {logDebugName}");
			}
		}
	}

	[CommandCategory("CommandCategory_Genetics")]
	public void DELETEALLGENOME()
	{
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			character.GetCurrentSpecies().Genome = new Genome();
			character.Visual.IsSaveDirty = true;
		}
		Print("Deleted the genome of every character successfully.");
	}

	[CommandCategory("CommandCategory_Genetics")]
	public void RESETALLGENOME()
	{
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			GeneticsManager.Instance.GetNewGenomeFromCharacter(character, character.Data.Gender, setParentAlleles: true);
			character.Visual.IsSaveDirty = true;
		}
		Print("Reinitialized the genome of every character successfully.");
	}

	[CommandCategory("CommandCategory_Genetics")]
	public void PRINTGENOME()
	{
		Player player = PlayerManager.Instance.Players[_currentPlayerIndex];
		Genome genome = AssetManager.Instance.GetCharacter(player.GetSelectedCharacterGUID()).GetCurrentSpecies().Genome;
		Genetics genetics = Settings.Get<Genetics>();
		string text = "";
		ActiveGene[] genes = genome.Genes;
		foreach (ActiveGene activeGene in genes)
		{
			Gene geneByGUID = genetics.GetGeneByGUID(activeGene.GeneReferenceGUID);
			if (geneByGUID != null)
			{
				text = text + geneByGUID.DisplayName + "\n";
				ulong[] array = new ulong[2] { activeGene.Allele0, activeGene.Allele1 };
				foreach (ulong guid in array)
				{
					Allele alleleByGUID = genetics.GetAlleleByGUID(guid);
					text = text + alleleByGUID.DisplayName + " ";
				}
				text += " \n";
			}
		}
		Print(text);
	}

	[CommandCategory("CommandCategory_Genetics")]
	public void PRINTGENETICSDEFORMATIONS()
	{
		Player player = PlayerManager.Instance.Players[_currentPlayerIndex];
		Genome genome = AssetManager.Instance.GetCharacter(player.GetSelectedCharacterGUID()).GetCurrentSpecies().Genome;
		DeformationSliders deformationSliders = Settings.Get<DeformationSliders>();
		string text = "\n";
		ActiveDeformation[] deformationValues = genome.DeformationValues;
		foreach (ActiveDeformation activeDeformation in deformationValues)
		{
			DeformationSlider deformationSliderByGUID = deformationSliders.GetDeformationSliderByGUID(activeDeformation.DeformationGUID);
			text = text + deformationSliderByGUID.DisplayName + " " + activeDeformation.ActiveValue;
			text = text + "\n(P0: " + activeDeformation.Parent0Value + " P1: " + activeDeformation.Parent1Value + ")";
		}
		Print(text);
	}

	[CommandCategory("CommandCategory_Genetics")]
	public void SETSEX()
	{
		Player player = PlayerManager.Instance.Players[_currentPlayerIndex];
		AssetCharacter character = AssetManager.Instance.GetCharacter(player.GetSelectedCharacterGUID());
		Genome genome = character.GetCurrentSpecies().Genome;
		if (_arguments.Length == 0)
		{
			PrintError("Precise sex of character: F (Female), M (Male) or C (Custom)");
			return;
		}
		switch (_arguments[0])
		{
		case 'F':
			genome.ActiveSex.Sex = Sex.Female;
			Print("Sex set to female");
			break;
		case 'M':
			genome.ActiveSex.Sex = Sex.Male;
			Print("Sex set to male");
			break;
		case 'C':
			genome.ActiveSex.Sex = Sex.Custom;
			Print("Sex set to custom");
			break;
		default:
			PrintError("Sex can be F (Female), M (Male) or C (Custom)");
			break;
		}
		character.IsSaveDirty = true;
	}

	[CommandCategory("CommandCategory_Genetics")]
	public void GETSEX()
	{
		Player player = PlayerManager.Instance.Players[_currentPlayerIndex];
		Genome genome = AssetManager.Instance.GetCharacter(player.GetSelectedCharacterGUID()).GetCurrentSpecies().Genome;
		Print(genome.ActiveSex.Sex.ToString());
	}

	[CommandCategory("CommandCategory_Interactions")]
	public void SHOWACTIONS()
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[_currentPlayerIndex].GetSelectedCharacterGUID());
		if (character == null)
		{
			PrintError("Please select a character.");
			return;
		}
		Actions actions = Settings.Get<Actions>();
		Interactions interactions = Settings.Get<Interactions>();
		string text = "";
		Posture postureByGUID = Settings.Get<Actions>().GetPostureByGUID(character.Data.CurrentPosture);
		text = text + "Current posture: " + ((postureByGUID == null) ? "None" : postureByGUID.DisplayName) + Environment.NewLine;
		if (character.Data.CurrentInteractionsInQueue.Count == 0)
		{
			text += "Character has no interactions in the interaction queue.";
		}
		foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
		{
			InteractionUnit interactionByGUID = interactions.GetInteractionByGUID(item.InteractionSettingGUID);
			if (interactionByGUID == null)
			{
				text += $"Error: Interaction with GUID {item.InteractionSettingGUID} does not exists.";
				continue;
			}
			text += $"{item.State} interaction: {interactionByGUID.DisplayName}";
			if (item.State == AssetCharacterDataInteractionState.Running)
			{
				if (item.CurrentActionList == null || item.CurrentActionList.Count == 0)
				{
					text = text + Environment.NewLine + "   No actions";
				}
				else
				{
					for (int i = item.CurrentActionListIndex; i < item.CurrentActionList.Count; i++)
					{
						CurrentAction currentAction = item.CurrentActionList[i];
						ActionUnit actionByGUID = actions.GetActionByGUID(currentAction.ActionSettingGUID);
						text = ((actionByGUID == null) ? (text + $"{Environment.NewLine}  {i}   Missing control panel data: Action {currentAction} does not exist") : ((i != item.CurrentActionListIndex) ? (text + $"{Environment.NewLine}  {i}   Incoming action: {actionByGUID.DisplayName}") : (text + $"{Environment.NewLine}  {i}   Current action: {actionByGUID.DisplayName}   {ParaTime.TotalMinutes - currentAction.StartParaTimeMinutes}")));
					}
				}
			}
			text += Environment.NewLine;
		}
		Print(text);
	}

	[CommandCategory("CommandCategory_Interactions")]
	public void SHOWALLACTIONS()
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[_currentPlayerIndex].GetSelectedCharacterGUID());
		if (character == null)
		{
			PrintError("Please select a character.");
			return;
		}
		string allActionOfCharacterString = ActionManager.Instance.GetAllActionOfCharacterString(character);
		Print(allActionOfCharacterString);
	}

	[CommandCategory("CommandCategory_Interactions")]
	public void SHOWINTERACTIONS()
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[_currentPlayerIndex].GetSelectedCharacterGUID());
		if (character == null)
		{
			PrintError("Please select a character.");
			return;
		}
		Interactions interactions = Settings.Get<Interactions>();
		string text = "";
		if (character.Data.CurrentInteractionsInQueue.Count == 0)
		{
			text += "Character has no interactions in the interaction queue.";
		}
		foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
		{
			InteractionUnit interactionByGUID = interactions.GetInteractionByGUID(item.InteractionSettingGUID);
			if (interactionByGUID == null)
			{
				text += $"Error: Interaction with GUID {item.InteractionSettingGUID} does not exists.";
				continue;
			}
			text += $"{item.State} interaction: {interactionByGUID.DisplayName}\n";
			text += $"\tGUID: {item.GUID}\n\tSocialGroupGUID: {item.SocialGroupGUID}\n\titem: {item.ItemInstanceID}\n\tCurrentAction Index: [{item.CurrentActionListIndex}]";
			text += Environment.NewLine;
		}
		Print(text);
	}

	[CommandCategory("CommandCategory_Interactions")]
	public void SHOWCANCELLINGINTERACTION()
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[_currentPlayerIndex].GetSelectedCharacterGUID());
		if (character == null)
		{
			PrintError("Please select a character.");
			return;
		}
		Interactions interactions = Settings.Get<Interactions>();
		string text = "";
		if (character.Data.CurrentInteractionsInQueue.Count == 0)
		{
			text += "Character has no interactions in the interaction queue.";
		}
		bool flag = false;
		foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
		{
			if (item.State != AssetCharacterDataInteractionState.ToBeCanceled && item.State != AssetCharacterDataInteractionState.Cancelling && item.State != AssetCharacterDataInteractionState.ToBeDeleted && !item.IsCancelling)
			{
				continue;
			}
			InteractionUnit interactionByGUID = interactions.GetInteractionByGUID(item.InteractionSettingGUID);
			if (interactionByGUID == null)
			{
				text += $"Error: Interaction with GUID {item.InteractionSettingGUID} does not exists.";
				continue;
			}
			flag = true;
			text += $"{item.State} interaction: {interactionByGUID.DisplayName}\n";
			text += $"\tIsWaitingOnPathfindingToBeCancelled : {item.IsWaitingOnPathfindingToBeCancelled}, IsCancelling: {item.IsCancelling}\n";
			for (int i = 0; i < item.CurrentActionList.Count; i++)
			{
				CurrentAction currentAction = item.CurrentActionList[i];
				ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(currentAction.ActionSettingGUID);
				if (actionByGUID == null)
				{
					text += $"{Environment.NewLine} Action {currentAction.ActionSettingGUID} does not exist";
					continue;
				}
				text += $"{Environment.NewLine} [{currentAction.State}] Action: {actionByGUID.DisplayName}, ";
				text += $"Action Unit is cancelable: {actionByGUID.IsCancellable}";
			}
			text += Environment.NewLine;
		}
		if (!flag)
		{
			Print("No interaction is currently being cancelled.");
		}
		else
		{
			Print(text);
		}
	}

	[CommandCategory("CommandCategory_Interactions")]
	public void TOGGLEMULTITASKINGDEBUGTOOLTIPS()
	{
		bool showMultitaskingDebugToolTipInInteractionQueue = InteractionManager.Instance.ShowMultitaskingDebugToolTipInInteractionQueue;
		showMultitaskingDebugToolTipInInteractionQueue = !showMultitaskingDebugToolTipInInteractionQueue;
		InteractionManager.Instance.ShowMultitaskingDebugToolTipInInteractionQueue = showMultitaskingDebugToolTipInInteractionQueue;
		Print(showMultitaskingDebugToolTipInInteractionQueue ? "Mouse Hovering the interaction queue items will now show a multitasking compatibility report." : "Mouse Hovering the interaction queue items will no longer show a multitasking compatibility report.");
	}

	[CommandCategory("CommandCategory_Interactions")]
	public void SHOWTHOUGHTS()
	{
		Print("Temporairement non disponible");
	}

	[CommandCategory("CommandCategory_Interactions")]
	public void SETTHOUGHT()
	{
		Print("Temporairement non disponible");
	}

	[CommandCategory("CommandCategory_Interactions")]
	public void CANCELSELECTEDCHARACTERSINTERACTIONS()
	{
		if (PlayerManager.Instance.Players[0].SelectedCharactersGUID.Count == 0)
		{
			PrintError("Please select a character.");
		}
		else
		{
			CancelAllInteractions(PlayerManager.Instance.Players[0].SelectedCharactersGUID);
		}
	}

	[CommandCategory("CommandCategory_Interactions")]
	public void CANCELALLHOUSEHOLDINTERACTIONS()
	{
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		if (currentHousehold == null)
		{
			PrintError("No household selected.");
		}
		else
		{
			CancelAllInteractions(currentHousehold.Data.Characters);
		}
	}

	[CommandCategory("CommandCategory_Interactions")]
	public void CANCELALLCHARACTERSINTERACTIONS()
	{
		CancelAllInteractions(CharacterManager.Instance.Characters.Select((AssetCharacter x) => x.GUID).ToList());
	}

	private static void CancelAllInteractions(List<ulong> characters)
	{
		foreach (ulong character in characters)
		{
			foreach (AssetCharacterDataInteraction item in AssetManager.Instance.GetCharacter(character).Data.CurrentInteractionsInQueue)
			{
				item.State = AssetCharacterDataInteractionState.ToBeCanceled;
			}
		}
	}

	[CommandCategory("CommandCategory_Interactions")]
	public void DELETESELECTEDCHARACTERSINTERACTIONS()
	{
		if (PlayerManager.Instance.Players[0].SelectedCharactersGUID.Count == 0)
		{
			PrintError("Please select a character.");
		}
		else
		{
			DeleteAllInteractions(PlayerManager.Instance.Players[0].SelectedCharactersGUID);
		}
	}

	private static void DeleteAllInteractions(List<ulong> characters)
	{
		foreach (ulong character in characters)
		{
			foreach (AssetCharacterDataInteraction item in AssetManager.Instance.GetCharacter(character).Data.CurrentInteractionsInQueue)
			{
				item.State = AssetCharacterDataInteractionState.ToBeDeleted;
			}
		}
	}

	[CommandCategory("CommandCategory_Interactions")]
	public void SHOWALLACTIONWITHITEMFINDERS()
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.Players[0].SelectedCharactersGUID;
		if (selectedCharactersGUID.Count != 1)
		{
			PrintError("Please select a character.");
			return;
		}
		Actions actions = Settings.Get<Actions>();
		int num = 0;
		int num2 = 0;
		ActionUnit[] allActions = actions.AllActions;
		foreach (ActionUnit actionUnit in allActions)
		{
			ContextData actionContextDataForRequirements = new ContextData
			{
				CharacterGUID = selectedCharactersGUID[0],
				OtherCharacterGUID = 0uL,
				ItemInstanceID = -1
			};
			switch (ItemFinderRuleManager.NavigateToFirstActionWithItemFinder(actionUnit, 0uL, actionContextDataForRequirements).result)
			{
			case ItemFinderRuleManager.NavigateToFirstActionWithItemFinderResult.NoActionFinderFound:
				UnityEngine.Debug.LogError(actionUnit.DisplayName + " -> Not Found");
				break;
			case ItemFinderRuleManager.NavigateToFirstActionWithItemFinderResult.Found:
				num++;
				break;
			case ItemFinderRuleManager.NavigateToFirstActionWithItemFinderResult.Unsuported:
				num2++;
				break;
			}
		}
		int num3 = num + num2;
		UnityEngine.Debug.Log($"Done: {num3} / {actions.AllActions.Length}");
	}

	[CommandCategory("CommandCategory_Interactions")]
	public void SHOWCANCELINTERACTIONDETAILS()
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[_currentPlayerIndex].GetSelectedCharacterGUID());
		if (character == null)
		{
			PrintError("Please select a character.");
			return;
		}
		string cancelInteractionDetailsString = InteractionManager.Instance.GetCancelInteractionDetailsString(character);
		Print(cancelInteractionDetailsString);
	}

	[CommandCategory("CommandCategory_Interactions")]
	public void SHOWPATHFINDINGDATA()
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[_currentPlayerIndex].GetSelectedCharacterGUID());
		if (character == null)
		{
			PrintError("Please select a character.");
			return;
		}
		string pathFindingDataString = InteractionManager.Instance.GetPathFindingDataString(character);
		Print(pathFindingDataString);
	}

	[CommandCategory("CommandCategory_Interactions")]
	public void MISSINGTRANSLATIONSOFINTERACTIONS()
	{
		Interactions interactions = Settings.Get<Interactions>();
		int num = 0;
		Print("INTERACTIONS");
		InteractionUnit[] allInteractions = interactions.AllInteractions;
		foreach (InteractionUnit interactionUnit in allInteractions)
		{
			if (!TranslationManager.Has(interactionUnit.TranslationKey) || !(TranslationManager.Get(interactionUnit.TranslationKey) != ""))
			{
				num++;
				Print($"\tInteraction {interactionUnit.GUID} - <color=\"yellow\">{interactionUnit.DisplayName}</color> has <#B80F0A>NO TRASNLATION KEY</color>");
			}
		}
		int num2 = 0;
		int num3 = 0;
		Print("INTERACTIONS GROUPS");
		InteractionGroup[] interactionGroups = interactions.InteractionGroups;
		foreach (InteractionGroup interactionGroup in interactionGroups)
		{
			bool flag = TranslationManager.Has(interactionGroup.TranslationKey) && TranslationManager.Get(interactionGroup.TranslationKey) != "";
			string text = $"\tInteraction Group {interactionGroup.GUID} - <color=\"yellow\">{interactionGroup.DisplayName}</color>";
			if (!flag)
			{
				num2++;
				text += "</color> has <#B80F0A>NO TRASNLATION KEY</color>";
			}
			List<string> list = new List<string>();
			if (interactionGroup.ChildrenInteractionAndGroups != null)
			{
				InteractionGroupItem[] childrenInteractionAndGroups = interactionGroup.ChildrenInteractionAndGroups;
				foreach (InteractionGroupItem interactionGroupItem in childrenInteractionAndGroups)
				{
					if (interactionGroupItem.IsNestedNameDifferentThanInteractionName && (!TranslationManager.Has(interactionGroupItem.NestedNameTranslationKey) || !(TranslationManager.Get(interactionGroupItem.NestedNameTranslationKey) != "")))
					{
						num3++;
						list.Add($"\t\t*- Nested Interaction {interactionGroupItem.GUID} - <#FFDB58>{interactionGroupItem.DisplayNameOfNestedInteraction}</color> has <#B80F0A>NO TRASNLATION KEY</color>");
					}
				}
			}
			if (!flag || list.Count > 0)
			{
				Print(text);
			}
			foreach (string item in list)
			{
				Print(item);
			}
		}
		if (num == 0 && num2 == 0 && num3 == 0)
		{
			Print("NO INTERACTIONS, NESTED INTERACTIONS OR INTERACTION GROUPS ARE MISSING THEIR TRANSLATION KEY");
		}
	}

	[CommandCategory("CommandCategory_Items")]
	public void COUNTITEMS()
	{
		int count = ItemManager.Instance.AllItems.Count;
		Print($"There is {count} items\n");
	}

	public void SETITEMONFIRE()
	{
		Player player = PlayerManager.Instance.Players[0];
		if (player.ItemSelected == null)
		{
			Print("Select an item");
			return;
		}
		ItemObjectRoot itemSelected = player.ItemSelected;
		FireManager.Instance.SetFireOnItem(itemSelected);
	}

	public void EXTINGUISHALLFIRES()
	{
		ulong itemStateOnFire = Settings.Get<ItemStates>().ItemStateOnFire;
		ItemManager instance = ItemManager.Instance;
		List<AssetLot> currentPlayerHouseholdLots = HouseholdManager.Instance.CurrentPlayerHouseholdLots;
		Fire fire = Settings.Get<Fire>();
		foreach (AssetLot item in currentPlayerHouseholdLots)
		{
			if (item == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, List<ParticleEffectInstance>> item2 in item.ItemInstanceOnFire)
			{
				ItemObjectRoot itemByInstanceID = instance.GetItemByInstanceID(item2.Key);
				if (!itemByInstanceID.IsOnFire)
				{
					continue;
				}
				instance.ProcessStateEffectRule(itemByInstanceID, new ItemEffects
				{
					Duration = 0f,
					State = itemStateOnFire,
					StateEffect = StateRuleEffect.RemoveState
				});
				foreach (ParticleEffectInstance item3 in item2.Value)
				{
					ParticleManager.Instance.StopParticleEffect(item3);
				}
			}
			item.ItemInstanceOnFire.Clear();
		}
		List<AssetCharacter> characters = CharacterManager.Instance.Characters;
		FireManager instance2 = FireManager.Instance;
		foreach (AssetCharacter item4 in characters)
		{
			if (!StatusEffectManager.Instance.HasStatusEffect(fire.OnFireStatus, item4))
			{
				continue;
			}
			instance2.ExtinguishFireOnCharacter(item4.GUID);
			foreach (AssetCharacterDataInteraction item5 in item4.Data.CurrentInteractionsInQueue)
			{
				item5.State = AssetCharacterDataInteractionState.ToBeCanceled;
			}
		}
		instance2.ItemsOnFirePerLot.Clear();
		instance2.FireObjects.Clear();
	}

	public void SHOWITEMINFOS()
	{
		Player player = PlayerManager.Instance.Players[0];
		ItemObjectRoot itemObjectRoot = player.ItemSelected;
		if ((object)itemObjectRoot == null)
		{
			itemObjectRoot = player.ItemInPlacement?.Item;
		}
		if (itemObjectRoot == null)
		{
			Print("Select an item");
			return;
		}
		Print("Item: " + itemObjectRoot.gameObject.name + "\n");
		Print($"InstanceID: {itemObjectRoot.InstanceID}\n");
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemObjectRoot.CatalogueGUID);
		if (itemByGUID.Tag.Length != 0)
		{
			Print("Tags:\n");
		}
		UlongAndGuid[] tag = itemByGUID.Tag;
		foreach (UlongAndGuid ulongAndGuid in tag)
		{
			BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(ulongAndGuid);
			Print("  - " + tagByGUID.DisplayName + "\n");
		}
	}

	public void SHOWITEMPLACEMENT()
	{
		Player player = PlayerManager.Instance.Players[0];
		ItemObjectRoot itemObjectRoot = player.ItemSelected;
		if ((object)itemObjectRoot == null)
		{
			itemObjectRoot = player.ItemInPlacement?.Item;
		}
		if (itemObjectRoot == null)
		{
			Print("Select an item");
			return;
		}
		Print("Item: " + itemObjectRoot.gameObject.name + "\n");
		Print($"InstanceID: {itemObjectRoot.InstanceID}\n");
		Print($"Position: {itemObjectRoot.transform.position}\n");
		Print("Placement: \n");
		Print($"  - LotPlacedOnGUID: {itemObjectRoot.LotPlacedOnGUID}\n");
		Print($"  - Layer: {itemObjectRoot.Layer}\n");
		Print("  - ItemPlacedOnGUID: " + ((itemObjectRoot.ItemPlacedOn == null) ? "None" : itemObjectRoot.ItemPlacedOn.InstanceID.ToString()) + "\n");
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(itemObjectRoot.LotPlacedOnGUID);
		if (lotByGUID != null)
		{
			string logDebugName = LotManager.Instance.GetLogDebugName(lotByGUID);
			Print($"  - LotPlacedOn: {logDebugName} (GUID: {itemObjectRoot.LotPlacedOnGUID})\n");
		}
		Print("  - ItemAttatchedGUID: " + ((itemObjectRoot.ItemAttachedTo == null) ? "None" : itemObjectRoot.ItemAttachedTo.InstanceID.ToString()) + "\n");
		Print("  - WallSectionPlacedOn: " + ((itemObjectRoot.WallSectionPlacedOn == null) ? "None" : itemObjectRoot.WallSectionPlacedOn.InstanceID.ToString()) + "\n");
		Print("  - FloorPlacedOn: " + ((itemObjectRoot.FloorPlacedOn == null) ? "None" : itemObjectRoot.FloorPlacedOn.InstanceID.ToString()) + "\n");
		Print($"  - PlacedOnTerrain: {itemObjectRoot.PlacedOnTerrain}\n");
		if (itemObjectRoot.ItemsOnThis.Count > 0)
		{
			Print($"  - ItemsOnThis count : {itemObjectRoot.ItemsOnThis.Count}\n");
		}
		if (itemObjectRoot.ItemsAttachedToThis.Count > 0)
		{
			Print($"  - ItemsAttachedToThis count : {itemObjectRoot.ItemsAttachedToThis.Count}\n");
		}
	}

	public void SHOWITEMTRANSFORM()
	{
		Player player = PlayerManager.Instance.Players[0];
		ItemObjectRoot itemObjectRoot = player.ItemSelected;
		if ((object)itemObjectRoot == null)
		{
			itemObjectRoot = player.ItemInPlacement?.Item;
		}
		if (itemObjectRoot == null)
		{
			Print("Select an item");
			return;
		}
		Print("Item: " + itemObjectRoot.gameObject.name + "\n");
		Print($"InstanceID: {itemObjectRoot.InstanceID}\n");
		Print($"Transform Position: {itemObjectRoot.transform.position}\n");
		Print("ItemCubeTransform : \n");
		Print($"  - LocalPosition: {itemObjectRoot.CubeTransform.LocalPosition}\n");
		Print($"  - LocalRotation: {itemObjectRoot.CubeTransform.LocalRotation}\n");
		Print($"  - Pivot: {itemObjectRoot.CubeTransform.Pivot}\n");
		Print($"  - Size:{itemObjectRoot.CubeTransform.Size}\n");
		if (itemObjectRoot.ItemOffset != null)
		{
			Print($"ItemObjectOffset: (OriginalPosition: {itemObjectRoot.ItemOffset.OriginalPosition}, Offset: {itemObjectRoot.ItemOffset.Offset}, OriginalOffset: {itemObjectRoot.ItemOffset.OriginalOffset})\n");
		}
		else
		{
			Print("ItemObjectOffset: None\n");
		}
	}

	public void SETITEMSTATE()
	{
		Player player = PlayerManager.Instance.Players[_currentPlayerIndex];
		ItemObjectRoot itemObjectRoot = player.ItemSelected;
		if ((object)itemObjectRoot == null)
		{
			itemObjectRoot = player.ItemInPlacement?.Item;
		}
		if (itemObjectRoot == null)
		{
			Print("Select an item");
			return;
		}
		string[] array = _arguments.Split(' ');
		if (array.Length != 2)
		{
			PrintError("Invalid format. Correct format example:\nSetItemState IsOn 1");
			return;
		}
		string text = array[0].ToLower();
		float result = -1f;
		if (!float.TryParse(array[1], out result))
		{
			PrintError("The second argument should be a float. Correct format example:\nSetItemState IsOn 1");
			return;
		}
		ItemState[] states = Settings.Get<ItemStates>().States;
		foreach (ItemState itemState in states)
		{
			if (itemState.DisplayName.ToLower() == text)
			{
				if (itemObjectRoot.StateValues.ContainsKey(itemState.GUID))
				{
					ItemManager.Instance.ProcessUpdateStateEffectRule(itemObjectRoot, new ItemEffects
					{
						State = itemState.GUID,
						Value = result,
						StateEffect = StateRuleEffect.SetValue
					});
				}
				else
				{
					ItemManager.Instance.ProcessUpdateStateEffectRule(itemObjectRoot, new ItemEffects
					{
						State = itemState.GUID,
						Value = result,
						StateEffect = StateRuleEffect.AddState
					});
				}
				Print($"The item {itemObjectRoot.name} has the state {itemState.DisplayName} with value {result}");
				ItemManager.Instance.CheckBrokenessOfItem(itemObjectRoot);
				return;
			}
		}
		PrintError("There is no item state named \"" + array[0] + "\"");
	}

	public void SHOWCHARACTERUSEDITEMSTATES()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			PrintError("Select a character");
			return;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(selectedCharacterGUID);
		if (characterByGUID == null)
		{
			PrintError("Character not found");
			return;
		}
		AssetCharacterDataInteraction firstRunningInteractionOfCharacter = InteractionManager.Instance.GetFirstRunningInteractionOfCharacter(selectedCharacterGUID);
		if (firstRunningInteractionOfCharacter == null)
		{
			Print(characterByGUID.Data.FullName + " is not doing any interaction.");
			return;
		}
		if (!firstRunningInteractionOfCharacter.UsedItem.IsSome(out var value))
		{
			Print(characterByGUID.Data.FullName + " current interaction is not using any item.");
		}
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(value.ItemInstanceID);
		if (itemByInstanceID == null)
		{
			PrintError("Item not found");
			return;
		}
		Print("Character: " + characterByGUID.Data.FullName + ".");
		ShowItemStateWithDefault(itemByInstanceID);
	}

	[CommandCategory("CommandCategory_Interactions")]
	public void SHOWITEMSTATES()
	{
		Player player = PlayerManager.Instance.Players[0];
		ItemObjectRoot itemObjectRoot = player.ItemSelected;
		if ((object)itemObjectRoot == null)
		{
			itemObjectRoot = player.ItemInPlacement?.Item;
		}
		if ((object)itemObjectRoot == null)
		{
			itemObjectRoot = ItemManager.Instance.ItemInEditionRoot;
		}
		if (itemObjectRoot != null)
		{
			ShowItemStateWithDefault(itemObjectRoot);
			return;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[_currentPlayerIndex].GetSelectedCharacterGUID());
		if (character != null)
		{
			ShowCharacterInteractionSkins(character);
		}
	}

	private void ShowCharacterInteractionSkins(AssetCharacter selectedCharacter)
	{
		Interactions interactions = Settings.Get<Interactions>();
		Skins skins = Settings.Get<Skins>();
		ItemStates itemStates = Settings.Get<ItemStates>();
		string text = "";
		if (selectedCharacter.Data.CarriedItemInstanceID >= 0)
		{
			ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(selectedCharacter.Data.CarriedItemInstanceID);
			Skin skinByGUID = skins.GetSkinByGUID(itemByInstanceID.CurrentSkinGUID);
			text = text + "Carried Item " + itemByInstanceID.transform.name + " (Skins: " + (skinByGUID?.DisplayName ?? "None") + ") :\n";
			foreach (KeyValuePair<ulong, float> stateValue in itemByInstanceID.StateValues)
			{
				ItemState stateByGUID = itemStates.GetStateByGUID(stateValue.Key);
				text += $"  - {stateByGUID.DisplayName} : {stateValue.Value}\n";
			}
			text += Environment.NewLine;
		}
		if (selectedCharacter.Data.CurrentInteractionsInQueue.Count == 0)
		{
			text += "Character has no interactions in the interaction queue.";
		}
		foreach (AssetCharacterDataInteraction item in selectedCharacter.Data.CurrentInteractionsInQueue)
		{
			if (item.State < AssetCharacterDataInteractionState.Running)
			{
				continue;
			}
			InteractionUnit interactionByGUID = interactions.GetInteractionByGUID(item.InteractionSettingGUID);
			Skin skinByGUID2 = skins.GetSkinByGUID(item.SkinGUID);
			text += string.Format("{0} interaction {1} (Skins: {2})\n", item.State, interactionByGUID.DisplayName, skinByGUID2?.DisplayName ?? "None");
			for (int i = 0; i < item.CopiedItemStates.Count; i++)
			{
				(ulong, float) tuple = item.CopiedItemStates[i];
				ItemState stateByGUID2 = itemStates.GetStateByGUID(tuple.Item1);
				text = ((stateByGUID2 == null) ? (text + $"  - Missing Item State data GUID {tuple.Item1} does not exist\n") : (text + $"  - {stateByGUID2.DisplayName} : {tuple.Item2}\n"));
			}
			if (item.TargetItem.IsSome(out var value))
			{
				ItemObjectRoot itemByInstanceID2 = ItemManager.Instance.GetItemByInstanceID(value.ItemInstanceID);
				Skin skinByGUID3 = skins.GetSkinByGUID(itemByInstanceID2.CurrentSkinGUID);
				text = text + "  Target Item " + itemByInstanceID2.transform.name + " (Skins: " + (skinByGUID3?.DisplayName ?? "None") + ") :\n";
				foreach (KeyValuePair<ulong, float> stateValue2 in itemByInstanceID2.StateValues)
				{
					ItemState stateByGUID3 = itemStates.GetStateByGUID(stateValue2.Key);
					text += $"  - {stateByGUID3.DisplayName} : {stateValue2.Value}\n";
				}
			}
			if (item.UsedItem.IsSome(out var value2))
			{
				ItemObjectRoot itemByInstanceID3 = ItemManager.Instance.GetItemByInstanceID(value2.ItemInstanceID);
				Skin skinByGUID4 = skins.GetSkinByGUID(itemByInstanceID3.CurrentSkinGUID);
				text = text + "  Used Item " + itemByInstanceID3.transform.name + " (Skins: " + (skinByGUID4?.DisplayName ?? "None") + ") :\n";
				foreach (KeyValuePair<ulong, float> stateValue3 in itemByInstanceID3.StateValues)
				{
					ItemState stateByGUID4 = itemStates.GetStateByGUID(stateValue3.Key);
					text += $"  - {stateByGUID4.DisplayName} : {stateValue3.Value}\n";
				}
			}
			if (item.ItemCreatedInstanceID != 0)
			{
				ItemObjectRoot itemByInstanceID4 = ItemManager.Instance.GetItemByInstanceID(item.ItemCreatedInstanceID);
				if (itemByInstanceID4 == null)
				{
					text += $"  Created Item not found (InstanceID: {item.ItemCreatedInstanceID})\n";
				}
				else
				{
					Skin skinByGUID5 = skins.GetSkinByGUID(itemByInstanceID4.CurrentSkinGUID);
					text = text + "  Created Item " + itemByInstanceID4.transform.name + " (Skins: " + (skinByGUID5?.DisplayName ?? "None") + ") :\n";
					foreach (KeyValuePair<ulong, float> stateValue4 in itemByInstanceID4.StateValues)
					{
						ItemState stateByGUID5 = itemStates.GetStateByGUID(stateValue4.Key);
						text += $"  - {stateByGUID5.DisplayName} : {stateValue4.Value}\n";
					}
				}
			}
			Dictionary<(ulong itemCatalogueGUID, ulong bodyLocatorGUID), GameObject> animationItemsDictionnary = ItemManager.Instance.GetAnimationItemsDictionnary(selectedCharacter.GUID);
			int num = 0;
			foreach (KeyValuePair<(ulong, ulong), GameObject> item2 in animationItemsDictionnary)
			{
				ItemObjectRoot component = item2.Value.GetComponent<ItemObjectRoot>();
				Skin skinByGUID6 = skins.GetSkinByGUID(component.CurrentSkinGUID);
				text += string.Format("  Animation Item {0} {1} (Skins: {2}):\n", num, component.transform.name, skinByGUID6?.DisplayName ?? "None");
				foreach (KeyValuePair<ulong, float> stateValue5 in component.StateValues)
				{
					ItemState stateByGUID6 = itemStates.GetStateByGUID(stateValue5.Key);
					text += $"  - {stateByGUID6.DisplayName} : {stateValue5.Value}\n";
				}
				num++;
			}
			ItemObjectRoot itemOnTargetedItemPlacementSlot = InteractionManager.Instance.GetItemOnTargetedItemPlacementSlot(item, 0uL);
			if (itemOnTargetedItemPlacementSlot != null)
			{
				Skin skinByGUID7 = skins.GetSkinByGUID(itemOnTargetedItemPlacementSlot.CurrentSkinGUID);
				text = text + "  Item on Targeted ItemPlacementSlot " + itemOnTargetedItemPlacementSlot.transform.name + " (Skins: " + (skinByGUID7?.DisplayName ?? "None") + ") :\n";
				foreach (KeyValuePair<ulong, float> stateValue6 in itemOnTargetedItemPlacementSlot.StateValues)
				{
					ItemState stateByGUID7 = itemStates.GetStateByGUID(stateValue6.Key);
					text += $"  - {stateByGUID7.DisplayName} : {stateValue6.Value}\n";
				}
			}
			text += Environment.NewLine;
		}
		Print(text);
	}

	private void ShowItemStateWithDefault(ItemObjectRoot item)
	{
		ItemStates itemStates = Settings.Get<ItemStates>();
		Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(item.CurrentSkinGUID);
		Print("Item: " + item.gameObject.name + " (" + (skinByGUID?.DisplayName ?? "No Skin") + ")\n");
		if (item.StateValues.Count > 0)
		{
			Print(" - Current States and their values - \n");
		}
		else
		{
			Print(" - Item does not have any Current Item States - \n");
		}
		foreach (KeyValuePair<ulong, float> stateValue in item.StateValues)
		{
			ItemState stateByGUID = itemStates.GetStateByGUID(stateValue.Key);
			Print($"  ~ {stateByGUID.DisplayName} : {stateValue.Value}\n");
		}
		if (item.DefaultStateValues.Count > 0)
		{
			Print("\n - Default States and their values - \n");
		}
		else
		{
			Print(" - Item does not have any Default Item States - \n");
		}
		foreach (ItemStateValue defaultStateValue in item.DefaultStateValues)
		{
			ItemState stateByGUID2 = itemStates.GetStateByGUID(defaultStateValue.State);
			Print($"  ~ {stateByGUID2.DisplayName} : {defaultStateValue.DefaultValue}\n");
		}
	}

	public void SHOWMANAGERLISTSCOUNT()
	{
		ItemManager instance = ItemManager.Instance;
		Print(" LOT MANAGER\n");
		Print($"\t- LOTS: {LotManager.Instance.Lots.Count}\n");
		Print(" ITEM MANAGER\n");
		Print($"\t- ALL ITEMS: {instance.AllItems.Count}\n");
		Print($"\t- UPDATE BROKEN ITEM FOR PUDDLES: {instance.UpdateBrokenItemsForPuddles.Count}\n");
		Print($"\t- UPDATE CONTEXT REQUIREMENT STATE EFFECT: {instance.UpdateContextRequirementStateEffectComponent.Count} \n");
		Print($"\t- UPDATE ITEM SIZE STATE EFFECT: {instance.UpdateItemsWithItemStateEffectBasedOnItemSize.Count} \n");
		Print($"\t- UPDATE TIMER STATE EFFECT: {instance.UpdateTimerStateEffectComponent.Count} \n");
		Print($"\t- UPDATE ITEM STATE ANIMATION: {instance.UpdateItemStateAnimations.Count} \n");
		Print($"\t- UPDATE ITEM STATE AUDIOS: {instance.UpdateItemStateAudioTimers.Count} \n");
		Print($"\t- UPDATE ITEM STATE LERP:  {instance.UpdateItemStateLerp.Count} \n");
		Print($"\t- ITEMS RENDERING AS WALLS: {instance.ItemsRenderingAsWalls.Count} \n");
		Print($"\t- ANIMATED ITEMS: {instance.AnimatedItems.Count} \n");
		Print($"\t- ANIMATION ITEMS: {instance.AnimationItems.Count} \n");
		Print($"\t- MIRRORS: {instance.Mirrors.Count} \n");
		Print($"\t- ROPES: {instance.RopeBetweenTwoItems.Count} \n");
		Print($"\t- ITEM WITH LOCATORS: {ItemLocatorManager.Instance.ItemsWithLocators.Count} \n");
		Print(" ZONE MANAGER\n");
		ZoneManager instance2 = ZoneManager.Instance;
		Print($"\t- ALL ZONES: {instance2.AllZones.Count} \n");
		Print($"\t- GLOBAL ZONES: {instance2.GlobalZones.Count} \n");
		Print(" SEGMENT MANAGER\n");
		SegmentManager instance3 = SegmentManager.Instance;
		Print($"\t- ALL SEGMENTS: {instance3.AllSegments.Count} \n");
		Print(" NODE MANAGER\n");
		NodeManager instance4 = NodeManager.Instance;
		Print($"\t- ALL NODES: {instance4.AllNodes.Count} \n");
		Print($"\t- NODES IN PLACEMENT: {instance4.NodesInPlacement.Count} \n");
		if (HouseholdManager.Instance.HasCurrentHousehold)
		{
			List<AssetLot> currentPlayerHouseholdLots = HouseholdManager.Instance.CurrentPlayerHouseholdLots;
			Print(" OWNED PER LOT\n");
			foreach (AssetLot item in currentPlayerHouseholdLots)
			{
				AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(item.GUID);
				Print($"\t- LOT {lotByGUID.GUID}: LOT ITEMS: {lotByGUID.LotItems.Count}\n");
				Print($"\t- LOT {lotByGUID.GUID}: ITEMS WITH USAGE: {lotByGUID.ItemsWithUsageLevel.Count}\n");
				Print($"\t- LOT {lotByGUID.GUID}: ITEMS WITH CHAIR SLOTS: {lotByGUID.ItemChairSlots.Count}\n");
				List<NodeObject> lotNodes = NodeManager.Instance.GetLotNodes(lotByGUID.GUID);
				Print($"\t- LOT {lotByGUID.GUID}: NODES: {lotNodes.Count}\n");
				List<SegmentObject> lotSegments = SegmentManager.Instance.GetLotSegments(lotByGUID.GUID);
				Print($"\t- LOT {lotByGUID.GUID}: SEGEMENTS: {lotSegments.Count}\n");
				List<ZoneObject> lotZones = ZoneManager.Instance.GetLotZones(lotByGUID.GUID);
				Print($"\t- LOT {lotByGUID.GUID}: ZONES: {lotZones.Count}\n");
			}
			Print(" FIRE MANAGER\n");
			if (FireManager.Instance.ItemsOnFirePerLot.Count > 0)
			{
				foreach (ulong key in FireManager.Instance.ItemsOnFirePerLot.Keys)
				{
					Print($"\t- LOT {key}: HAS ITEMS ON FIRE: {FireManager.Instance.ItemsOnFirePerLot[key].Count} \n");
				}
			}
			else
			{
				Print("\t- THE ITEM ON FIRE PER LOT DICTIONARY IS EMPTY \n");
			}
			if (FireManager.Instance.FireObjects.Count > 0)
			{
				foreach (ulong key2 in FireManager.Instance.FireObjects.Keys)
				{
					Print($"\t- LOTS {key2} HAS FIRE OBJECTS: {FireManager.Instance.FireObjects[key2].Count} \n");
				}
			}
			else
			{
				Print("\t- THE FIRE OBJECT DICTIONARY IS EMPTY \n");
			}
		}
		Print(" AUDIO MANAGER\n");
		int num = 0;
		foreach (ActiveAudioUnit activeAudioUnit in AudioManager.Instance.ActiveAudioUnits)
		{
			if ((bool)activeAudioUnit.RootBranch.AudioInstance && activeAudioUnit.Item != null)
			{
				num++;
			}
		}
		Print($"\t- ACTIVE AUDIO UNIT POSITION: {num}\n");
		Print(" PARTICLE MANAGER\n");
		num = 0;
		foreach (KeyValuePair<ParticleEffectTypes, List<ParticleEffectInstance>> allParticleEffect in ParticleManager.Instance.AllParticleEffects)
		{
			foreach (ParticleEffectInstance item2 in allParticleEffect.Value)
			{
				if (item2.ParticleEffect.IsPlaying && item2.ParentItem != null)
				{
					num++;
				}
			}
		}
		Print($"\n\t- ACTIVE PARTICLES UNIT POSITION: {num}");
	}

	public void ADDITEMTOINVENTORY()
	{
		if (ulong.TryParse(_arguments.Trim(), out var result))
		{
			if (Settings.Get<Items>().GetItemByGUID(result) == null)
			{
				PrintError("Invalid item");
				return;
			}
			InventoryManager.Instance.AddToInventory(result, 0uL);
			Print("Item successfully added!");
			return;
		}
		CatalogueItem[] allItems = Settings.Get<Items>().AllItems;
		foreach (CatalogueItem catalogueItem in allItems)
		{
			if (catalogueItem.DisplayName == _arguments.Trim())
			{
				InventoryManager.Instance.AddToInventory(catalogueItem.GUID, 0uL);
				Print("Item successfully added!");
				return;
			}
		}
		ErrorInvalidArgument();
	}

	public void PRINTINVENTORY()
	{
		if (HouseholdManager.Instance.CurrentHousehold == null)
		{
			return;
		}
		List<AssetLotDataItem> inventory = HouseholdManager.Instance.CurrentHousehold.Data.Inventory;
		string text = "";
		foreach (AssetLotDataItem item in inventory)
		{
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(item.CatalogueGUID);
			text += ((itemByGUID == null) ? (item.CatalogueGUID.ToString() ?? "") : (item.CatalogueGUID + " " + itemByGUID.DisplayName));
			text += "\n";
		}
		Print(text);
	}

	public void CLEARINVENTORY()
	{
		if (HouseholdManager.Instance.CurrentHousehold != null)
		{
			HouseholdManager.Instance.CurrentHousehold.Data.Inventory.Clear();
		}
	}

	public void SETALLITEMSTOMINSIZE()
	{
		foreach (ItemObjectRoot allItem in ItemManager.Instance.AllItems)
		{
			if (allItem.ResizableAxes.x)
			{
				allItem.CubeTransform.Size.x = allItem.MinSizes.x;
			}
			if (allItem.ResizableAxes.y)
			{
				allItem.CubeTransform.Size.y = allItem.MinSizes.y;
			}
			if (allItem.ResizableAxes.z)
			{
				allItem.CubeTransform.Size.z = allItem.MinSizes.z;
			}
			foreach (ItemCubeTransform child in allItem.GetChildren<ItemCubeTransform>())
			{
				ItemManager.Instance.DirtyCubeTransforms.AddUnique(child);
				ItemManager.Instance.DirtySizes.AddUnique(child);
			}
		}
	}

	public void SETALLITEMSTOBIGGERSIZE()
	{
		foreach (ItemObjectRoot allItem in ItemManager.Instance.AllItems)
		{
			if (allItem.ResizableAxes.x)
			{
				allItem.CubeTransform.Size.x = allItem.OriginalSize.x * 4f;
			}
			if (allItem.ResizableAxes.y)
			{
				allItem.CubeTransform.Size.y = allItem.OriginalSize.y * 4f;
			}
			if (allItem.ResizableAxes.z)
			{
				allItem.CubeTransform.Size.z = allItem.OriginalSize.z * 4f;
			}
			foreach (ItemCubeTransform child in allItem.GetChildren<ItemCubeTransform>())
			{
				ItemManager.Instance.DirtyCubeTransforms.AddUnique(child);
				ItemManager.Instance.DirtySizes.AddUnique(child);
			}
		}
	}

	public void SPAWNALLITEMS()
	{
		int result = 0;
		if (_arguments != "" && !int.TryParse(_arguments, out result))
		{
			UnityEngine.Debug.LogError("ARGUMENT MUST BE AN INDEX");
			return;
		}
		Items items = Settings.Get<Items>();
		ulong lotPlacedOnGUID = HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots[0];
		for (int i = result; i < items.AllItems.Length; i++)
		{
			CatalogueItem catalogueItem = items.AllItems[i];
			ulong prefab = catalogueItem.Prefab;
			Color[] colorsForObject = SwatchManager.Instance.GetColorsForObject(catalogueItem.SwatchGroup, catalogueItem.DefaultSwatch);
			ItemObjectRoot itemObjectRoot = ItemManager.Instance.SpawnItemFromPrefab(catalogueItem.GUID, prefab, 0uL, colorsForObject);
			itemObjectRoot.LotPlacedOnGUID = lotPlacedOnGUID;
			itemObjectRoot.InstanceID = InstanceIDManager.Get();
			itemObjectRoot.CubeTransform.LocalPosition = new Vector3(UnityEngine.Random.Range(0f, 75f), 0f, UnityEngine.Random.Range(0f, 75f));
		}
	}

	public void DEBUGLOCATORS()
	{
		Player player = PlayerManager.Instance.Players[0];
		ItemObjectRoot itemObjectRoot = player.ItemSelected;
		if ((object)itemObjectRoot == null)
		{
			itemObjectRoot = player.ItemInPlacement?.Item;
		}
		if (itemObjectRoot == null)
		{
			Print("Select an item");
			return;
		}
		ItemObjectLocator[] componentsInChildren = itemObjectRoot.GetComponentsInChildren<ItemObjectLocator>();
		foreach (ItemObjectLocator itemObjectLocator in componentsInChildren)
		{
			GizmosManager.Instance.DrawLineFromPointToVectorUp(itemObjectLocator.transform.position, 0.5f, Color.blue, 0.05f);
		}
	}

	public void MOVEITEMTOORIGIN()
	{
		Player player = PlayerManager.Instance.Players[0];
		ItemObjectRoot itemObjectRoot = player.ItemSelected;
		if ((object)itemObjectRoot == null)
		{
			itemObjectRoot = player.ItemInPlacement?.Item;
		}
		if (itemObjectRoot == null)
		{
			Print("Select an item");
			return;
		}
		itemObjectRoot.CubeTransform.LocalPosition = Vector3.zero;
		foreach (ItemCubeTransform child in itemObjectRoot.GetChildren<ItemCubeTransform>())
		{
			ItemManager.Instance.DirtyCubeTransforms.AddUnique(child);
		}
		PathfindingManager.Instance.DirtyObjectLists.AddDirty(itemObjectRoot);
		itemObjectRoot.PlacedOnTerrain = true;
	}

	public void SHOWITEMSLOTSSTATUS()
	{
		ItemObjectRoot itemSelected = PlayerManager.Instance.Players[0].ItemSelected;
		if (itemSelected == null)
		{
			Print("Select an item");
			return;
		}
		ItemSlots itemSlots = Settings.Get<ItemSlots>();
		foreach (ItemObjectSlot child in itemSelected.GetChildren<ItemObjectSlot>())
		{
			if (!child.gameObject.activeInHierarchy)
			{
				continue;
			}
			string text = "- " + child.gameObject.name;
			string slotDisplayName = itemSlots.GetSlotDisplayName(child.SlotType);
			if (slotDisplayName != "")
			{
				text = text + " (" + slotDisplayName + ")";
			}
			if (child.IsFlipped)
			{
				text += " (Flipped)";
			}
			foreach (AssetCharacter character in CharacterManager.Instance.Characters)
			{
				foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
				{
					if (item.ItemInstanceID == itemSelected.InstanceID && item.State == AssetCharacterDataInteractionState.Running)
					{
						if (item.UsedItem.IsSome(out var value) && value.ItemSlotGUID.Contains(child.GUID))
						{
							text = text + ", Used by " + character.Data.FullName;
						}
						if (item.TargetItem.IsSome(out value) && value.ItemSlotGUID.Contains(child.GUID))
						{
							text = text + ", Targeted by " + character.Data.FullName;
						}
					}
				}
			}
			Print(text + "\n");
		}
		foreach (AssetCharacter character2 in CharacterManager.Instance.Characters)
		{
			foreach (AssetCharacterDataInteraction item2 in character2.Data.CurrentInteractionsInQueue)
			{
				if (item2.ItemInstanceID == itemSelected.InstanceID && item2.State == AssetCharacterDataInteractionState.Running)
				{
					string text2 = "";
					if (item2.UsedItem.IsSome(out var value2) && value2.ItemSlotGUID.Count == 0)
					{
						text2 = text2 + ", Used by " + character2.Data.FullName;
					}
					if (item2.TargetItem.IsSome(out var value3) && value3.ItemSlotGUID.Count == 0)
					{
						text2 = text2 + ", Targeted by " + character2.Data.FullName;
					}
					Print(text2 + "\n");
				}
			}
		}
	}

	public void SHOWITEMLOTPLACED()
	{
		ItemObjectRoot itemObjectRoot = PlayerManager.Instance.Players[0].ItemSelected;
		if (itemObjectRoot == null)
		{
			itemObjectRoot = PlayerManager.Instance.Players[0].ItemInPlacement?.Item;
		}
		if (itemObjectRoot == null)
		{
			itemObjectRoot = PlayerManager.Instance.Players[0].ItemInResize?.Item;
		}
		if (itemObjectRoot == null)
		{
			itemObjectRoot = PlayerManager.Instance.Players[0].ItemInScale?.Item;
		}
		if (itemObjectRoot == null)
		{
			itemObjectRoot = PlayerManager.Instance.Players[0].ItemInRotation?.Item;
		}
		if (itemObjectRoot == null)
		{
			Print("Select an item");
			return;
		}
		string text = ((itemObjectRoot.LotPlacedOnGUID == TownManager.Instance.CurrentTown.TownLotGUID) ? $"TOWN: {TownManager.Instance.CurrentTownGUID}" : $"LOT: {itemObjectRoot.LotPlacedOnGUID}");
		Print("ITEM " + itemObjectRoot.name + " " + text);
	}

	public void DISABLEITEMFADERONSELECTEDITEM()
	{
		ItemObjectRoot itemSelected = PlayerManager.Instance.Players[0].ItemSelected;
		if (itemSelected == null)
		{
			Print("Select an item");
		}
		else
		{
			ItemFadingManager.Instance.ItemInstanceIDToIgnore.AddUnique(itemSelected.InstanceID);
		}
	}

	public void REENABLEITEMFADERONSELECTEDITEM()
	{
		ItemObjectRoot itemSelected = PlayerManager.Instance.Players[0].ItemSelected;
		if (itemSelected == null)
		{
			Print("Select an item");
		}
		else if (ItemFadingManager.Instance.ItemInstanceIDToIgnore.Contains(itemSelected.InstanceID))
		{
			ItemFadingManager.Instance.ItemInstanceIDToIgnore.Remove(itemSelected.InstanceID);
			Print("Item " + itemSelected.name + " is now not ignored by the Item Fader");
		}
	}

	public void UNSPOILALLITEMS()
	{
		Settings.Get<ItemStates>();
		if (HouseholdManager.Instance.HasCurrentHousehold)
		{
			foreach (AssetLot currentPlayerHouseholdLot in HouseholdManager.Instance.CurrentPlayerHouseholdLots)
			{
				if (currentPlayerHouseholdLot == null)
				{
					continue;
				}
				foreach (ItemObjectRoot lotItem in currentPlayerHouseholdLot.LotItems)
				{
					if (lotItem.StateValues.ContainsKey(4180428738438547940uL) && lotItem.StateValues[4180428738438547940uL] >= 1f)
					{
						ItemManager.Instance.ProcessUpdateStateEffectRule(lotItem, new ItemEffects
						{
							State = 4180428738438547940uL,
							Value = 0f,
							StateEffect = StateRuleEffect.SetValue
						});
					}
				}
			}
		}
		Print("UNSPOILING SPOILED FOOD :)");
	}

	public void REPAIRALLITEMS()
	{
		ItemStates itemStates = Settings.Get<ItemStates>();
		if (HouseholdManager.Instance.HasCurrentHousehold)
		{
			foreach (AssetLot currentPlayerHouseholdLot in HouseholdManager.Instance.CurrentPlayerHouseholdLots)
			{
				if (currentPlayerHouseholdLot == null)
				{
					continue;
				}
				foreach (ItemObjectRoot lotItem in currentPlayerHouseholdLot.LotItems)
				{
					if (lotItem.IsBroken)
					{
						ItemManager.Instance.ProcessUpdateStateEffectRule(lotItem, new ItemEffects
						{
							State = itemStates.ItemStateBroken,
							Value = 0f,
							StateEffect = StateRuleEffect.SetValue
						});
					}
				}
			}
		}
		Print("REPAIRING ALL ITEMS");
	}

	public void CLEANALLITEMS()
	{
		ItemStates itemStates = Settings.Get<ItemStates>();
		if (HouseholdManager.Instance.HasCurrentHousehold)
		{
			foreach (AssetLot currentPlayerHouseholdLot in HouseholdManager.Instance.CurrentPlayerHouseholdLots)
			{
				if (currentPlayerHouseholdLot == null)
				{
					continue;
				}
				foreach (ItemObjectRoot lotItem in currentPlayerHouseholdLot.LotItems)
				{
					if (lotItem.StateValues.ContainsKey(itemStates.ItemStateDirty) && lotItem.StateValues[itemStates.ItemStateDirty] >= 1f)
					{
						ItemManager.Instance.ProcessUpdateStateEffectRule(lotItem, new ItemEffects
						{
							State = 6060416079080746379uL,
							Value = 0f,
							StateEffect = StateRuleEffect.SetValue
						});
					}
				}
			}
		}
		Print("CLEANING ALL ITEMS");
	}

	public void SETMUSEUMDONATIONS()
	{
		if (_arguments.Length < 1)
		{
			PrintError("Argument error; Usage: SETMUSEUMDONATIONS [Number of donations]");
			return;
		}
		int result = 0;
		if (!int.TryParse(_arguments.ToLower(), out result))
		{
			PrintError("Argument error; Usage: SETMUSEUMDONATIONS [Number of donations]");
			return;
		}
		DonationsManager.Instance.CHEAT_DONATIONS = result;
		Print("Number of donations set to " + result);
	}

	public void RESETMUSEUMDONATIONS()
	{
		SavedGameManager.Instance.CurrentSavedGame.Data.MuseumDonationData.Clear();
		SavedGameManager.Instance.CurrentSavedGame.Data.MuseumRewardsClaimed.Clear();
		Print("Museum donations reset!");
	}

	public void REFRESHMANNEQUIN()
	{
		Player player = PlayerManager.Instance.Players[0];
		ItemObjectRoot itemObjectRoot = player.ItemSelected;
		if ((object)itemObjectRoot == null)
		{
			itemObjectRoot = player.ItemInPlacement?.Item;
		}
		if (itemObjectRoot == null)
		{
			Print("Select an item");
		}
		else
		{
			if (!itemObjectRoot.TryGetComponent<ItemObjectMannequin>(out var component))
			{
				return;
			}
			if (component.CurrentOutfitGUID == 0L)
			{
				(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetOutfit>();
				if (assetsOfType.Item2 > 0)
				{
					component.CurrentOutfitGUID = assetsOfType.Item1[0].GUID;
				}
			}
			ItemManager.Instance.DirtyMannequins.Add(component);
		}
	}

	public void SETOUTFITTOMANNEQUIN()
	{
		string arguments = _arguments;
		if (!ulong.TryParse(_arguments, out var result) && arguments == "")
		{
			PrintError("INPUT THE NAME OR GUID OF OUTFIT");
			return;
		}
		Player player = PlayerManager.Instance.Players[0];
		ItemObjectRoot itemObjectRoot = player.ItemSelected;
		if ((object)itemObjectRoot == null)
		{
			itemObjectRoot = player.ItemInPlacement?.Item;
		}
		if (itemObjectRoot == null)
		{
			Print("Select an item");
			return;
		}
		if (!itemObjectRoot.TryGetComponent<ItemObjectMannequin>(out var component))
		{
			PrintError("ITEM MUST BE A MANNEQUIN");
			return;
		}
		(AssetData[], int) assetsOfType = AssetManager.Instance.GetAssetsOfType<AssetOutfit>();
		AssetOutfit assetOutfit = null;
		for (int i = 0; i < assetsOfType.Item2; i++)
		{
			AssetOutfit assetOutfit2 = (AssetOutfit)assetsOfType.Item1[i];
			if (assetOutfit2.GUID == result || !(arguments.ToLower() != assetOutfit2.OutfitName.ToLower()))
			{
				assetOutfit = assetOutfit2;
				break;
			}
		}
		if (assetOutfit == null)
		{
			PrintError("NO OUTFIT FOUND WITH THAT NAME OR GUID");
			return;
		}
		component.CurrentOutfitGUID = assetOutfit.GUID;
		ItemManager.Instance.DirtyMannequins.Add(component);
		Print("MANNEQUIN UPDATE WITH OUTFIT " + assetOutfit.OutfitName);
	}

	public void SHOWCURRENTSKIN()
	{
		Player player = PlayerManager.Instance.Players[0];
		ItemObjectRoot itemObjectRoot = player.ItemSelected;
		if ((object)itemObjectRoot == null)
		{
			itemObjectRoot = player.ItemInPlacement?.Item;
		}
		if ((object)itemObjectRoot == null)
		{
			itemObjectRoot = ItemManager.Instance.ItemInEditionRoot;
		}
		if (itemObjectRoot == null)
		{
			Print("Select an item");
			return;
		}
		if (itemObjectRoot.CurrentSkinGUID == 0L)
		{
			Print(itemObjectRoot.name + " has no skin");
			return;
		}
		Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(itemObjectRoot.CurrentSkinGUID);
		if (skinByGUID != null)
		{
			Print($"{itemObjectRoot.name} with skin {itemObjectRoot.CurrentSkinGUID}: {skinByGUID.DisplayName}");
		}
		else
		{
			Print($"{itemObjectRoot.name} with skin {itemObjectRoot.CurrentSkinGUID}: [NULL SKIN]");
		}
	}

	public void REMOVESKIN()
	{
		Player player = PlayerManager.Instance.Players[0];
		ItemObjectRoot itemObjectRoot = player.ItemSelected;
		if ((object)itemObjectRoot == null)
		{
			itemObjectRoot = player.ItemInPlacement?.Item;
		}
		if ((object)itemObjectRoot == null)
		{
			itemObjectRoot = ItemManager.Instance.ItemInEditionRoot;
		}
		if (itemObjectRoot == null)
		{
			Print("SELECT AN ITEM");
		}
		else
		{
			if (itemObjectRoot.CurrentSkinGUID == 0L)
			{
				return;
			}
			itemObjectRoot.CurrentSkinGUID = 0uL;
			if (itemObjectRoot != null)
			{
				foreach (ItemMeshReference child in itemObjectRoot.GetChildren<ItemMeshReference>())
				{
					ItemManager.Instance.DirtyMaterials.AddUnique(child);
				}
			}
			Print($"{itemObjectRoot.name} REMOVE SKIN {itemObjectRoot.CurrentSkinGUID}");
		}
	}

	public void SETITEMTOGROUND()
	{
		Player player = PlayerManager.Instance.Players[0];
		ItemObjectRoot itemObjectRoot = player.ItemSelected;
		if ((object)itemObjectRoot == null)
		{
			itemObjectRoot = player.ItemInPlacement?.Item;
		}
		if ((object)itemObjectRoot == null)
		{
			itemObjectRoot = ItemManager.Instance.ItemInEditionRoot;
		}
		if (itemObjectRoot == null)
		{
			Print("Select an item");
		}
		else if (itemObjectRoot.ItemPlacedOn != null)
		{
			ItemObjectRoot itemPlacedOn = itemObjectRoot.ItemPlacedOn;
			itemObjectRoot.ItemPlacedOn.ItemsOnThis.Remove(itemObjectRoot);
			itemObjectRoot.ItemPlacedOn = null;
			itemObjectRoot.PlacedOnTerrain = true;
			PathfindingManager.Instance.DirtyObjectLists.AddDirty(itemObjectRoot);
			Print("Item " + itemObjectRoot.name + " detached from item " + itemPlacedOn.name + " and placed on ground.");
		}
	}

	public void CLEANUPDUPLICATEDITEMS()
	{
		List<ItemObjectRoot> allItems = ItemManager.Instance.AllItems;
		List<string> list = new List<string>();
		for (int i = 0; i < allItems.Count; i++)
		{
			ItemObjectRoot itemObjectRoot = allItems[i];
			if (itemObjectRoot == null || itemObjectRoot.CubeTransform == null)
			{
				continue;
			}
			float num = Vector3.Distance(LotManager.Instance.GetLotPosition(itemObjectRoot.LotPlacedOnGUID), itemObjectRoot.CubeTransform.LocalPosition);
			for (int j = i + 1; j < allItems.Count; j++)
			{
				ItemObjectRoot itemObjectRoot2 = allItems[j];
				if (!(itemObjectRoot2 == null) && !(itemObjectRoot2.CubeTransform == null) && itemObjectRoot.CatalogueGUID == itemObjectRoot2.CatalogueGUID && !(itemObjectRoot.CubeTransform.LocalPosition != itemObjectRoot2.CubeTransform.LocalPosition))
				{
					float num2 = Vector3.Distance(LotManager.Instance.GetLotPosition(itemObjectRoot2.LotPlacedOnGUID), itemObjectRoot2.CubeTransform.LocalPosition);
					list.Add(string.Format("Duplicated items found: {0} (ID: {1}) and {2} (ID: {3}) at position {4} on lot {5}. {6}", itemObjectRoot.name, itemObjectRoot.InstanceID, itemObjectRoot2.name, itemObjectRoot2.InstanceID, itemObjectRoot.CubeTransform.LocalPosition, itemObjectRoot.LotPlacedOnGUID, (num > num2) ? ("Item " + itemObjectRoot.name + " destroyed.") : ("Item " + itemObjectRoot2.name + " destroyed.")));
					if (num > num2)
					{
						ItemManager.Instance.DestroyItem(itemObjectRoot);
					}
					else
					{
						ItemManager.Instance.DestroyItem(itemObjectRoot2);
					}
				}
			}
		}
		if (list.Count == 0)
		{
			Print("No duplicated items found.");
		}
		else
		{
			Print($"Removed {list.Count} duplicated items:\n" + string.Join("\n", list));
		}
	}

	public void HIGHLIGHTDUPLICATEDITEM()
	{
		float result = 99999f;
		if (_arguments.Length > 0 && !float.TryParse(_arguments, out result))
		{
			PrintError("Argument error; Usage: HIGHLIGHTDUPPLICATEDITEM [Duration of gizmos]");
			return;
		}
		List<ItemObjectRoot> allItems = ItemManager.Instance.AllItems;
		int num = 0;
		for (int i = 0; i < allItems.Count; i++)
		{
			ItemObjectRoot itemObjectRoot = allItems[i];
			if (itemObjectRoot == null || itemObjectRoot.CubeTransform == null)
			{
				continue;
			}
			for (int j = i + 1; j < allItems.Count; j++)
			{
				ItemObjectRoot itemObjectRoot2 = allItems[j];
				if (!(itemObjectRoot2 == null) && !(itemObjectRoot2.CubeTransform == null) && itemObjectRoot.CatalogueGUID == itemObjectRoot2.CatalogueGUID && itemObjectRoot.CubeTransform.LocalPosition == itemObjectRoot2.CubeTransform.LocalPosition)
				{
					num++;
					Print($"Duplicated items found: {itemObjectRoot.name} at position {itemObjectRoot.CubeTransform.LocalPosition}.\n");
					UnityEngine.Debug.Log($"Duplicated items found: {itemObjectRoot.name} (ID: {itemObjectRoot.InstanceID}) and {itemObjectRoot2.name} (ID: {itemObjectRoot2.InstanceID}) at position {itemObjectRoot.CubeTransform.LocalPosition}\n");
					GizmosManager.Instance.DrawLineFromPointToVectorUp(itemObjectRoot.transform.position, result, Color.red);
				}
			}
		}
		Print($"Total duplicated items found: {num}\n");
	}

	public void FINDITEMINWRONGLOT()
	{
		float result = 99999f;
		if (_arguments.Length > 0 && !float.TryParse(_arguments, out result))
		{
			PrintError("Argument error; Usage: FINDITEMINWRONGLOT [Duration of gizmos]");
			return;
		}
		List<ItemObjectRoot> allItems = ItemManager.Instance.AllItems;
		List<ItemObjectRoot> list = new List<ItemObjectRoot>();
		foreach (ItemObjectRoot item in allItems)
		{
			if (!(item == null) && !(item.CubeTransform == null))
			{
				ulong lotFromPosition = LotManager.Instance.GetLotFromPosition(item.CubeTransform.LocalPosition);
				if (lotFromPosition != 0L && item.LotPlacedOnGUID != lotFromPosition)
				{
					GizmosManager.Instance.DrawLineFromPointToVectorUp(item.transform.position, result, Color.red);
					GizmosManager.Instance.DrawText(item.transform.position + Vector3.up, result, $"Item {item.name} (ID: {item.InstanceID})", Color.red);
					list.Add(item);
				}
			}
		}
		string text = "";
		if (list.Count == 0)
		{
			text = "No items found in the wrong lot.";
		}
		else
		{
			text = $"Found {list.Count} items in the wrong lot:\n";
			foreach (ItemObjectRoot item2 in list)
			{
				text += $"Item {item2.name} (ID: {item2.InstanceID}) is located at {item2.CubeTransform.LocalPosition} but is placed on lot {item2.LotPlacedOnGUID}.\n";
			}
		}
		Print(text);
		UnityEngine.Debug.Log(text);
	}

	public void SETITEMLOTGUID()
	{
		ulong result = TownManager.Instance.CurrentTown.TownLotGUID;
		if (_arguments.Length > 0 && !ulong.TryParse(_arguments, out result))
		{
			PrintError("Argument error; Usage: FINDITEMINWRONGLOT [Duration of gizmos]");
			return;
		}
		Player player = PlayerManager.Instance.Players[0];
		ItemObjectRoot itemObjectRoot = player.ItemSelected;
		if ((object)itemObjectRoot == null)
		{
			itemObjectRoot = player.ItemInPlacement?.Item;
		}
		if (itemObjectRoot == null)
		{
			Print("Select an item");
			return;
		}
		ulong lotPlacedOnGUID = itemObjectRoot.LotPlacedOnGUID;
		if (lotPlacedOnGUID == result)
		{
			Print($"Item {itemObjectRoot.name} (ID: {itemObjectRoot.InstanceID}) is already placed on lot {result}");
			return;
		}
		itemObjectRoot.LotPlacedOnGUID = result;
		Print($"Item {itemObjectRoot.name} (ID: {itemObjectRoot.InstanceID}) lot GUID changed from {lotPlacedOnGUID} to {result}");
	}

	public void SELECTITEMID()
	{
		if (!int.TryParse(_arguments.Trim(), out var result))
		{
			PrintError("Invalid InstanceID");
			return;
		}
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(result);
		if (itemByInstanceID == null)
		{
			PrintError("Item not found");
			return;
		}
		PlayerManager.Instance.Players[0].ItemSelected = itemByInstanceID;
		Print($"Item {itemByInstanceID.name} with InstanceID {itemByInstanceID.InstanceID} selected.");
	}

	public void DRAWGENERICLOCATORS()
	{
		Player player = PlayerManager.Instance.Players[0];
		ItemObjectRoot itemObjectRoot = player.ItemSelected;
		if ((object)itemObjectRoot == null)
		{
			itemObjectRoot = player.ItemInPlacement?.Item;
		}
		if (itemObjectRoot == null)
		{
			Print("Select an item");
			return;
		}
		if (!float.TryParse(_arguments.Trim(), out var result))
		{
			PrintError("Invalid distance argument (Usage: DRAWGENERICLOCATORS [Distance from item])");
			return;
		}
		List<ItemIDAndSlot> toReturn = new List<ItemIDAndSlot>();
		ItemSlotManager.Instance.FindValidGenericLocators(itemObjectRoot, result, 360f, null, raycastIgnoreAllItems: false, toReturn, drawGizmos: true);
	}

	public override void UpdateMessage(MessageProcessCheatCommand message)
	{
		_currentCommandID = message.CommandID;
		_currentPlayerIndex = message.PlayerIndex;
		string command = message.Command;
		List<(string name, string nameToUpper, string arguments)> commands = new List<(string, string, string)>();
		Cheats settings = Settings.Get<Cheats>();
		command = command.Trim();
		int num = command.IndexOf(' ');
		string text = ((num == -1) ? command : command.Substring(0, num));
		string text2 = text.ToUpper();
		string item = ((num == -1) ? "" : command.Substring(num + 1).Trim());
		if (!CheckIsAliasAndAddAliasCommands(text2))
		{
			commands.Add((text, text2, item));
		}
		foreach (var item4 in commands)
		{
			if (GetType().GetMethod(item4.nameToUpper) == null)
			{
				UI.Get<UIDeveloperTools>(_currentPlayerIndex).UICheatCommands.AddText(_currentCommandID, "Command \"" + item4.name + "\" does not exist.", CheatCommandTextStyle.Error);
				continue;
			}
			_arguments = item4.arguments;
			GetType().GetMethod(item4.nameToUpper).Invoke(this, null);
		}
		bool CheckIsAliasAndAddAliasCommands(string nameToUpper)
		{
			bool result = false;
			CheatCommandAlias[] aliases = settings.Aliases;
			foreach (CheatCommandAlias cheatCommandAlias in aliases)
			{
				if (cheatCommandAlias.Alias.ToUpper() == nameToUpper)
				{
					result = true;
					string[] array = cheatCommandAlias.Command.Split(';');
					for (int j = 0; j < array.Length; j++)
					{
						string text3 = array[j].Trim();
						int num2 = text3.IndexOf(' ');
						string text4 = ((num2 == -1) ? text3 : text3.Substring(0, num2));
						string item2 = text4.ToUpper();
						string item3 = ((num2 == -1) ? string.Empty : text3.Substring(num2 + 1));
						commands.Add((text4, item2, item3));
					}
					break;
				}
			}
			return result;
		}
	}

	public void ErrorInvalidArgument()
	{
		UI.Get<UIDeveloperTools>(_currentPlayerIndex).UICheatCommands.AddText(_currentCommandID, "Invalid command arguments.", CheatCommandTextStyle.Error);
	}

	public void Print(string results)
	{
		UI.Get<UIDeveloperTools>(_currentPlayerIndex).UICheatCommands.AddText(_currentCommandID, results, CheatCommandTextStyle.Results);
	}

	public void PrintError(string errorMessage)
	{
		UI.Get<UIDeveloperTools>(_currentPlayerIndex).UICheatCommands.AddText(_currentCommandID, errorMessage, CheatCommandTextStyle.Error);
	}

	public void PrintImage(Texture2D texture)
	{
		UI.Get<UIDeveloperTools>(_currentPlayerIndex).UICheatCommands.AddImage(_currentCommandID, texture);
	}

	[CommandCategory("CommandCategory_Money")]
	public void PIGGYBANK()
	{
		IncrementMoney(1000);
		Print("Transfering money... Success!");
	}

	[CommandCategory("CommandCategory_Money")]
	public void MAKEITRAIN()
	{
		IncrementMoney(10000);
		Print("Transfering gold... Success!");
	}

	[CommandCategory("CommandCategory_Money")]
	public void JACKPOT()
	{
		IncrementMoney(50000);
		Print("Transfering money... Success!");
	}

	[CommandCategory("CommandCategory_Money")]
	public void SETMONEY()
	{
		if (int.TryParse(_arguments.Trim(), out var result))
		{
			int money = MoneyManager.Instance.Money;
			IncrementMoney(result - money);
			Print("Success! You now have " + FormatService.GetMoney(MoneyManager.Instance.Money));
		}
		else
		{
			ErrorInvalidArgument();
		}
	}

	[CommandCategory("CommandCategory_Money")]
	public void PRINTMONEY()
	{
		if (int.TryParse(_arguments.Trim(), out var result))
		{
			IncrementMoney(result);
			Print("Printing money... Success!");
		}
		else
		{
			ErrorInvalidArgument();
		}
	}

	[CommandCategory("CommandCategory_Money")]
	public void PAYDAY()
	{
		int amount = 200;
		IncrementMoney(amount);
		Print("Transfering money... Success!");
	}

	[CommandCategory("CommandCategory_Money")]
	public void LOTTERY()
	{
		int amount = UnityEngine.Random.Range(1, 100) * 1000;
		IncrementMoney(amount);
		Print("Transfering money... Success!");
	}

	[CommandCategory("CommandCategory_Money")]
	private void IncrementMoney(int amount)
	{
		MoneyManager.Instance.ChangeMoney(amount, 0, "IncrementMoney", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Messages\\Cheats\\MoneyCheats.cs", 80);
	}

	[CommandCategory("CommandCategory_Money")]
	public void GENERATEBILL()
	{
		if (!Settings.Get<Bills>().EnableBills)
		{
			Print("Bills Settings are not enabled.");
			return;
		}
		foreach (AssetLot currentPlayerHouseholdLot in HouseholdManager.Instance.CurrentPlayerHouseholdLots)
		{
			if (currentPlayerHouseholdLot != null)
			{
				if (currentPlayerHouseholdLot.Data.Bills != null)
				{
					BillManager.Instance.InvoiceBill(currentPlayerHouseholdLot);
				}
				else
				{
					Print("Error! Lot Missing");
				}
			}
		}
		GENERATEMAIL();
		Print("Generated Bills to Valid Lots");
	}

	[CommandCategory("CommandCategory_Money")]
	public void CAUSEOUTAGE()
	{
		string text = _arguments.Trim();
		List<AssetLot> currentPlayerHouseholdLots = HouseholdManager.Instance.CurrentPlayerHouseholdLots;
		BillableElement[] billableElements = Settings.Get<Bills>().BillableElements;
		List<MasterStateData> masterStates = currentPlayerHouseholdLots[0].Data.MasterStates;
		BillableElement billableElement = null;
		bool flag = false;
		if (text != "")
		{
			BillableElement[] array = billableElements;
			foreach (BillableElement billableElement2 in array)
			{
				if (billableElement2.DisplayName.ToUpper() == text.ToUpper())
				{
					billableElement = billableElement2;
				}
			}
			if (billableElement == null)
			{
				ErrorInvalidArgument();
				return;
			}
			foreach (MasterStateData item in masterStates)
			{
				if (item.GUID == billableElement.GUID)
				{
					flag = true;
					item.HasCheatOutage = true;
					Print("Causing Outage to " + billableElement.DisplayName);
				}
			}
		}
		else
		{
			BillableElement[] array = billableElements;
			foreach (BillableElement billableElement3 in array)
			{
				foreach (MasterStateData item2 in masterStates)
				{
					if (item2.GUID == billableElement3.GUID && billableElement3.IsMasterState)
					{
						flag = true;
						item2.HasCheatOutage = true;
					}
				}
			}
			if (flag)
			{
				Print("Causing Outage to all Usages in the lot");
			}
		}
		if (!flag)
		{
			masterStates.Clear();
			if (billableElement != null)
			{
				BillManager.Instance.InitializeMasterStateToLot(currentPlayerHouseholdLots[0], billableElement);
				foreach (MasterStateData masterState in currentPlayerHouseholdLots[0].Data.MasterStates)
				{
					if (masterState.GUID == billableElement.GUID)
					{
						masterState.HasCheatOutage = true;
					}
				}
				Print("Causing Outage to " + billableElement.DisplayName);
			}
			else
			{
				BillManager.Instance.InitializeMasterStateToLot(currentPlayerHouseholdLots[0]);
				foreach (MasterStateData masterState2 in currentPlayerHouseholdLots[0].Data.MasterStates)
				{
					masterState2.HasCheatOutage = true;
				}
				Print("Causing Outage to all Usages in the lot");
			}
		}
		foreach (ItemObjectRoot item3 in currentPlayerHouseholdLots[0].ItemsWithUsageLevel)
		{
			ItemState[] states = Settings.Get<ItemStates>().States;
			foreach (ItemState itemState in states)
			{
				ItemManager.Instance.DirtyStates.AddUnique((item3, itemState.GUID, ItemStateEvent.OnEnter, 0f, false, true));
			}
		}
	}

	[CommandCategory("CommandCategory_Money")]
	public void FIXOUTAGE()
	{
		List<AssetLot> currentPlayerHouseholdLots = HouseholdManager.Instance.CurrentPlayerHouseholdLots;
		BillableElement[] billableElements = Settings.Get<Bills>().BillableElements;
		ItemState[] states = Settings.Get<ItemStates>().States;
		foreach (AssetLot item in currentPlayerHouseholdLots)
		{
			List<MasterStateData> masterStates = item.Data.MasterStates;
			foreach (AssetBillData bill in item.Data.Bills)
			{
				bill.WasPaid = true;
			}
			BillableElement[] array = billableElements;
			foreach (BillableElement billableElement in array)
			{
				foreach (MasterStateData item2 in masterStates)
				{
					if (item2.GUID == billableElement.GUID && billableElement.IsMasterState)
					{
						item2.HasCheatOutage = (item2.HasBillOutage = false);
					}
				}
			}
			Print("Fixing Outage of all Usages in the lot");
			foreach (ItemObjectRoot item3 in item.ItemsWithUsageLevel)
			{
				ItemState[] array2 = states;
				foreach (ItemState itemState in array2)
				{
					ItemManager.Instance.DirtyStates.AddUnique((item3, itemState.GUID, ItemStateEvent.OnEnter, 0f, false, true));
				}
			}
		}
	}

	[CommandCategory("CommandCategory_Money")]
	public void CLEARBILLS()
	{
		foreach (AssetLot currentPlayerHouseholdLot in HouseholdManager.Instance.CurrentPlayerHouseholdLots)
		{
			ClearLotBills(currentPlayerHouseholdLot);
		}
	}

	[CommandCategory("CommandCategory_Money")]
	public void CLEARSELECTEDCHARACTERSBILLS()
	{
		foreach (ulong item in PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID)
		{
			HouseholdManager.Instance.GetHouseholdOfCharacter(item);
			foreach (AssetLot currentPlayerHouseholdLot in HouseholdManager.Instance.CurrentPlayerHouseholdLots)
			{
				ClearLotBills(currentPlayerHouseholdLot);
			}
		}
	}

	private static void ClearLotBills(AssetLot lot)
	{
		lot.Data.Bills.Clear();
		List<MailboxLetterData> mailboxLetters = lot.Data.MailboxLetters;
		for (int num = mailboxLetters.Count - 1; num >= 0; num--)
		{
			if (MailboxManager.Instance.GetLetterByGUID(mailboxLetters[num].LetterGUID).DisplayFormat == LetterDisplayFormat.Bill)
			{
				mailboxLetters.Remove(mailboxLetters[num]);
			}
		}
	}

	[CommandCategory("CommandCategory_Money")]
	public void SHOWMASTERSTATES()
	{
		List<AssetLot> currentPlayerHouseholdLots = HouseholdManager.Instance.CurrentPlayerHouseholdLots;
		if (currentPlayerHouseholdLots[0].Data.MasterStates.Count == 0)
		{
			Print("No MasterStates found in the lot...\nRun CAUSEOUTAGE to add them to lot");
			return;
		}
		foreach (MasterStateData masterState in currentPlayerHouseholdLots[0].Data.MasterStates)
		{
			BillableElement billableElementByGUID = Settings.Get<Bills>().GetBillableElementByGUID(masterState.GUID);
			Print(" " + billableElementByGUID.DisplayName + ": \n" + $"\t- HasBillOutage = {masterState.HasBillOutage}\n" + $"\t- HasCheatOutage = {masterState.HasCheatOutage}\n");
		}
	}

	[CommandCategory("CommandCategory_Money")]
	public void TOGGLELOGMONEYCHANGES()
	{
		MoneyManager.LogMoneyChanges = !MoneyManager.LogMoneyChanges;
		if (MoneyManager.LogMoneyChanges)
		{
			Print("Money changes will now be logged in the console");
		}
		else
		{
			Print("Money changes will no longer be logged in the console");
		}
	}

	public void PRINTHOUSEHOLDFUNDS()
	{
		string text = "";
		foreach (AssetHousehold allHousehold in HouseholdManager.Instance.AllHouseholds)
		{
			text = text + allHousehold.Data.GetHouseholdName() + ": " + allHousehold.Data.Money + "\n";
		}
		Print(text);
	}

	public void PRINTBILL()
	{
		List<AssetLot> currentPlayerHouseholdLots = HouseholdManager.Instance.CurrentPlayerHouseholdLots;
		if (currentPlayerHouseholdLots.Count == 0)
		{
			PrintError("You must own at least one lot for this cheat to work");
			return;
		}
		Bills bills = Settings.Get<Bills>();
		foreach (AssetLot item in currentPlayerHouseholdLots)
		{
			AssetBillData mostRecentBillInLot = BillManager.Instance.GetMostRecentBillInLot(item);
			Print("For lot " + item.GUID + "\n");
			Print("Billable Element\tUsed\t\tProduced\t\tEvaluated\t\tTotal\n");
			foreach (AssetBillableElementValue billableElement in mostRecentBillInLot.BillableElements)
			{
				BillableElement billableElementByGUID = bills.GetBillableElementByGUID(billableElement.GUID);
				if (billableElementByGUID != null)
				{
					float num = billableElement.ValueUsed * billableElementByGUID.CostPerUnit + billableElement.ValueProduced * billableElementByGUID.CostPerUnit;
					string text = billableElementByGUID.DisplayName.PadLeft(16, ' ').Substring(0, 16);
					Print($"{text}\t\t{billableElement.ValueUsed:F2}\t\t{billableElement.ValueProduced:F2}\t\t{billableElement.EvaluatedValue:F2}\t\t{num:F2}\n");
				}
			}
		}
	}

	[CommandCategory("CommandCategory_Need")]
	public void RELIEFNEED()
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		if (_arguments.Length < 1)
		{
			PrintError("Argument error; Usage: RELIEFNEED [NeedName]");
			return;
		}
		string text = _arguments.ToLower();
		Need need = null;
		Need[] allNeeds = Settings.Get<Needs>().AllNeeds;
		foreach (Need need2 in allNeeds)
		{
			if (need2.DisplayName.ToLower() == text)
			{
				need = need2;
				break;
			}
		}
		if (need == null)
		{
			PrintError("There is no need named " + text + ".");
			return;
		}
		foreach (ulong item in selectedCharactersGUID)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			NeedManager.Instance.ChangeNeedByValue(need.GUID, character, NeedManager.Instance.GetNeedCap(need.GUID, character));
			Print("Need " + need.DisplayName + " was completely relieved.");
		}
	}

	[CommandCategory("CommandCategory_Need")]
	public void RELIEFALLNEEDS()
	{
		foreach (ulong item in PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			Need[] allNeeds = Settings.Get<Needs>().AllNeeds;
			foreach (Need need in allNeeds)
			{
				NeedManager.Instance.ForceReliefNeed(need.GUID, character);
				Print("Need " + need.DisplayName + " was completely relieved.");
			}
		}
	}

	[CommandCategory("CommandCategory_Need")]
	public void RELIEFALLNEEDSOFALLCHARACTERS()
	{
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			if (!assetCharacter.Data.IsDeadOrTakenAway && !assetCharacter.IsDummy)
			{
				Need[] allNeeds = Settings.Get<Needs>().AllNeeds;
				foreach (Need need in allNeeds)
				{
					NeedManager.Instance.ForceReliefNeed(need.GUID, assetCharacter);
				}
			}
		}
		Print("All needs of all characters were completely relieved.");
	}

	[CommandCategory("CommandCategory_Need")]
	public void CHANGENEED()
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		if (!_arguments.Contains(" "))
		{
			PrintError("Argument error; Usage: CHANGENEED [NeedName] [ChangeValue]");
			return;
		}
		string[] array = _arguments.Split(' ');
		if (array.Length < 2)
		{
			PrintError("Argument error; Usage: CHANGENEED [NeedName] [ChangeValue]");
			return;
		}
		string text = array[0].ToLower();
		float result = 0f;
		if (!float.TryParse(array[1], out result))
		{
			PrintError("Argument error; Usage: CHANGENEED [NeedName] [ChangeValue]");
			return;
		}
		Need need = null;
		Need[] allNeeds = Settings.Get<Needs>().AllNeeds;
		foreach (Need need2 in allNeeds)
		{
			if (need2.DisplayName.ToLower() == text)
			{
				need = need2;
				break;
			}
		}
		if (need == null)
		{
			PrintError("There is no need named " + text + ".");
			return;
		}
		foreach (ulong item in selectedCharactersGUID)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			NeedManager.Instance.ChangeNeedByValue(need.GUID, character, result);
			Print($"Need {need.DisplayName} was changed by {result}.");
		}
	}

	[CommandCategory("CommandCategory_Need")]
	public void SETNEED()
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		if (!_arguments.Contains(" "))
		{
			PrintError("Argument error; Usage: SETNEED [NeedName] [NeedValue]");
			return;
		}
		string[] array = _arguments.Split(' ');
		if (array.Length < 2)
		{
			PrintError("Argument error; Usage: SETNEED [NeedName] [NeedValue]");
			return;
		}
		string text = array[0].ToLower();
		float result = 0f;
		if (!float.TryParse(array[1], out result))
		{
			PrintError("Argument error; Usage: SETNEED [NeedName] [NeedValue]");
			return;
		}
		Need need = null;
		Need[] allNeeds = Settings.Get<Needs>().AllNeeds;
		foreach (Need need2 in allNeeds)
		{
			if (need2.DisplayName.ToLower() == text)
			{
				need = need2;
				break;
			}
		}
		if (need == null)
		{
			PrintError("There is no need named " + text + ".");
			return;
		}
		foreach (ulong item in selectedCharactersGUID)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			NeedManager.Instance.SetNeedToValue(need.GUID, character, result, force: true);
			Print($"Need {need.DisplayName} was set to {result}.");
		}
	}

	[CommandCategory("CommandCategory_Need")]
	public void SHOWNEEDS()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("");
		stringBuilder.AppendLine("");
		stringBuilder.AppendLine("Current Needs: ");
		Needs needs = Settings.Get<Needs>();
		foreach (AssetCharacterNeedSaveData needSaveDatum in character.Data.NeedSaveData)
		{
			Need needByGUID = needs.GetNeedByGUID(needSaveDatum.NeedGUID);
			if (needByGUID != null)
			{
				float needValue = NeedManager.Instance.GetNeedValue(needSaveDatum.NeedGUID, character);
				stringBuilder.AppendLine($"{needByGUID.DisplayName}: {needValue}");
			}
		}
		Print(stringBuilder.ToString());
	}

	[CommandCategory("CommandCategory_Need")]
	public void DECAYNEED()
	{
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		string[] array = _arguments.Split(' ');
		if (array.Length < 1)
		{
			PrintError("Argument error; Usage: DECAYNEED [NeedName] [Value](default 1))");
			return;
		}
		string text = array[0].ToLower();
		Need need = null;
		Need[] allNeeds = Settings.Get<Needs>().AllNeeds;
		foreach (Need need2 in allNeeds)
		{
			if (need2.DisplayName.ToLower() == text)
			{
				need = need2;
				break;
			}
		}
		if (need == null)
		{
			PrintError("There is no need named " + text + ".");
			return;
		}
		int result = -1;
		if (array.Length >= 2)
		{
			if (!int.TryParse(array[1], out result))
			{
				PrintError("Argument error; Usage: DECAYNEED [NeedName] [Value](default 1))");
				return;
			}
			result = -result;
		}
		foreach (ulong item in selectedCharactersGUID)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			float needValue = NeedManager.Instance.GetNeedValue(need.GUID, character);
			NeedManager.Instance.ChangeNeedByValue(need.GUID, character, result);
			float needValue2 = NeedManager.Instance.GetNeedValue(need.GUID, character);
			Print($"Need {need.DisplayName} was decayed from {needValue:F2} to {needValue2:F2}.");
		}
	}

	[CommandCategory("CommandCategory_NewspaperAndMailbox")]
	public void GENERATENEWSPAPER()
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			PrintError("Cannot generate a newspaper when not in a game.");
			return;
		}
		bool flag = _arguments.Length > 0;
		string text = _arguments.ToLower();
		int num = 0;
		Newspaper[] allNewspapers = Settings.Get<Newspapers>().AllNewspapers;
		foreach (Newspaper newspaper in allNewspapers)
		{
			if (!flag || newspaper.DisplayName.ToLower().Contains(text))
			{
				NewspaperManager.Instance.Generate(newspaper.GUID);
				num++;
			}
		}
		if (num == 0 && flag)
		{
			PrintError("Could not find any newspaper whose name contained [" + text + "]");
		}
		else
		{
			Print($"{num} newspaper issues were generated successfully.");
		}
	}

	[CommandCategory("CommandCategory_NewspaperAndMailbox")]
	public void DELETEALLNEWSPAPERISSUES()
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			PrintError("Cannot delete newspaper issues when not in a game.");
			return;
		}
		UI.Get<UIPrompt>().ShowYesNo("UIPrompt_Delete", "UIPrompt_DeleteNewspaperIssuesInSaveWarning", delegate
		{
			int num = ((SavedGameManager.Instance.CurrentSavedGame.Data.Newspapers != null) ? SavedGameManager.Instance.CurrentSavedGame.Data.Newspapers.Count : 0);
			SavedGameManager.Instance.CurrentSavedGame.Data.Newspapers.Clear();
			SavedGameManager.Instance.CurrentSavedGame.IsSaveDirty = true;
			Print($"{num} newspaper issues were deleted from the save game successfully.");
		}, defaultIsYes: true, null, 0uL, 0uL);
	}

	[CommandCategory("CommandCategory_NewspaperAndMailbox")]
	public void RESETMAILBOX()
	{
		int num = 0;
		foreach (AssetHousehold allHousehold in HouseholdManager.Instance.AllHouseholds)
		{
			foreach (ulong ownedLot in allHousehold.Data.OwnedLots)
			{
				AssetLot assetLot = (AssetLot)AssetManager.Instance.GetAsset(ownedLot);
				if (assetLot.Data.MailboxLetters.Count > 0)
				{
					Print($"Deleted: {assetLot.Data.MailboxLetters.Count} mails from household {allHousehold.Data.HouseholdName} lot {ownedLot}");
					assetLot.Data.MailboxLetters.Clear();
					assetLot.IsSaveDirty = true;
					num++;
				}
				if (assetLot.Data.Bills.Count > 0)
				{
					Print($"Deleted: {assetLot.Data.Bills.Count} mails from household {allHousehold.Data.HouseholdName} lot {ownedLot}");
					assetLot.Data.Bills.Clear();
					assetLot.IsSaveDirty = true;
					num++;
				}
			}
			foreach (ulong character in allHousehold.Data.Characters)
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(character);
				if (characterByGUID.Data.MailboxLetters.Count > 0)
				{
					Print($"Deleted: {characterByGUID.Data.MailboxLetters} mails from character {characterByGUID.Data.FullName}");
					characterByGUID.Data.MailboxLetters.Clear();
					characterByGUID.IsSaveDirty = true;
					num++;
				}
			}
		}
		if (num == 0)
		{
			Print("Nothing to delete.");
		}
		SavedGameManager.Instance.CurrentSavedGame.Data.IndexOfDayOnWhichLettersWereLastGenerated = -1;
		SavedGameManager.Instance.CurrentSavedGame.IsSaveDirty = true;
	}

	[CommandCategory("CommandCategory_NewspaperAndMailbox")]
	public void GENERATEMAIL()
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			PrintError("Cannot generate mail when not in a game.");
		}
		else
		{
			MailboxManager.Instance.Generate();
		}
	}

	[CommandCategory("CommandCategory_Occupation")]
	public void UPGRADEOCCUPATIONS()
	{
		string[] array = _arguments.Split(' ');
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		for (int i = 0; i < character.Data.Occupations.Count; i++)
		{
			OccupationsManager.Instance.GrantOccupationUpgradeToCharacter(character, i, array[0].ToLower() == "force");
		}
		Print("The selected character has unlocked an upgrade for their occupation(s).");
	}

	[CommandCategory("CommandCategory_Occupation")]
	public void RESETALLEXPERTISES()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		character.Data.OccupationExpertises.Clear();
		character.IsSaveDirty = true;
	}

	[CommandCategory("CommandCategory_Occupation")]
	public void ENDWORKDAY()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		if (character.Data.Occupations == null || character.Data.Occupations.Count == 0)
		{
			PrintError("Character has no occupation!");
			return;
		}
		for (int i = 0; i < character.Data.Occupations.Count; i++)
		{
			if (character.Data.Occupations[i].IsActive)
			{
				OccupationsManager.Instance.EndWorkDay(character, i);
			}
		}
	}

	public void LOWERGRADE()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		if (character.Data.Occupations == null || character.Data.Occupations.Count == 0)
		{
			PrintError("Character has no occupation!");
			return;
		}
		for (int i = 0; i < character.Data.Occupations.Count; i++)
		{
			if (character.Data.Occupations[i].IsActive)
			{
				OccupationsManager.Instance.DecreaseARandomGrade(character, i);
			}
		}
	}

	[CommandCategory("CommandCategory_Occupation")]
	public void PRINTNUMBEROFEXTRASFOREVERYOCCUPATION()
	{
		Occupations settingsOccupations = Settings.Get<Occupations>();
		string text = "";
		Occupation[] allOccupations = settingsOccupations.AllOccupations;
		foreach (Occupation occupation in allOccupations)
		{
			if (occupation.Type == SchoolJobTypes.School)
			{
				continue;
			}
			settingsOccupations.GetCompanyByGUID(occupation.Company);
			int num = 0;
			OccupationUnlockable[] allUnlockables = settingsOccupations.AllUnlockables;
			foreach (OccupationUnlockable occupationUnlockable in allUnlockables)
			{
				if (occupationUnlockable.Type == OccupationUnlockableTypes.Expertise)
				{
					continue;
				}
				if (occupationUnlockable.RequirementsForThisExtraToAppearInUpgradeMode == null || occupationUnlockable.RequirementsForThisExtraToAppearInUpgradeMode.Length == 0)
				{
					num++;
					continue;
				}
				bool flag = true;
				if (occupationUnlockable.RequirementsForThisExtraToAppearInUpgradeMode.Length == 0)
				{
					continue;
				}
				ContextRequirement[] requirementsForThisExtraToAppearInUpgradeMode = occupationUnlockable.RequirementsForThisExtraToAppearInUpgradeMode;
				foreach (ContextRequirement contextRequirement in requirementsForThisExtraToAppearInUpgradeMode)
				{
					bool flag2 = false;
					if (contextRequirement.Type == ContextRequirementType.OccupationHasCompanyTag)
					{
						flag2 = CheckOccupationHasCompanyTag(contextRequirement, occupation);
					}
					else if (contextRequirement.Type == ContextRequirementType.IsOccupation)
					{
						flag2 = CheckIsOccupation(contextRequirement, occupation);
					}
					else if (contextRequirement.Type == ContextRequirementType.IsOccupationFromCompany)
					{
						flag2 = CheckIsOccupationFromCompany(contextRequirement, occupation);
					}
					else if (contextRequirement.Type == ContextRequirementType.IsOccupationInDomain)
					{
						flag2 = CheckIsOccupationInDomain(contextRequirement, occupation);
					}
					else if (contextRequirement.Type == ContextRequirementType.RequirementsOneMustBeTrue)
					{
						bool flag3 = false;
						ContextRequirement[] multipleRequirements = contextRequirement.MultipleRequirements;
						for (int l = 0; l < multipleRequirements.Length; l++)
						{
							_ = multipleRequirements[l];
							bool flag4 = false;
							if ((contextRequirement.Type == ContextRequirementType.OccupationHasCompanyTag) ? CheckOccupationHasCompanyTag(contextRequirement, occupation) : ((contextRequirement.Type == ContextRequirementType.IsOccupation) ? CheckIsOccupation(contextRequirement, occupation) : ((contextRequirement.Type == ContextRequirementType.IsOccupationFromCompany) ? CheckIsOccupationFromCompany(contextRequirement, occupation) : (contextRequirement.Type != ContextRequirementType.IsOccupationInDomain || CheckIsOccupationInDomain(contextRequirement, occupation)))))
							{
								flag3 = true;
							}
						}
						if (flag3)
						{
							flag2 = true;
						}
					}
					else
					{
						flag2 = false;
					}
					if (!flag2)
					{
						flag = false;
					}
				}
				if (flag)
				{
					num++;
				}
			}
			text += $"{num}\t{occupation.DisplayName}\n";
		}
		Print(text);
		static bool CheckIsOccupation(ContextRequirement requirement, Occupation occupation2)
		{
			return requirement.Occupation == occupation2.GUID == requirement.MustBeTrue;
		}
		static bool CheckIsOccupationFromCompany(ContextRequirement requirement, Occupation occupation2)
		{
			return occupation2.Company == requirement.Company == requirement.MustBeTrue;
		}
		static bool CheckIsOccupationInDomain(ContextRequirement requirement, Occupation occupation2)
		{
			bool flag5 = false;
			if (occupation2.Domains == null)
			{
				return false;
			}
			UlongAndGuid[] domains = occupation2.Domains;
			for (int m = 0; m < domains.Length; m++)
			{
				if (domains[m] == requirement.Domain)
				{
					flag5 = true;
				}
			}
			return flag5 == requirement.MustBeTrue;
		}
		bool CheckOccupationHasCompanyTag(ContextRequirement requirement, Occupation occupation2)
		{
			bool flag5 = false;
			Company companyByGUID = settingsOccupations.GetCompanyByGUID(occupation2.Company);
			if (companyByGUID == null || companyByGUID.CompanyTags == null)
			{
				return false;
			}
			UlongAndGuid[] companyTags = companyByGUID.CompanyTags;
			for (int m = 0; m < companyTags.Length; m++)
			{
				if (companyTags[m] == requirement.CompanyTag)
				{
					flag5 = true;
				}
			}
			return flag5 == requirement.MustBeTrue;
		}
	}

	[CommandCategory("CommandCategory_Occupation")]
	public void PRINTALLPOSSIBLEEXTRASFOROCCUPATION()
	{
		string[] array = _arguments.Split(' ');
		if (array.Length < 1)
		{
			PrintError("Argument error; Usage: PRINTALLPOSSIBLEEXTRASFOROCCUPATION [OccupationName]");
			return;
		}
		string text = array[0].ToLower();
		Occupations settingsOccupations = Settings.Get<Occupations>();
		Occupation occupation = null;
		Occupation[] allOccupations = settingsOccupations.AllOccupations;
		foreach (Occupation occupation2 in allOccupations)
		{
			if (occupation2.DisplayName.ToLower() == text)
			{
				occupation = occupation2;
				break;
			}
		}
		if (occupation == null)
		{
			PrintError("Occupation does not exist");
			return;
		}
		Company company = settingsOccupations.GetCompanyByGUID(occupation.Company);
		string text2 = "Extras for occupation " + occupation.DisplayName + ": \n";
		int num = 0;
		int num2 = 0;
		OccupationUnlockable[] allUnlockables = settingsOccupations.AllUnlockables;
		foreach (OccupationUnlockable occupationUnlockable in allUnlockables)
		{
			if (occupationUnlockable.Type == OccupationUnlockableTypes.Expertise)
			{
				continue;
			}
			if (occupationUnlockable.RequirementsForThisExtraToAppearInUpgradeMode == null || occupationUnlockable.RequirementsForThisExtraToAppearInUpgradeMode.Length == 0)
			{
				text2 = text2 + "---- " + TranslationManager.Get("OccupationUnlockableName_" + occupationUnlockable.DisplayName) + "\n";
				text2 = text2 + TranslationManager.Get("OccupationUnlockableDescription_" + occupationUnlockable.DisplayName) + "\n";
				num++;
				continue;
			}
			bool flag = true;
			string text3 = "";
			ContextRequirement[] requirementsForThisExtraToAppearInUpgradeMode = occupationUnlockable.RequirementsForThisExtraToAppearInUpgradeMode;
			foreach (ContextRequirement contextRequirement in requirementsForThisExtraToAppearInUpgradeMode)
			{
				bool flag2 = false;
				string text4 = "";
				if (contextRequirement.Type == ContextRequirementType.OccupationHasCompanyTag)
				{
					(flag2, text4) = CheckOccupationHasCompanyTag(contextRequirement);
				}
				else if (contextRequirement.Type == ContextRequirementType.IsOccupation)
				{
					(flag2, text4) = CheckIsOccupation(contextRequirement);
				}
				else if (contextRequirement.Type == ContextRequirementType.IsOccupationFromCompany)
				{
					(flag2, text4) = CheckIsOccupationFromCompany(contextRequirement);
				}
				else if (contextRequirement.Type == ContextRequirementType.IsOccupationInDomain)
				{
					(flag2, text4) = CheckIsOccupationInDomain(contextRequirement);
				}
				else if (contextRequirement.Type == ContextRequirementType.RequirementsOneMustBeTrue)
				{
					bool flag3 = false;
					string text5 = "";
					ContextRequirement[] multipleRequirements = contextRequirement.MultipleRequirements;
					for (int k = 0; k < multipleRequirements.Length; k++)
					{
						_ = multipleRequirements[k];
						bool flag4 = false;
						string text6 = "";
						bool flag5 = true;
						if (contextRequirement.Type == ContextRequirementType.OccupationHasCompanyTag)
						{
							(flag4, text6) = CheckOccupationHasCompanyTag(contextRequirement);
						}
						else if (contextRequirement.Type == ContextRequirementType.IsOccupation)
						{
							(flag4, text6) = CheckIsOccupation(contextRequirement);
						}
						else if (contextRequirement.Type == ContextRequirementType.IsOccupationFromCompany)
						{
							(flag4, text6) = CheckIsOccupationFromCompany(contextRequirement);
						}
						else if (contextRequirement.Type == ContextRequirementType.IsOccupationInDomain)
						{
							(flag4, text6) = CheckIsOccupationInDomain(contextRequirement);
						}
						else
						{
							flag4 = true;
							text6 = $" ( requirement {contextRequirement.Type})";
							flag5 = false;
						}
						if (flag4)
						{
							flag3 = true;
							text5 += text6;
							if (flag5)
							{
								num2++;
							}
						}
					}
					if (flag3)
					{
						text4 += text5;
					}
				}
				else
				{
					flag2 = true;
					text4 += $" ( requirement {contextRequirement.Type})";
				}
				if (flag2)
				{
					text3 += text4;
					num++;
					continue;
				}
				flag = false;
				break;
			}
			if (flag)
			{
				text2 = text2 + "---- " + TranslationManager.Get("OccupationUnlockableName_" + occupationUnlockable.DisplayName) + "\n";
				text2 = text2 + TranslationManager.Get("OccupationUnlockableDescription_" + occupationUnlockable.DisplayName) + "\n";
				text2 = text2 + text3 + "\n";
			}
		}
		text2 = text2 + "COUNT FOR THIS SPECIFIC OCCUPATION OR COMPANY: " + num2 + "\n";
		text2 = text2 + "TOTAL COUNT: " + num + "\n";
		Print(text2);
		(bool isMet, string requirementText) CheckIsOccupation(ContextRequirement requirement)
		{
			string item = "";
			bool num3 = requirement.Occupation == occupation.GUID == requirement.MustBeTrue;
			if (num3)
			{
				item = " (from this specific occupation) ";
			}
			return (isMet: num3, requirementText: item);
		}
		(bool isMet, string requirementText) CheckIsOccupationFromCompany(ContextRequirement requirement)
		{
			string item = "";
			bool num3 = occupation.Company == requirement.Company == requirement.MustBeTrue;
			if (num3)
			{
				item = " (from company " + Settings.Get<Occupations>().GetCompanyByGUID(requirement.Company).DisplayName + ")";
			}
			return (isMet: num3, requirementText: item);
		}
		(bool isMet, string requirementText) CheckIsOccupationInDomain(ContextRequirement requirement)
		{
			bool flag6 = false;
			string item = "";
			UlongAndGuid[] domains = occupation.Domains;
			for (int l = 0; l < domains.Length; l++)
			{
				if (domains[l] == requirement.Domain)
				{
					flag6 = true;
				}
			}
			bool num3 = flag6 == requirement.MustBeTrue;
			if (num3)
			{
				item = " (from domain " + settingsOccupations.GetDomainByGUID(requirement.Domain).DisplayName + ") ";
			}
			return (isMet: num3, requirementText: item);
		}
		(bool isMet, string requirementText) CheckOccupationHasCompanyTag(ContextRequirement requirement)
		{
			string item = "";
			bool flag6 = false;
			UlongAndGuid[] companyTags = company.CompanyTags;
			for (int l = 0; l < companyTags.Length; l++)
			{
				if (companyTags[l] == requirement.CompanyTag)
				{
					flag6 = true;
				}
			}
			bool num3 = flag6 == requirement.MustBeTrue;
			if (num3)
			{
				item = " (from company tag " + Settings.Get<Occupations>().GetCompanyTagByGUID(requirement.CompanyTag).DisplayName + ") ";
			}
			return (isMet: num3, requirementText: item);
		}
	}

	[CommandCategory("CommandCategory_Occupation")]
	public void GAINEXPERTISE()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		string[] array = _arguments.Split(' ');
		if (array.Length < 1)
		{
			PrintError("No arguments given. (needed: expertise displayName)");
			return;
		}
		OccupationUnlockable[] allUnlockables = Settings.Get<Occupations>().AllUnlockables;
		foreach (OccupationUnlockable occupationUnlockable in allUnlockables)
		{
			if (occupationUnlockable.Type != OccupationUnlockableTypes.Expertise || array[0].ToLower() != occupationUnlockable.DisplayName.ToLower())
			{
				continue;
			}
			int level = 1;
			if (array.Length == 2)
			{
				try
				{
					level = int.Parse(array[1]);
				}
				catch (FormatException)
				{
					PrintError("Invalid syntax. Second argument should be the level number (int).");
					return;
				}
			}
			bool flag = false;
			foreach (AssetCharacterOccupationUnlockableData occupationExpertise in character.Data.OccupationExpertises)
			{
				if (occupationExpertise.OccupationUnlockable == occupationUnlockable.GUID)
				{
					flag = true;
					occupationExpertise.Level = level;
				}
			}
			if (!flag)
			{
				character.Data.OccupationExpertises.Add(new AssetCharacterOccupationUnlockableData
				{
					Level = level,
					OccupationUnlockable = occupationUnlockable.GUID,
					TimeAdded = ParaTime.TotalMinutes
				});
				character.IsSaveDirty = true;
			}
			return;
		}
		PrintError("No expertise found with this name.");
	}

	[CommandCategory("CommandCategory_Occupation")]
	public void UNENROLLFROMALLOCCUPATIONS()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		for (int i = 0; i < character.Data.Occupations.Count; i++)
		{
			OccupationsManager.Instance.UnenrollToOccupation(character, i);
		}
	}

	[CommandCategory("CommandCategory_Occupation")]
	public void CLEARALLOCCUPATIONS()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		for (int i = 0; i < character.Data.Occupations.Count; i++)
		{
			OccupationsManager.Instance.UnenrollToOccupation(character, i);
		}
		character.Data.Occupations.Clear();
	}

	[CommandCategory("CommandCategory_Occupation")]
	public void PRINTALLOCCUPATIONS()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		string text = "";
		Occupations occupations = Settings.Get<Occupations>();
		foreach (AssetCharacterOccupationData occupation in character.Data.Occupations)
		{
			Occupation occupationByGUID = occupations.GetOccupationByGUID(occupation.Occupation);
			text = text + (occupation.IsActive ? "ACTIVE " : "PAST ") + occupationByGUID.GUID + " " + ((occupationByGUID == null) ? "Unknown" : occupationByGUID.DisplayName) + " Rank " + occupation.Level + "\n";
		}
		Print(text);
	}

	[CommandCategory("CommandCategory_Occupation")]
	public void ADDSTRIKETOOCCUPATIONS()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		for (int i = 0; i < character.Data.Occupations.Count; i++)
		{
			OccupationsManager.Instance.IncrementNumberOfStrikes(character, i);
		}
	}

	[CommandCategory("CommandCategory_Occupation")]
	public void CLEARSTRIKES()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		foreach (AssetCharacterOccupationData occupation in AssetManager.Instance.GetCharacter(selectedCharacterGUID).Data.Occupations)
		{
			occupation.TimestampsOfStrikes.Clear();
		}
	}

	[CommandCategory("CommandCategory_Occupation")]
	public void PRINTLOTSANDCOMPANY()
	{
		AssetTown currentTown = TownManager.Instance.CurrentTown;
		(AssetData[], int) assetsOfTypeInPackage = AssetManager.Instance.GetAssetsOfTypeInPackage<AssetLot>(currentTown.GUID);
		Occupations occupations = Settings.Get<Occupations>();
		for (int i = 0; i < assetsOfTypeInPackage.Item2; i++)
		{
			AssetLot assetLot = (AssetLot)assetsOfTypeInPackage.Item1[i];
			string text = "";
			if (assetLot.Data.Companies != null)
			{
				ulong[] companies = assetLot.Data.Companies;
				foreach (ulong guid in companies)
				{
					Company companyByGUID = occupations.GetCompanyByGUID(guid);
					text += ((companyByGUID == null) ? "" : (companyByGUID.DisplayName + " "));
				}
			}
			Print(assetLot.GUID + " " + text);
		}
	}

	[CommandCategory("CommandCategory_Occupation")]
	public void ADDVACATIONDAY()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		foreach (AssetCharacterOccupationData occupation in AssetManager.Instance.GetCharacter(selectedCharacterGUID).Data.Occupations)
		{
			if (occupation.IsActive)
			{
				occupation.NumberOfVacationDaysAvailable++;
			}
		}
	}

	[CommandCategory("CommandCategory_Occupation")]
	public void PRINTEXTRASVALUES()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		int num = 0;
		string text = "";
		foreach (AssetCharacterOccupationData occupation in character.Data.Occupations)
		{
			string displayName = Settings.Get<Occupations>().GetOccupationByGUID(occupation.Occupation).DisplayName;
			text = text + "Index " + num + ": " + displayName + "\n";
			foreach (AssetCharacterOccupationUnlockableData extra in occupation.Extras)
			{
				string displayName2 = Settings.Get<Occupations>().GetOccupationUnlockableByGUID(extra.OccupationUnlockable).DisplayName;
				text = text + displayName2 + ": " + extra.Value + "\n";
			}
			num++;
		}
		Print(text);
	}

	[CommandCategory("CommandCategory_Occupation")]
	public void ASSIGNCOMPANYTOLOT()
	{
		string[] array = _arguments.Split(' ');
		if (array.Length < 2)
		{
			PrintError("Need 2 arguments: company display name and lot GUID");
			return;
		}
		if (!ulong.TryParse(array[1], out var result))
		{
			PrintError("Lot GUID should be a ulong");
			return;
		}
		Occupations occupations = Settings.Get<Occupations>();
		bool flag = false;
		Company[] allCompanies = occupations.AllCompanies;
		foreach (Company company in allCompanies)
		{
			if (!(company.DisplayName.ToLower() == array[0].ToLower()))
			{
				continue;
			}
			flag = true;
			AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(result);
			if (lotByGUID == null)
			{
				PrintError("Lot not found!");
				return;
			}
			if (lotByGUID.Data.Companies == null || !Enumerable.Contains(lotByGUID.Data.Companies, company.GUID))
			{
				List<ulong> list = ((lotByGUID.Data.Companies == null) ? new List<ulong>() : lotByGUID.Data.Companies.ToList());
				list.Add(company.GUID);
				lotByGUID.Data.Companies = list.ToArray();
				lotByGUID.IsSaveDirty = true;
				Print("Company added to lot data");
			}
			else
			{
				Print("Company already in lot data");
			}
			break;
		}
		if (!flag)
		{
			PrintError("Company not found!");
		}
	}

	[CommandCategory("CommandCategory_Paramaker")]
	public void SETSLIDER()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.Players[_currentPlayerIndex].GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		string errorMessage = "Invalid syntax. Try: SetSlider TheSliderName 0.5";
		string[] array = _arguments.Split(' ');
		if (array.Length < 2)
		{
			PrintError(errorMessage);
			return;
		}
		string text = array[0];
		if (!float.TryParse(array[1], out var result))
		{
			PrintError(errorMessage);
			return;
		}
		bool flag = false;
		DeformationSlider deformationSliderByName = CharacterDeformationSliderManager.Instance.GetDeformationSliderByName(text);
		if (deformationSliderByName != null)
		{
			flag = CharacterDeformationSliderManager.Instance.SetCharacterSlider(character, deformationSliderByName.GUID, result);
		}
		if (flag)
		{
			character.IsSaveDirty = true;
			Print("Slider " + text + " now set to " + result);
		}
		else
		{
			PrintError("Could not find slider with name " + text);
		}
	}

	public void GETSLIDERS()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.Players[_currentPlayerIndex].GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		List<(string, float)> list = new List<(string, float)>();
		DeformationSlider[] sliders = CharacterDeformationSliderManager.Instance.DeformationSliders.Sliders;
		foreach (DeformationSlider deformationSlider in sliders)
		{
			SaveDataCharacterSlider characterSlider = CharacterDeformationSliderManager.Instance.GetCharacterSlider(character, deformationSlider.GUID);
			if (characterSlider != null)
			{
				list.Add((deformationSlider.DisplayName, characterSlider.SliderValue));
			}
		}
		list.Sort(((string, float) a, (string, float) b) => a.Item1.CompareTo(b.Item1));
		foreach (var item3 in list)
		{
			string item = item3.Item1;
			float item2 = item3.Item2;
			Print(item + ": " + item2);
		}
	}

	[CommandCategory("CommandCategory_Pathfinding")]
	public void DEBUGITEMNAVMESH()
	{
		CharacterLocomotion locomotionSettings = Settings.Get<CharacterLocomotion>();
		Player player = PlayerManager.Instance.Players[0];
		if (player.ItemSelected == null)
		{
			Print("Select an item");
			return;
		}
		ItemObjectRoot itemSelected = player.ItemSelected;
		PathfindingManager instance = PathfindingManager.Instance;
		Settings.Get<ItemStates>();
		Print("Selected item : " + itemSelected.gameObject.name + "\n");
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = instance.ItemAffectNavMeshSurfaces(itemSelected, locomotionSettings, stringBuilder);
		Print($"AffectNavmesh:{flag}\n");
		Print("\tReason :" + stringBuilder.ToString() + "\n");
	}

	[CommandCategory("CommandCategory_Pathfinding")]
	public void REBUILDNAVMESH()
	{
		PathfindingManager.Instance.ClearAll();
	}

	[CommandCategory("CommandCategory_Pathfinding")]
	public void WARPCHARACTER()
	{
		if (_arguments.Length == 0)
		{
			PrintError("Required position to warp character to. Format: 0,0,0");
			return;
		}
		string[] array = _arguments.Split(',');
		if (array.Length != 3)
		{
			PrintError("Required position to warp character to. Format: 0,0,0");
			return;
		}
		float result = 0f;
		float result2 = 0f;
		float result3 = 0f;
		if (!float.TryParse(array[0], out result))
		{
			PrintError("Required position to warp character to. Format: 0,0,0");
			return;
		}
		if (!float.TryParse(array[1], out result2))
		{
			PrintError("Required position to warp character to. Format: 0,0,0");
			return;
		}
		if (!float.TryParse(array[2], out result3))
		{
			PrintError("Required position to warp character to. Format: 0,0,0");
			return;
		}
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		Print($"Warping {character.Data.FullName} to {result},{result2},{result3}");
		character.Data.Position = new Vector3(result, result2, result3);
		PathfindingManager.Instance.Unstuck(character);
	}

	[CommandCategory("CommandCategory_Pathfinding")]
	public void GENERATEPATHFINDINGCACHE()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		TownWaypointManager.Instance.RegeneratePathfindingCache();
		stopwatch.Stop();
		Print($"Pathfinding cache generated in {stopwatch.ElapsedMilliseconds} ms");
	}

	[CommandCategory("CommandCategory_Pathfinding")]
	public void SETSELECTIONPATHFINDINGDIRTY()
	{
		Player player = PlayerManager.Instance.Players[0];
		if (player.ItemSelected == null)
		{
			Print("Select an item");
			return;
		}
		bool flag = false;
		ItemObjectRoot itemSelected = player.ItemSelected;
		if (itemSelected.TryGetComponent<ItemObjectDoor>(out var component))
		{
			flag = true;
			component.UpdateDoorNavmeshLink(debugLog: true);
			Print("Updating Door on item " + itemSelected.gameObject.name + ".");
		}
		ItemObjectNavMeshLink[] componentsInChildren = itemSelected.GetComponentsInChildren<ItemObjectNavMeshLink>();
		if (componentsInChildren.Length != 0)
		{
			flag = true;
			ItemObjectNavMeshLink[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].UpdateLink(debugLog: true);
			}
			Print("Updating NavMeshLink on item " + itemSelected.gameObject.name + ".");
		}
		if (!flag)
		{
			PrintError("No NavMeshLink or Door component found on item " + itemSelected.gameObject.name + ".");
		}
	}

	[CommandCategory("CommandCategory_Pathfinding")]
	public void CHARLOTEAI()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			PrintError("Select a character");
			return;
		}
		float result = 99999f;
		if (_arguments.Length > 0 && !float.TryParse(_arguments, out result))
		{
			PrintError("Argument error; Usage: HIGHLIGHTDUPPLICATEDITEM [Duration of gizmos]");
			return;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		List<ulong> feetLocators = new List<ulong>();
		Settings.Get<Interactions>();
		Actions actions = Settings.Get<Actions>();
		Dictionary<ulong, List<ActionUnit>> actionsPerItemFinderRule = new Dictionary<ulong, List<ActionUnit>>();
		ActionUnit[] allActions = actions.AllActions;
		foreach (ActionUnit action in allActions)
		{
			AddFeetLocators(action, feetLocators);
			AddSingleActionsWithItemFinderRule(action, actionsPerItemFinderRule);
		}
		ItemLocators itemLocators = Settings.Get<ItemLocators>();
		foreach (ulong item in feetLocators)
		{
			itemLocators.GetTagByGUID(item);
		}
		NavMeshPath navMeshPath = new NavMeshPath();
		foreach (ItemObjectRoot allItem in ItemManager.Instance.AllItems)
		{
			ItemObjectLocator[] componentsInChildren = allItem.GetComponentsInChildren<ItemObjectLocator>();
			if (componentsInChildren.Length == 0)
			{
				continue;
			}
			componentsInChildren = (from l in componentsInChildren
				where l.gameObject.activeInHierarchy
				where feetLocators.Contains(l.Tag)
				select l).ToArray();
			bool flag = false;
			ItemObjectLocator[] array = componentsInChildren;
			foreach (ItemObjectLocator itemObjectLocator in array)
			{
				if (PathfindingManager.Instance.IsItemPathableToPosition(allItem, itemObjectLocator.transform.position, checkItemOnItem: true))
				{
					NavMesh.CalculatePath(character.Data.Position, itemObjectLocator.transform.position, -1, navMeshPath);
					if (navMeshPath.status == NavMeshPathStatus.PathComplete)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				UnityEngine.Debug.Log("Item: " + allItem.gameObject.name + " has at least one pathfindable locator.");
				GizmosManager.Instance.DrawLineFromPointToVectorUp(allItem.transform.position, result, Color.green);
				continue;
			}
			UnityEngine.Debug.Log("Item: " + allItem.gameObject.name + " has NO pathfindable locators.", allItem);
			GizmosManager.Instance.DrawLineFromPointToVectorUp(allItem.transform.position, result, Color.red);
			array = componentsInChildren;
			foreach (ItemObjectLocator itemObjectLocator2 in array)
			{
				GizmosManager.Instance.DrawLine(allItem.transform.position, itemObjectLocator2.transform.position, result, Color.red, 0.025f);
			}
		}
		stopwatch.Stop();
		Print($"Charlote AI pathfinding debug completed in {stopwatch.ElapsedMilliseconds} ms");
	}

	private List<ActionUnit> GetActions(int instanceID, Dictionary<ulong, List<ActionUnit>> actionsPerItemFinderRule)
	{
		List<ActionUnit> list = new List<ActionUnit>();
		foreach (KeyValuePair<ulong, List<ActionUnit>> item in actionsPerItemFinderRule)
		{
			if (!ItemFinderRuleManager.Instance.ItemMatchAnyItemFinderSubrules(instanceID, item.Key))
			{
				continue;
			}
			foreach (ActionUnit item2 in item.Value)
			{
				list.Add(item2);
			}
		}
		return list;
	}

	private void AddSingleActionsWithItemFinderRule(ActionUnit action, Dictionary<ulong, List<ActionUnit>> actionsPerItemFinderRule, int depthRemaining = 10)
	{
		if (depthRemaining <= 0)
		{
			return;
		}
		Actions actions = Settings.Get<Actions>();
		switch (action.Type)
		{
		case ActionUnitType.Single:
			if (action.ItemFinderRule != 0)
			{
				if (!actionsPerItemFinderRule.ContainsKey(action.ItemFinderRule))
				{
					actionsPerItemFinderRule[action.ItemFinderRule] = new List<ActionUnit>();
				}
				actionsPerItemFinderRule[action.ItemFinderRule].Add(action);
			}
			break;
		case ActionUnitType.Sequence:
		{
			ActionUnitBackpack[] items = action.Items;
			foreach (ActionUnitBackpack actionUnitBackpack in items)
			{
				ActionUnit actionByGUID = actions.GetActionByGUID(actionUnitBackpack.ActionUnit);
				AddSingleActionsWithItemFinderRule(actionByGUID, actionsPerItemFinderRule, depthRemaining - 1);
			}
			break;
		}
		}
	}

	private void AddFeetLocators(ActionUnit action, List<ulong> feetLocators, int depthRemaining = 10)
	{
		if (depthRemaining <= 0)
		{
			return;
		}
		Actions actions = Settings.Get<Actions>();
		switch (action.Type)
		{
		case ActionUnitType.Single:
			feetLocators.AddUnique(action.ItemLocatorToMoveTo);
			if (action.ExtraItemLocatorToLocomotionTo != null)
			{
				UlongAndGuid[] extraItemLocatorToLocomotionTo = action.ExtraItemLocatorToLocomotionTo;
				foreach (UlongAndGuid ulongAndGuid in extraItemLocatorToLocomotionTo)
				{
					feetLocators.AddUnique(ulongAndGuid);
				}
			}
			break;
		case ActionUnitType.Sequence:
		{
			ActionUnitBackpack[] items = action.Items;
			foreach (ActionUnitBackpack actionUnitBackpack in items)
			{
				ActionUnit actionByGUID = actions.GetActionByGUID(actionUnitBackpack.ActionUnit);
				AddFeetLocators(actionByGUID, feetLocators, depthRemaining - 1);
			}
			break;
		}
		}
	}

	[CommandCategory("CommandCategory_Pathfinding")]
	public void SHOWPATHLINKLISTCOUNT()
	{
		int num = PathfindingManager.Instance.NavMeshLinkList.Count();
		Print($"PathLinkList contains {num} links.");
	}

	[CommandCategory("CommandCategory_Pathfinding")]
	public void SHOWPATHLINKLISTLINKS()
	{
		PathLinkList navMeshLinkList = PathfindingManager.Instance.NavMeshLinkList;
		Print($"PathLinkList contains {navMeshLinkList.Count()} links:");
		foreach (PathLink item in navMeshLinkList.GetEnumerator())
		{
			GizmosManager.Instance.DrawNavmeshLink(item.Link, 5f, Color.cyan);
		}
	}

	[CommandCategory("CommandCategory_Pathfinding")]
	public void SHOWRANDOMPOSITIONINLOTSFORCHARACTER()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			PrintError("Select a character");
			return;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		if (currentHousehold == null)
		{
			PrintError("No current household");
			return;
		}
		List<ulong> visitedLots = SavedGameManager.Instance.VisitedLots;
		if (currentHousehold.Data.OwnedLots.Count == 0 && visitedLots.Count == 0)
		{
			PrintError("Household has no owned lot or lot not visited");
			return;
		}
		List<ulong> list = new List<ulong>();
		list.AddRange(visitedLots);
		list.AddRange(currentHousehold.Data.OwnedLots);
		if (character.Data.OnLotPerimeterZone != null && !list.Contains(character.Data.OnLotPerimeterZone.RealLotGUID))
		{
			list.Add(character.Data.OnLotPerimeterZone.RealLotGUID);
		}
		foreach (ulong item in list)
		{
			AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(item);
			if (lotByGUID != null)
			{
				PathfindingManager.Instance.FindRandomPositionInLot(character, lotByGUID, PathfindingManager.FindRandomPositionValidPositions.GizmosDrawFaillingTest | PathfindingManager.FindRandomPositionValidPositions.AllButReturnNoneAndGizmosDraw | PathfindingManager.FindRandomPositionValidPositions.InsideLotZonesGetRandomInZone);
			}
		}
	}

	[CommandCategory("CommandCategory_Pathfinding")]
	public void SHOWRANDOMPOSITIONINLOTS()
	{
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		if (currentHousehold == null)
		{
			PrintError("No current household");
			return;
		}
		List<ulong> visitedLots = SavedGameManager.Instance.VisitedLots;
		if (currentHousehold.Data.OwnedLots.Count == 0 && visitedLots.Count == 0)
		{
			PrintError("Household has no owned lot or lot not visited");
			return;
		}
		List<ulong> list = new List<ulong>();
		list.AddRange(visitedLots);
		list.AddRange(currentHousehold.Data.OwnedLots);
		foreach (ulong item in list)
		{
			AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(item);
			if (lotByGUID != null)
			{
				PathfindingManager.Instance.FindRandomPositionInLot(lotByGUID, PathfindingManager.FindRandomPositionValidPositions.AllButReturnNoneAndGizmosDraw);
			}
		}
	}

	[CommandCategory("CommandCategory_Performance")]
	public void FPS()
	{
		Print("FPS: " + Mathf.RoundToInt(1f / Time.unscaledDeltaTime));
	}

	[CommandCategory("CommandCategory_Performance")]
	public void SHADOWDISTANCE()
	{
		UniversalRenderPipelineAsset universalRenderPipelineAsset = (UniversalRenderPipelineAsset)GraphicsSettings.renderPipelineAsset;
		Print("Shadow distance: " + universalRenderPipelineAsset.shadowDistance);
	}

	[CommandCategory("CommandCategory_Performance")]
	public void RESOLUTION()
	{
		Print("Screen resolution: " + Screen.width + "x" + Screen.height + " (" + (Screen.fullScreen ? "FullScreen" : "Windowed") + ")");
	}

	[CommandCategory("CommandCategory_Performance")]
	public void SETRESOLUTION()
	{
		if (_arguments.Contains("x"))
		{
			string[] array = _arguments.Split('x');
			if (array.Length >= 2 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2))
			{
				Screen.SetResolution(result, result2, Screen.fullScreen);
				Print("New resolution distance: " + result + "x" + result2);
			}
			else
			{
				Error();
			}
		}
		else
		{
			Error();
		}
		void Error()
		{
			PrintError("Enter a valid resolution in this format: 1920x1080");
		}
	}

	[CommandCategory("CommandCategory_Performance")]
	public void CAPFPS()
	{
		if (int.TryParse(_arguments.Trim(), out var result))
		{
			Application.targetFrameRate = result;
			if (result == 0)
			{
				Print("Uncapped FPS");
			}
			else
			{
				Print("FPS capped to " + result);
			}
		}
		else
		{
			ErrorInvalidArgument();
		}
	}

	[CommandCategory("CommandCategory_Performance")]
	public void WINDOWED()
	{
		Screen.fullScreenMode = FullScreenMode.Windowed;
		Print("Now Windowed");
	}

	[CommandCategory("CommandCategory_Performance")]
	public void FULLSCREEN()
	{
		Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
		Print("Now fullscreen");
	}

	[CommandCategory("CommandCategory_Performance")]
	public void VSYNC()
	{
		if (int.TryParse(_arguments.Trim(), out var result))
		{
			QualitySettings.vSyncCount = result;
			Print("NB of VSYNC passes set to : " + result);
		}
		else
		{
			Print("NB of VSYNC passes: " + QualitySettings.vSyncCount);
		}
	}

	[CommandCategory("CommandCategory_Performance")]
	public void BENCHMARKFPS()
	{
		Print("Benchmarking framerate for 15 seconds. Hold tight...");
		BenchmarkerService.instance.RunBenchmark(BenchmarkReturn);
	}

	private void BenchmarkReturn(float fps)
	{
		Print("Average FPS in the past 15 seconds: " + fps);
	}

	[CommandCategory("CommandCategory_Performance")]
	public void STARTTOWNBENCHMARKSTORYBOARD()
	{
		Print("Storyboard started.");
		StoryboardManager.Instance.Play(Settings.Get<Performance>().TownBenchmarkStoryboard);
		StoryboardManager.Instance.BenchmarkingDataPerCameraElement = new List<StoryboardBenchmarkingData>();
		UI.Get<UIDeveloperTools>(_currentPlayerIndex).Hide();
	}

	[CommandCategory("CommandCategory_Performance")]
	public void COLLECTGC()
	{
		GC.Collect();
	}

	[CommandCategory("CommandCategory_Performance")]
	public void UNLOADUNUSEDASSETS()
	{
		Resources.UnloadUnusedAssets();
	}

	public void STARTMATERIALPROFILING()
	{
		MaterialCreationUtils.MaterialProfiler = new CodeProfiler();
	}

	public void STOPMATERIALPROFILING()
	{
		MaterialCreationUtils.MaterialProfiler?.PrintAll();
		MaterialCreationUtils.MaterialProfiler = null;
	}

	[CommandCategory("CommandCategory_Character")]
	public void LEVELUPPERSONALITY()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(_currentPlayerIndex).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		PersonalityManager.Instance.MarkCharacterReadyToLevelUp(character);
		Print($"The character's personality level is now {character.Data.PersonalityLevelPlayerCanCurrentlyLevelTo}");
	}

	[CommandCategory("CommandCategory_Character")]
	public void SHOWPERSONALITYTRAITS()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(_currentPlayerIndex).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		Personalities personalities = Settings.Get<Personalities>();
		foreach (PersonalityTraitSaveData personalityTrait in character.Data.Personality.PersonalityTraits)
		{
			PersonalityTrait personalityTraitByGUID = personalities.GetPersonalityTraitByGUID(personalityTrait.PersonalityTrait);
			Print(personalityTraitByGUID.DisplayName + " [" + personalityTrait.Points + "] \n");
			if (personalityTrait.Evolutions != null && personalityTrait.Evolutions.Length != 0)
			{
				UlongAndGuid[] evolutions = personalityTrait.Evolutions;
				foreach (UlongAndGuid ulongAndGuid in evolutions)
				{
					Print(personalities.GetPersonalityTraitByGUID(ulongAndGuid).DisplayName + "\n");
				}
			}
		}
	}

	[CommandCategory("CommandCategory_Character")]
	public void RESETPERSONALITY()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(_currentPlayerIndex).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		character.Data.Personality.PersonalityTraits.Clear();
		character.Data.PersonalityExperiencePoints = 0;
		character.Data.PersonalityLevel = 1;
		character.Data.PersonalityLevelPlayerCanCurrentlyLevelTo = 1;
	}

	[CommandCategory("CommandCategory_Player")]
	public void PLAYERSTATES()
	{
		foreach (Player player in PlayerManager.Instance.Players)
		{
			Print("Player " + player.PlayerIndex + ": " + player.State);
		}
	}

	[CommandCategory("CommandCategory_Player")]
	public void CAMERADEBUG()
	{
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(0);
		Print("Mouse delta: " + hybridPlayer.MouseDelta.ToString("F4") + "\n");
		Print("MousePosNormalized: " + hybridPlayer.MousePosNormalized.ToString("F2") + "\n");
	}

	public void CURRENTLAYERS()
	{
		foreach (KeyValuePair<ulong, (int, int, int)> lotLayer in PlayerManager.Instance.Players[0].LotLayers)
		{
			Print("Lot " + lotLayer.Key + " current:" + lotLayer.Value.Item1 + " min:" + lotLayer.Value.Item2 + " max:" + lotLayer.Value.Item3);
		}
	}

	[CommandCategory("CommandCategory_Pregnancy")]
	public void MAKEBABIES()
	{
		Pregnancy pregnancy = Settings.Get<Pregnancy>();
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		if (selectedCharactersGUID.Count != 2)
		{
			PrintError("Select 2 characters to make babies or select 1 character and use cheat GETPREGNANT ");
			return;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharactersGUID[0]);
		AssetCharacter character2 = AssetManager.Instance.GetCharacter(selectedCharactersGUID[1]);
		AssetCharacter assetCharacter;
		AssetCharacter assetCharacter2;
		if (PersonalityManager.Instance.CharacterHasTrait(character, pregnancy.CanGetPregnant) && PersonalityManager.Instance.CharacterHasTrait(character2, pregnancy.CanGetOthersPregnant))
		{
			assetCharacter = character;
			assetCharacter2 = character2;
		}
		else
		{
			if (!PersonalityManager.Instance.CharacterHasTrait(character2, pregnancy.CanGetPregnant) || !PersonalityManager.Instance.CharacterHasTrait(character, pregnancy.CanGetOthersPregnant))
			{
				PrintError("Select a character that can get pregnant and a character that can get others pregnant.");
				return;
			}
			assetCharacter = character2;
			assetCharacter2 = character;
		}
		if (assetCharacter.Data.Pregnancy.IsPregnant)
		{
			PrintError("The selected character is already pregnant.");
			return;
		}
		string[] array = _arguments.Trim().Split(' ');
		int forcedNumberOfBabies = -1;
		int forcedNumberOfTrueTwins = -1;
		if (array.Length != 0)
		{
			if (!int.TryParse(array[0], out var result) || result < 1 || result > 3)
			{
				PrintError("First argument should be the desired number of babies (from 1 to 3)");
				return;
			}
			forcedNumberOfBabies = result;
			if (result > 1 && array.Length > 1)
			{
				if ((!int.TryParse(array[1], out var result2) || result2 != 0) && result2 != 2 && result2 != 3)
				{
					PrintError("Second argument should be the desired number of true twins (0 or 2 for twins, 0, 2 or 3 for triplets)");
					return;
				}
				forcedNumberOfTrueTwins = result2;
			}
		}
		PregnancyManager.Instance.AttemptToGetCharacterPregnant(assetCharacter.GUID, assetCharacter2.GUID, fromCheat: true, forcedNumberOfBabies, forcedNumberOfTrueTwins);
		Print("The character is now pregnant.");
	}

	[CommandCategory("CommandCategory_Pregnancy")]
	public void GETPREGNANT()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		if (character == null)
		{
			PrintError("Select a character first.");
			return;
		}
		if (!PersonalityManager.Instance.CharacterHasTrait(character, Settings.Get<Pregnancy>().CanGetPregnant))
		{
			PrintError("The selected character cannot get pregnant.");
			return;
		}
		if (character.Data.Pregnancy.IsPregnant)
		{
			PrintError("The selected character is already pregnant.");
			return;
		}
		string[] array = _arguments.Trim().Split(' ');
		int forcedNumberOfBabies = -1;
		int forcedNumberOfTrueTwins = -1;
		if (array.Length != 0)
		{
			if (!int.TryParse(array[0], out var result) || result < 1 || result > 3)
			{
				PrintError("First argument should be the desired number of babies (from 1 to 3)");
				return;
			}
			forcedNumberOfBabies = result;
			if (result > 1 && array.Length > 1)
			{
				if ((!int.TryParse(array[1], out var result2) || result2 != 0) && result2 != 2 && result2 != 3)
				{
					PrintError("Second argument should be the desired number of true twins (0 or 2 for twins, 0, 2 or 3 for triplets)");
					return;
				}
				forcedNumberOfTrueTwins = result2;
			}
		}
		PregnancyManager.Instance.AttemptToGetCharacterPregnant(selectedCharacterGUID, selectedCharacterGUID, fromCheat: true, forcedNumberOfBabies, forcedNumberOfTrueTwins);
		Print("The character is now pregnant.");
	}

	[CommandCategory("CommandCategory_Pregnancy")]
	public void GIVEBIRTH()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		if (character == null)
		{
			Print("Select a character");
			return;
		}
		if (character.Data.Pregnancy.ImpregnatingCharacterGUID == 0L)
		{
			character.Data.Pregnancy.ImpregnatingCharacterGUID = selectedCharacterGUID;
		}
		PregnancyManager.Instance.GiveBirth(selectedCharacterGUID, force: true);
		Print("The baby was delivered.");
	}

	[CommandCategory("CommandCategory_Pregnancy")]
	public void PREGNANTSTATUS()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.Players[0].GetSelectedCharacterGUID();
		if (selectedCharacterGUID == 0L)
		{
			PrintError("NO CHARACTER SELECTED");
			return;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(selectedCharacterGUID);
		if (!characterByGUID.Data.Pregnancy.IsPregnant)
		{
			Print("CHARACTER IS NOT PREGNANT");
			return;
		}
		Pregnancy pregnancy = Settings.Get<Pregnancy>();
		float num = StorytellerManager.Instance.CurrentStoryteller.PregnancyTrimesterDuration * 3f;
		float num2 = 1f - characterByGUID.Data.Pregnancy.TimeLeftInMinutes / num;
		int num3 = Mathf.RoundToInt(num2 * (float)pregnancy.UpdateCharacterVisualStepsCount);
		Print($"CHARACTER PREGNACY PROGRESS {num2 * (float)pregnancy.UpdateCharacterVisualStepsCount} -> {num3}\n TIME LEFT: {characterByGUID.Data.Pregnancy.TimeLeftInMinutes}");
	}

	[CommandCategory("CommandCategory_Save")]
	public void SAVE()
	{
		SystemManager.Instance.RegisterMessage(new MessageSaveGame
		{
			Force = true
		});
		Print("Game saved successfully.");
	}

	[CommandCategory("CommandCategory_Save")]
	public void ZIPSAVEFILE()
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			PrintError("Must be in a saved game to do that");
		}
		string text = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\\" + SavedGameManager.Instance.CurrentSavedGame.FileName + ".zip";
		ZipFile.CreateFromDirectory(SavedGameManager.Instance.CurrentSavedGame.FilePath, text);
		Print("Success. Be sure to have saved your game before doing that cheat. Zip file saved at: " + text);
	}

	[CommandCategory("CommandCategory_Save")]
	public void RAGEQUIT()
	{
		SystemManager.Instance.RegisterMessage(new MessageQuitApplication());
	}

	[CommandCategory("CommandCategory_Save")]
	public void QUITTOMAINMENU()
	{
		SystemManager.Instance.RegisterMessage(new MessageUnloadGame());
		Print("To the main menu!");
	}

	[CommandCategory("CommandCategory_Save")]
	public void OVERRIDETOWNSAVEDGAME()
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame || !SavedGameManager.Instance.CurrentSavedGame.IsTown)
		{
			PrintError("Must be in the town save game to do that");
			return;
		}
		Needs needs = Settings.Get<Needs>();
		NewGame newGame = Settings.Get<NewGame>();
		AssetSavedGameData data = SavedGameManager.Instance.CurrentSavedGame.Data;
		Stats data2 = SavedGameManager.Instance.CurrentSavedGame.AssetSavedGameStats.Data;
		SavedGameManager.Instance.CurrentSavedGame.DoNotAutoSave = false;
		MailboxManager.Instance.ResetMailboxes();
		data.Newspapers.Clear();
		data.CalendarEvents.Clear();
		data.IndexOfDayOnWhichLettersWereLastGenerated = -1;
		data.CurrentHouseholdGUID = 0uL;
		data.TotalMinutes = newGame.StartingTime;
		data.LastTotalMinutes = newGame.StartingTime;
		data.SocialGroupData = new SocialGroupData();
		data.DayOfLastStoryCardGiven = -1;
		data.NPCInitiativeCooldown = 0f;
		data2.SecondsPlayedCharacterBuild = 0f;
		data2.SecondsPlayedCharacterCreator = 0f;
		data2.SecondsPlayedCharacterLive = 0f;
		data2.SecondsPlayedTotal = 0f;
		List<AssetCharacter> characters = CharacterManager.Instance.Characters;
		for (int i = 0; i < characters.Count; i++)
		{
			AssetCharacter assetCharacter = characters[i];
			if (!assetCharacter.IsDummy)
			{
				assetCharacter.Data.MemoryLogSaveData.Clear();
				assetCharacter.Data.Age = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(assetCharacter).StartAge;
				assetCharacter.Data.CurrentInteractionsInQueue.Clear();
				assetCharacter.Data.StatusEffectSaveData.Clear();
				assetCharacter.Data.IsAtDaycare = false;
				assetCharacter.Data.AnimationContainerCarryingCharacter = null;
				assetCharacter.Data.AnimationContainerCarryingItem = null;
				assetCharacter.Data.AnimationContainerEmotion = null;
				assetCharacter.Data.AnimationContainerNotTiedToAnAction = null;
				assetCharacter.Data.TimeCreated = newGame.StartingTime;
				OccupationsManager.Instance.ResetOccupationData(assetCharacter);
				CharacterManager.Instance.ResetTownAutonomy(assetCharacter);
				SaveDataCharacterOutfit currentOutfit = OutfitManager.Instance.GetCurrentOutfit(assetCharacter);
				ulong firstOutfitOfType = OutfitManager.Instance.GetFirstOutfitOfType(assetCharacter, currentOutfit.OutfitLifeStage, newGame.OutfitTypeToChangeEveryoneIntoWhenConvertingSave);
				OutfitManager.Instance.ChangeCurrentOutfit(assetCharacter, firstOutfitOfType);
				Need[] allNeeds = needs.AllNeeds;
				foreach (Need need in allNeeds)
				{
					NeedManager.Instance.ForceReliefNeed(need.GUID, assetCharacter);
				}
				assetCharacter.TriggerSave();
			}
		}
		foreach (AssetHousehold allHousehold in HouseholdManager.Instance.AllHouseholds)
		{
			allHousehold.Data.WasSavedOnce = false;
			allHousehold.Data.WasPlayedOnce = false;
			allHousehold.Data.BoughtLotOnce = false;
			allHousehold.Data.Collectibles.Clear();
			allHousehold.Data.Inventory.Clear();
			allHousehold.Data.StoryCards.Clear();
			Stats data3 = allHousehold.Stats.Data;
			data3.SecondsPlayedCharacterBuild = 0f;
			data3.SecondsPlayedCharacterCreator = 0f;
			data3.SecondsPlayedCharacterLive = 0f;
			data3.SecondsPlayedTotal = 0f;
			allHousehold.IsSaveDirty = true;
		}
		AssetTown currentTown = TownManager.Instance.CurrentTown;
		if (currentTown.ProxyPremadeLotGUID == 0L)
		{
			LotManager.Instance.SaveLotAsPremade(currentTown.TownLotGUID, "ParalivesTownLot", 0, createThumbnail: false);
		}
		else
		{
			LotManager.Instance.OverridePremadeLot(currentTown.ProxyPremadeLotGUID, currentTown.TownLotGUID, createThumbnail: false);
		}
		currentTown.TriggerSave();
		AssetManager.Instance.WriteMetaFile(currentTown);
		AssetManager.Instance.DeleteAsset(currentTown.TownLotGUID);
		GameSavingManager.Instance.CreateRequest(fromAutoSave: false, isCopyingSaveAsDefaultTown: true);
		List<AssetSegmentDataZone> zones = AssetManager.Instance.GetAssetOfTypeInPackage<AssetLotPerimeters>(TownManager.Instance.CurrentTownGUID).Data.Zones;
		for (int k = 0; k < zones.Count; k++)
		{
			AssetSegmentDataLotSegmentZone lotData = zones[k].LotData;
			if (lotData.IsUsingProxyPremadeLot && AssetManager.Instance.GetAsset(lotData.LotGUID) is AssetLot asset)
			{
				AssetManager.Instance.DeleteAsset(asset);
			}
		}
	}

	[CommandCategory("CommandCategory_Save")]
	public void OVERRIDETOWNSAVEDGAMEANDDELETECURRENTHOUSEHOLD()
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame || !SavedGameManager.Instance.CurrentSavedGame.IsTown)
		{
			PrintError("Must be in the town save game to do that");
			return;
		}
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		if (currentHousehold != null)
		{
			for (int num = currentHousehold.Data.Characters.Count - 1; num >= 0; num--)
			{
				CharacterManager.Instance.DeleteCharacter(0, currentHousehold.Data.Characters[num]);
			}
			HouseholdManager.Instance.UnregisterHousehold(currentHousehold);
			currentHousehold.Unload();
			AssetManager.Instance.DeleteAsset(currentHousehold);
		}
		OVERRIDETOWNSAVEDGAME();
	}

	public void CREATEPROXYPREMADESOFALLLOTS()
	{
		List<AssetSegmentDataZone> zones = AssetManager.Instance.GetAssetOfTypeInPackage<AssetLotPerimeters>(TownManager.Instance.CurrentTownGUID).Data.Zones;
		for (int i = 0; i < zones.Count; i++)
		{
			AssetSegmentDataLotSegmentZone lotData = zones[i].LotData;
			if (AssetManager.Instance.GetAsset(lotData.LotGUID) is AssetLot assetLot)
			{
				if ((AssetLot)AssetManager.Instance.GetAsset(assetLot.PremadeLoadedGUID) == null)
				{
					LotManager.Instance.SaveLotAsPremade(lotData.LotGUID, lotData.LotGUID + " Premade", 0, createThumbnail: false);
				}
				else
				{
					LotManager.Instance.OverridePremadeLot(assetLot.PremadeLoadedGUID, lotData.LotGUID, createThumbnail: false);
				}
				AssetManager.Instance.DeleteAsset(assetLot);
			}
		}
		TownManager.Instance.CurrentTown.LotPerimeters.IsSaveDirty = true;
	}

	public void RESETTOWNLOTTOPROXYLOT()
	{
		AssetTown currentTown = TownManager.Instance.CurrentTown;
		if (currentTown.IsUsingProxyPremadeLot)
		{
			PrintError("Town is already using a proxy lot");
			return;
		}
		LotManager.Instance.BulldozeLot(currentTown.TownLotGUID, 0, doNotShowPrompt: true, doNotClearUndoStack: false, doNotGiveMoney: true, fromPlayer: true);
		currentTown.IsUsingProxyPremadeLot = true;
		AssetManager.Instance.DeleteAsset(currentTown.TownLotGUID);
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(currentTown.ProxyPremadeLotGUID);
		lotByGUID.IsProxyLot = true;
		GameLoadingManager.Instance.CreateRequest(lotByGUID, fromVisit: false);
	}

	public void MANUALAUTOSAVE()
	{
		GameSavingManager.Instance.CreateRequest(fromAutoSave: true, isCopyingSaveAsDefaultTown: false);
		SavedGameManager.Instance.AutoSaveTimer = 0f;
	}

	public void PRINTSAVENAME()
	{
		Print("Current save name: " + SavedGameManager.Instance.CurrentSavedGame.FileNameNoExtension);
	}

	[CommandCategory("CommandCategory_ScrollingEnvironment")]
	public void SCROLLINGENVIRONMENTSTART()
	{
		ScrollingEnvironmentManager.Instance.StartScrollingEnvironment();
	}

	[CommandCategory("CommandCategory_ScrollingEnvironment")]
	public void SCROLLINGENVIRONMENTPAUSE()
	{
		ScrollingEnvironmentManager.Instance.PauseScrollingEnvironment();
	}

	[CommandCategory("CommandCategory_ScrollingEnvironment")]
	public void SCROLLINGENVIRONMENTDESTROYANDCLEAR()
	{
		ScrollingEnvironmentManager.Instance.DestroyAndClearAll();
	}

	[CommandCategory("CommandCategory_ScrollingEnvironment")]
	public void RICH()
	{
		ScrollingEnvironment scrollingEnvironment = Settings.Get<ScrollingEnvironment>();
		ScrollingEnvironmentManager.Instance.StartScrollingEnvironment();
		ScrollingEnvironmentManager.Instance.PrefillSpawningObjectsPool();
		ScrollingEnvironmentManager.Instance.FullySpawn(scrollingEnvironment.ScrollingEnvironmentSquences[0], scrollingEnvironment.IntroScrollStart);
		UnityEngine.Random.InitState(42);
		UnityEngine.Debug.Break();
	}

	[CommandCategory("CommandCategory_Character")]
	public void SHOWSKILLS()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(_currentPlayerIndex).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		string text = "Skills of the selected character\n";
		Skill[] allSkills = Settings.Get<Skills>().AllSkills;
		foreach (Skill skill in allSkills)
		{
			int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(character, skill.GUID);
			int num = Mathf.RoundToInt(SkillManager.Instance.GetCharacterExperienceInCurrentLevel(character, skill.GUID));
			int num2 = Mathf.RoundToInt(SkillManager.Instance.GetExperienceNeededToLevelUp(characterSkillLevel));
			int num3 = Mathf.RoundToInt(100f * ((float)num / (float)num2));
			text += $"{skill.DisplayName}: {characterSkillLevel}  -  {num} / {num2} ({num3}%)\n";
		}
		Print(text);
	}

	[CommandCategory("CommandCategory_Character")]
	public void SETSKILLLEVEL()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(_currentPlayerIndex).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		string[] array = _arguments.Split(' ');
		if (array.Length != 2)
		{
			PrintError("Invalid format. Correct format example:\nSetSkillLevel Cooking 8");
			return;
		}
		string text = array[0].ToLower();
		int result = -1;
		if (!int.TryParse(array[1], out result))
		{
			PrintError("The second argument should be an integer. Correct format example:\nSetSkillLevel Cooking 8");
			return;
		}
		Skills skills = Settings.Get<Skills>();
		List<string> list = new List<string>();
		Skill[] allSkills = skills.AllSkills;
		foreach (Skill skill in allSkills)
		{
			if (skill.DisplayName.ToLower() == text)
			{
				result = Mathf.Clamp(result, 0, skill.MaxLevel);
				SkillManager.Instance.SetCharacterSkillLevel(character, skill.GUID, result);
				Print($"The character's {skill.DisplayName} is now at level {result}");
				return;
			}
			if (skill.DisplayName.ToLower().Contains(text))
			{
				list.Add(skill.DisplayName);
			}
		}
		if (list.Count > 0)
		{
			PrintError("There is no skill named \"" + array[0] + "\". Did you mean:\n- " + string.Join("\n- ", list));
		}
		else
		{
			PrintError("There is no skill named \"" + array[0] + "\"");
		}
	}

	[CommandCategory("CommandCategory_Character")]
	public void LEVELUPSKILL()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(_currentPlayerIndex).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		string[] array = _arguments.Split(' ');
		if (array.Length != 1)
		{
			PrintError("Invalid format. Correct format example:\nLevelUpSkill Cooking");
			return;
		}
		string text = array[0].ToLower();
		Skills skills = Settings.Get<Skills>();
		List<string> list = new List<string>();
		Skill[] allSkills = skills.AllSkills;
		foreach (Skill skill in allSkills)
		{
			if (skill.DisplayName.ToLower() == text)
			{
				int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(character, skill.GUID);
				float increment = (float)Mathf.RoundToInt(SkillManager.Instance.GetExperienceNeededToLevelUp(characterSkillLevel)) - SkillManager.Instance.GetCharacterExperienceInCurrentLevel(character, skill.GUID);
				SkillManager.Instance.IncrementCharacterSkillBurst(character, skill.GUID, increment);
				Print($"The character's {skill.DisplayName} is now at level {characterSkillLevel + 1}");
				return;
			}
			if (skill.DisplayName.ToLower().Contains(text))
			{
				list.Add(skill.DisplayName);
			}
		}
		if (list.Count > 0)
		{
			PrintError("There is no skill named \"" + array[0] + "\". Did you mean:\n- " + string.Join("\n- ", list));
		}
		else
		{
			PrintError("There is no skill named \"" + array[0] + "\"");
		}
	}

	[CommandCategory("CommandCategory_SocialGroup")]
	public void SHOWCURRENTSOCIALGROUPS()
	{
		if (SavedGameManager.Instance.CurrentSavedGame == null)
		{
			return;
		}
		foreach (AssetCharacter item in PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID.Select((ulong x) => AssetManager.Instance.GetCharacter(x)).ToList())
		{
			ulong currentSocialGroup = SocialGroupManager.Instance.GetCurrentSocialGroup(item);
			Print($"Character: {item.Data.FullName} is in SocialGroup: {currentSocialGroup}\n");
		}
	}

	[CommandCategory("CommandCategory_SocialGroup")]
	public void SHOWSOCIALGROUPS()
	{
		if (SavedGameManager.Instance.CurrentSavedGame == null)
		{
			return;
		}
		List<SocialGroup> socialGroups = SavedGameManager.Instance.CurrentSavedGame.Data.SocialGroupData.SocialGroups;
		Print($"There is {socialGroups.Count} Social Groups\n");
		for (int i = 0; i < socialGroups.Count; i++)
		{
			SocialGroup socialGroup = socialGroups[i];
			List<string> values = (from x in socialGroup.CharactersInGroup
				select AssetManager.Instance.GetCharacter(x) into x
				select x.Data.FullName).ToList();
			string arg = string.Join(", ", values);
			Print($"SocialGroup Id: {socialGroup.GUID}\n\t- Members: {arg}\n");
		}
	}

	[CommandCategory("CommandCategory_SocialGroup")]
	public void SHOWSOCIALGROUPSCLUSTERS()
	{
		if (SavedGameManager.Instance.CurrentSavedGame == null)
		{
			return;
		}
		List<SocialGroup> socialGroups = SavedGameManager.Instance.CurrentSavedGame.Data.SocialGroupData.SocialGroups;
		Print($"There is {socialGroups.Count} Social Groups\n");
		for (int i = 0; i < socialGroups.Count; i++)
		{
			SocialGroup socialGroup = socialGroups[i];
			List<string> values = (from x in socialGroup.CharactersInGroup
				select AssetManager.Instance.GetCharacter(x) into x
				select x.Data.FullName).ToList();
			string arg = string.Join(", ", values);
			Print($"SocialGroup GUID: {socialGroup.GUID}\n\t- With {socialGroup.CharactersInGroup.Count} members : {arg}\n");
			for (int num = 0; num < socialGroup.Clusters.Count; num++)
			{
				SocialGroup.SocialGroupCluster socialGroupCluster = socialGroup.Clusters[num];
				List<string> list = new List<string>();
				foreach (SocialGroup.SocialGroupCluster.CharacterGuidAndStatus item in socialGroupCluster.CharactersInCluster)
				{
					AssetCharacter character = AssetManager.Instance.GetCharacter(item.CharacterGUID);
					list.Add($"{character.Data.FullName}({item.Status})");
				}
				string arg2 = string.Join(", ", list);
				Print($"Cluster Index: {num} Status: {socialGroupCluster.CurrentStatus}\n- Members: {arg2}\n");
			}
		}
	}

	[CommandCategory("CommandCategory_SocialGroup")]
	public void SHOWSOCIALACTIVITY()
	{
		if (SavedGameManager.Instance.CurrentSavedGame == null)
		{
			return;
		}
		List<SocialGroup> socialGroups = SavedGameManager.Instance.CurrentSavedGame.Data.SocialGroupData.SocialGroups;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < socialGroups.Count; i++)
		{
			SocialGroup socialGroup = socialGroups[i];
			List<string> values = (from x in socialGroup.CharactersInGroup
				select AssetManager.Instance.GetCharacter(x) into x
				select x.Data.FullName).ToList();
			string.Join(", ", values);
			Print($"SocialGroup GUID: {socialGroup.GUID}\n");
			if (socialGroup.Interactions == null || socialGroup.Interactions.All((SocialGroupInteraction x) => x.CurrentActivity == null))
			{
				Print("\t No Activity");
				continue;
			}
			foreach (SocialGroupInteraction interaction in socialGroup.Interactions)
			{
				if (interaction.CurrentActivity != null)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.AppendLine("-------------------\n");
					}
					stringBuilder.AppendLine($"- Type: {interaction.CurrentActivity.SocialActivityType}");
					IEnumerable<string> values2 = from x in interaction.CurrentActivity.CharactersState
						select (AssetManager.Instance.GetCharacter(x.CharacterGuid), x.CharacterState) into x
						select $"{x.Item1.Data.FullName}({x.Item2})";
					string text = string.Join(", ", values2);
					stringBuilder.AppendLine("- Members: " + text);
				}
			}
		}
		if (stringBuilder.Length == 0)
		{
			Print("No Social Activity found");
		}
		else
		{
			Print(stringBuilder.ToString());
		}
	}

	[CommandCategory("CommandCategory_SocialGroup")]
	public void DELETEALLSOCIALGROUPS()
	{
		SocialGroupData socialGroupData = SavedGameManager.Instance.CurrentSavedGame.Data.SocialGroupData;
		for (int i = 0; i < socialGroupData.SocialGroups.Count; i++)
		{
			SocialGroup socialGroup = socialGroupData.SocialGroups[i];
			socialGroup.CharactersInGroup.Clear();
			socialGroupData.DirtySocialGroup.Add(socialGroup);
		}
	}

	[CommandCategory("CommandCategory_SocialGroup")]
	public void SHOWCHARACTERSSOCIALPLACEMENTS()
	{
		if (SavedGameManager.Instance.CurrentSavedGame == null)
		{
			return;
		}
		List<ulong> selectedCharacters = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID;
		List<SocialGroup> list = SavedGameManager.Instance.CurrentSavedGame.Data.SocialGroupData.SocialGroups.Where((SocialGroup x) => x.CharactersInGroup.Any((ulong y) => selectedCharacters.Contains(y))).ToList();
		for (int num = 0; num < list.Count; num++)
		{
			SocialGroup socialGroup = list[num];
			List<string> values = (from x in socialGroup.CharactersInGroup
				select AssetManager.Instance.GetCharacter(x) into x
				select x.Data.FullName).ToList();
			string text = string.Join(", ", values);
			Print($"SocialGroup GUID: {socialGroup.GUID}\n");
			Print("\t- Members: " + text + "\n");
			if (socialGroup.Clusters == null)
			{
				Print("\t- No SocialCluster\n");
				continue;
			}
			foreach (SocialGroup.SocialGroupCluster cluster in socialGroup.Clusters)
			{
				Print($"\t- SocialCluster GUID: {cluster.GUID}\n");
				SocialPlacement socialPlacement = cluster.SocialPlacement;
				if (socialPlacement == null)
				{
					Print("\t\t- No SocialPlacement\n");
					continue;
				}
				foreach (SocialPlacementUnit item in socialPlacement.CharacterPlacement)
				{
					Print(item.ToString());
				}
			}
		}
	}

	[CommandCategory("CommandCategory_SocialGroup")]
	public void SHOWCURRENTSOCIALGROUPCONVERSATION()
	{
		if (SavedGameManager.Instance.CurrentSavedGame == null)
		{
			return;
		}
		List<AssetCharacter> list = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID.Select((ulong x) => AssetManager.Instance.GetCharacter(x)).ToList();
		ulong num = 0uL;
		foreach (AssetCharacter item in list)
		{
			ulong currentSocialGroup = SocialGroupManager.Instance.GetCurrentSocialGroup(item);
			if (currentSocialGroup != 0L)
			{
				num = currentSocialGroup;
				break;
			}
		}
		if (num == 0L)
		{
			Print("No SocialGroup found\n");
			return;
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(num);
		List<string> values = (from x in SocialGroupManager.GetGroupCharactersInConversation(socialGroupByGUID)
			select x.character.Data.FullName).ToList();
		string text = string.Join(", ", values);
		Print($"SocialGroup GUID: {socialGroupByGUID.GUID}\n");
		Print($"LastTimeConversationChanged : {socialGroupByGUID.LastTimeConversationChanged}\n");
		Print($"NextAutomaticConversationChange : {socialGroupByGUID.NextAutomaticConversationChange}\n");
		Print("Members: " + text + "\n");
		foreach (ulong item2 in socialGroupByGUID.CharactersInGroup)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item2);
			CharacterConversationRole characterConversationRole = socialGroupByGUID.GetCharacterConversationRole(item2);
			Print($"\t- {character.Data.FullName} is {characterConversationRole}\n");
		}
		ConversationTag conversationTagByGUID = Settings.Get<Together>().GetConversationTagByGUID(socialGroupByGUID.CurrentConversationTag);
		if (conversationTagByGUID == null)
		{
			Print("Current Conversation Tag: None\n");
		}
		else
		{
			Print("Current Conversation Tag: " + conversationTagByGUID.DisplayName + "\n");
		}
	}

	[CommandCategory("CommandCategory_Steam")]
	public void STEAMAVATAR()
	{
		Texture2D steamAvatar = SteamworksService.Instance.GetSteamAvatar();
		if (steamAvatar != null)
		{
			PrintImage(steamAvatar);
		}
		else
		{
			Print("FAILED");
		}
	}

	[CommandCategory("CommandCategory_Steam")]
	public void DOWNLOADSUBSCRIBED()
	{
		SteamworksService.Instance.LoadWorkshopMods();
	}

	public void APPID()
	{
		Print(1118520.ToString());
	}

	public void AUTHOREDWORKSHOPITEMS()
	{
		if (!int.TryParse(_arguments, out var result))
		{
			result = 0;
		}
		SteamworksService instance = SteamworksService.Instance;
		Task<ResultPage?> success = instance.GetPublishedItems();
		success.GetAwaiter().OnCompleted(delegate
		{
			if (success.Result.HasValue)
			{
				foreach (Item entry in success.Result.Value.Entries)
				{
					Print(entry.Title);
				}
			}
		});
	}

	public void EATTOYFOOD()
	{
		SteamworksService.Instance.Achievement("FOOD_ACHIEVEMccccENT");
		SteamworksService.Instance.AddStat("FOOD_STAT", 1);
	}

	public void GETTOYFOODSTAT()
	{
		Print(SteamworksService.Instance.GetStatInt("FOOD_STAT").ToString());
	}

	public void GAINSTORYCARD()
	{
		if (!Settings.Get<StoryCards>().EnableStoryCards)
		{
			PrintError("Story cards are disabled in the control panel");
			return;
		}
		if (HouseholdManager.Instance.CurrentHousehold.Data.StoryCards.Count > 0)
		{
			Print("Story cards were already generated for this household");
		}
		StoryCardManager.Instance.GiveStoryCard();
		Print("Story card granted.");
	}

	[CommandCategory("CommandCategory_Terrain")]
	public void TOGGLETERRAIN3DMESHES()
	{
		Terrain3dMeshesManager instance = Terrain3dMeshesManager.Instance;
		instance.IsTerrain3dMeshesHidden = !instance.IsTerrain3dMeshesHidden;
		if (instance.IsTerrain3dMeshesHidden)
		{
			Print("TerrainMaterial is now hidden");
		}
		else
		{
			Print("TerrainMaterial is now visible");
		}
	}

	[CommandCategory("CommandCategory_Terrain")]
	public void LISTCHUNKMEMORYUSAGE()
	{
		TerrainManager instance = TerrainManager.Instance;
		float num = 0f;
		foreach (TerrainChunkItem chunk in instance.Chunks)
		{
			int textureMemoryUsage = GetTextureMemoryUsage(chunk.AssetData.TerrainHeightMapTexture);
			int textureMemoryUsage2 = GetTextureMemoryUsage(chunk.AssetData.TerrainFirstFloorUnderGroundTexture);
			int textureMemoryUsage3 = GetTextureMemoryUsage(chunk.AssetData.TerrainMaterialMaskingTexture);
			int num2 = ((!(chunk.AssetData.SplatMaps[0] == null)) ? GetTextureMemoryUsage(chunk.AssetData.SplatMaps[0]) : 0);
			int num3 = ((!(chunk.AssetData.SplatMaps[1] == null)) ? GetTextureMemoryUsage(chunk.AssetData.SplatMaps[1]) : 0);
			int num4 = ((!(chunk.AssetData.SplatMaps[2] == null)) ? GetTextureMemoryUsage(chunk.AssetData.SplatMaps[2]) : 0);
			int num5 = ((!(chunk.AssetData.SplatMaps[3] == null)) ? GetTextureMemoryUsage(chunk.AssetData.SplatMaps[3]) : 0);
			int num6 = textureMemoryUsage + textureMemoryUsage2 + textureMemoryUsage3 + num2 + num3 + num4 + num5;
			string text = $"Chunk {chunk.AssetData.IndexCoords}KB\n";
			text += $" - HeightMap: {textureMemoryUsage}KB, UnderGround: {textureMemoryUsage2}KB, MaterialMask: {textureMemoryUsage3}KB\n";
			text += $" - SplatMap: {num2}KB, {num3}KB, {num4}KB, {num5}KB\n";
			text += $" - ChunkTotal: {(float)num6 / 1024f:0.00}MB";
			num += (float)num6;
			Print(text);
		}
		Print($"Grand Total: {num / 1024f:0.00}MB");
	}

	private int GetTextureMemoryUsage(Texture2D texture)
	{
		if (texture == null)
		{
			return 0;
		}
		int num = texture.width * texture.height;
		int num2 = TextureFormatBitsUsed(texture.format);
		return (int)((float)(num * num2) / 8f / 1024f);
	}

	private int TextureFormatBitsUsed(TextureFormat format)
	{
		return format switch
		{
			TextureFormat.R8 => 8, 
			TextureFormat.R16 => 16, 
			TextureFormat.RFloat => 32, 
			TextureFormat.ARGB32 => 32, 
			_ => throw new NotImplementedException($"TextureFormat {format} not implemented"), 
		};
	}

	[CommandCategory("CommandCategory_Terrain")]
	public void SETDIRTYALLTERRAINCHUNKS()
	{
		TerrainManager instance = TerrainManager.Instance;
		foreach (TerrainChunkItem chunk in instance.Chunks)
		{
			for (int i = 0; i < chunk.IsSplatMapDirty.Length; i++)
			{
				chunk.IsSplatMapDirty[i] = true;
			}
			Print($"All {instance.Chunks._chunks.Count} terrain chunk(s) are now dirty.");
		}
	}

	[CommandCategory("CommandCategory_Time")]
	public void MIDNIGHTSUN()
	{
		SetHourOfDay(0f);
		Print("Sun is now at midnight position");
	}

	[CommandCategory("CommandCategory_Time")]
	public void NOONSUN()
	{
		SetHourOfDay(12f);
		Print("Sun is now at noon position");
	}

	[CommandCategory("CommandCategory_Time")]
	public void AFTERNOONSUN()
	{
		SetHourOfDay(14.5f);
		Print("Sun is now at afternoon position");
	}

	[CommandCategory("CommandCategory_Time")]
	public void DAWNSUN()
	{
		SetHourOfDay(5.5f);
		Print("Sun is now at afternoon position");
	}

	[CommandCategory("CommandCategory_Time")]
	public void DUSKSUN()
	{
		SetHourOfDay(18.5f);
		Print("Sun is now at afternoon position");
	}

	[CommandCategory("CommandCategory_Time")]
	public void SETSUNHOUR()
	{
		if (int.TryParse(_arguments.Trim(), out var result))
		{
			result %= 24;
			SetHourOfDay(result);
			Print($"Sun is now at {result}h the position");
		}
		else
		{
			ErrorInvalidArgument();
		}
	}

	[CommandCategory("CommandCategory_Time")]
	public void CLEARSUN()
	{
		UpdateStarOrbit.DebugTimeOfDay = false;
		Print("Sun is back to position");
	}

	private void SetHourOfDay(float hour)
	{
		Astronomy astronomy = Settings.Get<Astronomy>();
		UpdateStarOrbit.DebugTimeOfDay = true;
		float num = astronomy.EarthRevolutionDuration * 0.5f;
		UpdateStarOrbit.DebugTimeOfDayInMinutes = hour * 60f + num;
	}

	[CommandCategory("CommandCategory_Time")]
	public void SETHOUR()
	{
		if (float.TryParse(_arguments.Trim(), out var result))
		{
			float num = result * 60f - ParaTime.MinutesOfDay;
			ParaTime.TotalMinutes += num;
			UpdateStarOrbit.DebugTimeOfDay = false;
		}
		else
		{
			ErrorInvalidArgument();
		}
	}

	[CommandCategory("CommandCategory_Time")]
	public void ADVANCEHOUR()
	{
		int num = 1;
		if (int.TryParse(_arguments.Trim(), out var result))
		{
			num = result;
		}
		else if (_arguments.Length != 0)
		{
			ErrorInvalidArgument();
			return;
		}
		ParaTime.TotalMinutes += num * 60;
		UpdateStarOrbit.DebugTimeOfDay = false;
	}

	[CommandCategory("CommandCategory_Time")]
	public void ADVANCEDAY()
	{
		int num = 1;
		if (int.TryParse(_arguments.Trim(), out var result))
		{
			num = result;
		}
		else if (_arguments.Length != 0)
		{
			ErrorInvalidArgument();
			return;
		}
		ParaTime.TotalMinutes += num * 1440;
		UpdateStarOrbit.DebugTimeOfDay = false;
	}

	[CommandCategory("CommandCategory_Time")]
	public void SKIPTO5MINUTESBEFOREWORK()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		if (character.Data.Occupations == null || character.Data.Occupations.Count == 0)
		{
			PrintError("No occupations");
			return;
		}
		bool flag = false;
		float num = float.PositiveInfinity;
		for (int i = 0; i < character.Data.Occupations.Count; i++)
		{
			AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[i];
			if (assetCharacterOccupationData.IsActive && character.Data.CurrentOccupationIndex != i && character.Data.OccupationIndexToGoTo != i)
			{
				flag = true;
				int minutesUntilStart = OccupationsManager.Instance.GetMinutesUntilStart(character, i);
				if ((float)minutesUntilStart < num)
				{
					num = minutesUntilStart;
				}
				assetCharacterOccupationData.NextSkippedDays.Clear();
			}
		}
		if (!flag)
		{
			PrintError("No occupations or already in occupation schedule");
			return;
		}
		num -= 5f;
		ParaTime.TotalMinutes += num;
	}

	[CommandCategory("CommandCategory_Time")]
	public void SHOWTIMEDATA()
	{
		Print(" - PARA TIME -");
		Print($"\n DELTA TIME: {ParaTime.DeltaTime}");
		Print($"\n DELTA MINUTE: {ParaTime.DeltaMinute}");
		Print($"\n TOTAL MINUTES: {ParaTime.TotalMinutes}");
		Print($"\n MINUTE OF DAY: {ParaTime.MinutesOfDay}");
		Print($"\n TIME MULTIPLIER: {ParaTime.TimeMultiplier}");
		Print($"\n TIME MULTIPLIER W/O ALTERATIONS: {ParaTime.TimeMultiplierWithoutAlterations}");
		Print($"\n STORYTELLER MINUTE PER SECOND: {Mathf.Max(0.01666f, StorytellerManager.Instance.CurrentStoryteller.MinutesPerRealLifeSeconds)}");
		Print("\n\n - UNITY TIME -");
		Print($"\n DELTA TIME: {Time.deltaTime}");
		Print($"\n TIME: {Time.time}");
		Print($"\n TIME SCALE: {Time.timeScale}");
	}

	public void SETTOTALMINUTES()
	{
		if (float.TryParse(_arguments.Trim(), out var result))
		{
			ParaTime.TotalMinutes = result;
			ParaTime.LastTotalMinutes = result;
		}
		else
		{
			ErrorInvalidArgument();
		}
	}

	[CommandCategory("CommandCategory_ScrollingEnvironment")]
	public void TRAINTRACKPATHSTART()
	{
		TrainTrackManager.Instance.StartTrainMovement();
	}

	[CommandCategory("CommandCategory_ScrollingEnvironment")]
	public void TRAINTRACKPATHSPAWN()
	{
		TrainTrackManager.Instance.SpawnTrain();
	}

	[CommandCategory("CommandCategory_ScrollingEnvironment")]
	public void TRAINTRACKPATHSTOP()
	{
		TrainTrackManager.Instance.StopTrainMovement();
	}

	[CommandCategory("CommandCategory_ScrollingEnvironment")]
	public void TRAINTRACKPATHSETPOSITION()
	{
		if (!float.TryParse(_arguments.Trim(), out var result))
		{
			ErrorInvalidArgument();
		}
		TrainTrackManager.Instance.SetNormalizedPosition(result);
		Print($"Train track position set to {result * 100f}%");
	}

	[CommandCategory("CommandCategory_UI")]
	public void UILIST()
	{
		string text = "LIST OF UI WINDOWS" + Environment.NewLine;
		Type[] array = (from TheType in Assembly.GetAssembly(typeof(UIWindow)).GetTypes()
			where TheType.IsClass && !TheType.IsAbstract && TheType.IsSubclassOf(typeof(UIWindow))
			select TheType).ToArray();
		foreach (Type type in array)
		{
			text = text + "   " + type.ToString() + Environment.NewLine;
		}
		Print(text);
	}

	[CommandCategory("CommandCategory_UI")]
	public void SHOWUI()
	{
		string text = _arguments.ToLower();
		Type[] array = (from TheType in Assembly.GetAssembly(typeof(UIWindow)).GetTypes()
			where TheType.IsClass && !TheType.IsAbstract && TheType.IsSubclassOf(typeof(UIWindow))
			select TheType).ToArray();
		Type type = null;
		Type[] array2 = array;
		foreach (Type type2 in array2)
		{
			if (type2.ToString().ToLower() == text)
			{
				type = type2;
			}
		}
		if (type != null)
		{
			Print("UI Opened");
			UI.Get<UIDeveloperTools>(_currentPlayerIndex).Hide();
			UI.GetByType(type, _currentPlayerIndex).Show();
		}
		else if (Application.isEditor)
		{
			UI.Get<UIStyleGuidelines>(_currentPlayerIndex).Show();
		}
		else
		{
			PrintError("Could not find UI screen with name " + _arguments + ".");
		}
	}

	[CommandCategory("CommandCategory_UI")]
	public void TOGGLETOOLTIPS()
	{
		TooltipOpenerSimple[] componentsInChildren = UI.Get<UICharacterCreator>(_currentPlayerIndex).gameObject.GetComponentsInChildren<TooltipOpenerSimple>(includeInactive: true);
		foreach (TooltipOpenerSimple obj in componentsInChildren)
		{
			obj.enabled = !obj.enabled;
		}
	}

	[CommandCategory("CommandCategory_Undo")]
	public void UNDOSTACK()
	{
		Dictionary<int, List<string>> dictionary = new Dictionary<int, List<string>>();
		int result = -1;
		int.TryParse(_arguments, out result);
		if (result == -1 || PlayerManager.Instance.PlayerCount < result)
		{
			PrintError("Player index invalid");
			return;
		}
		Player player = PlayerManager.Instance.GetHybridPlayer(result).Player;
		foreach (UndoRedoAction item in player.UndoRedoStack)
		{
			if (dictionary.ContainsKey(item.ActionID))
			{
				dictionary[item.ActionID].Add(item.GetType().ToString());
				continue;
			}
			dictionary[item.ActionID] = new List<string> { item.GetType().ToString() };
		}
		List<int> list = dictionary.Keys.ToList();
		list.Sort();
		int actionCursor = player.UndoRedo.ActionCursor;
		if (dictionary.Count == 0)
		{
			Print("Undo/Redo stack is empty");
			return;
		}
		foreach (int item2 in list)
		{
			if (actionCursor <= item2)
			{
				Print("•> " + item2 + "\n");
			}
			else
			{
				Print("○> " + item2 + "\n");
			}
			foreach (string item3 in dictionary[item2])
			{
				Print("==> " + item3 + "\n");
			}
		}
	}

	[CommandCategory("CommandCategory_Undo")]
	public void CLEARSTACK()
	{
		int result = -1;
		int.TryParse(_arguments, out result);
		if (result == -1 || PlayerManager.Instance.PlayerCount < result)
		{
			PrintError("Player index invalid");
			return;
		}
		UndoRedoManager.Instance.ClearStack(result);
		Print("Cleared undo/redo stack");
	}

	[CommandCategory("CommandCategory_Undo")]
	public void UNDOSTACKORDEREDBYFRAME()
	{
		int result = -1;
		int.TryParse(_arguments, out result);
		if (result == -1 || PlayerManager.Instance.PlayerCount < result)
		{
			PrintError("Player index invalid");
			return;
		}
		List<IGrouping<int, UndoRedoAction>> list = (from undoRedoAction in PlayerManager.Instance.GetHybridPlayer(result).Player.UndoRedoStack
			group undoRedoAction by undoRedoAction.GameFrame into actionsGroup
			orderby actionsGroup.Key
			select actionsGroup).ToList();
		if (list.Count == 0)
		{
			Print("Undo/Redo stack is empty");
			return;
		}
		foreach (IGrouping<int, UndoRedoAction> item in list)
		{
			Print("•> " + item.Key + "\n");
			foreach (UndoRedoAction item2 in item)
			{
				Print("==> " + item2.ToString() + "\n");
			}
		}
	}

	[CommandCategory("CommandCategory_Want")]
	public void RELIEFALLWANTS()
	{
		foreach (ulong item in PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID)
		{
			AssetManager.Instance.GetCharacter(item).Data.Wants.Clear();
		}
	}
}
