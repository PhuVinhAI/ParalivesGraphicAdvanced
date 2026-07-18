using System;
using System.Collections.Generic;
using System.IO;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class DeformationTestManager : MonoBehaviour
{
	public enum ValidationResult
	{
		NoModel,
		VerticesLength,
		NotValid,
		Valid
	}

	private string _debugDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "/ParalivesDebugImages/";

	private float _consideredMagnitude;

	private ulong _oldTextureAssetGUID;

	public static DeformationTestManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public void EquipDeformationTexture(AssetMeshDeformationTarget deformationAsset, DeformationSlider slider)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[0].GetSelectedCharacterGUID());
		if (character == null)
		{
			UI.Get<UIPrompt>(0).ShowErrorOk("UIPrompt_NoCharacterSelected", null, 0uL);
			return;
		}
		SaveDataCharacterModel currentCharacterModel = character.GetCurrentCharacterModel();
		if (currentCharacterModel == null)
		{
			return;
		}
		if (slider.CharacterModelGUID != currentCharacterModel.CharacterModelGUID)
		{
			UI.Get<UIPrompt>(0).ShowErrorOk("UIPrompt_IncompatibleCharacterModel", null, 0uL);
			return;
		}
		if (_oldTextureAssetGUID != 0L && _oldTextureAssetGUID == deformationAsset.GUID)
		{
			_oldTextureAssetGUID = 0uL;
			character.Visual.Data.IsTextureDirty = true;
			return;
		}
		Texture2D texture2D = new Texture2D(deformationAsset.DeformationMapDimensionX, deformationAsset.DeformationMapDimensionY);
		byte[] data = File.ReadAllBytes(deformationAsset.ThumbnailFilePath);
		Texture2D texture2D2 = new Texture2D(2, 2);
		texture2D2.LoadImage(data);
		Color[] pixels = texture2D2.GetPixels();
		Color[] pixels2 = texture2D.GetPixels();
		for (int i = 0; i < pixels2.Length; i++)
		{
			pixels2[i] = Color.clear;
		}
		texture2D.SetPixels(pixels2);
		texture2D.Apply();
		for (int j = 0; j < pixels.Length; j++)
		{
			if (pixels[j].r == pixels[j].g && pixels[j].g == pixels[j].b && pixels[j].b == 0.5019608f)
			{
				pixels[j] = Color.clear;
			}
		}
		texture2D.SetPixels(deformationAsset.DeformationMapMinX, deformationAsset.DeformationMapMinY, texture2D2.width, texture2D2.height, pixels);
		texture2D.Apply();
		texture2D = ImageService.Resize(texture2D, 1024, 2048);
		character.Visual.Data.DebugTexture = texture2D;
		character.Visual.Data.IsTextureDirty = true;
		_oldTextureAssetGUID = deformationAsset.GUID;
	}

	public ValidationResult ValidateDeformation(ulong deformationGUID, bool automated = false)
	{
		CharacterModel characterModel = null;
		DeformationSlider[] sliders = Settings.Get<DeformationSliders>().Sliders;
		foreach (DeformationSlider deformationSlider in sliders)
		{
			if (deformationSlider.MeshDeformationSliderItems == null)
			{
				continue;
			}
			MeshDeformationSliderItem[] meshDeformationSliderItems = deformationSlider.MeshDeformationSliderItems;
			foreach (MeshDeformationSliderItem meshDeformationSliderItem in meshDeformationSliderItems)
			{
				if (meshDeformationSliderItem.DeformationTargetGUID == deformationGUID || meshDeformationSliderItem.AlternateDeformationGUID == deformationGUID)
				{
					characterModel = Settings.Get<CharacterModels>().GetModelByGUID(deformationSlider.CharacterModelGUID);
				}
			}
		}
		if (characterModel == null)
		{
			if (!automated)
			{
				UI.Get<UIPrompt>(0).ShowErrorOk("UIPrompt_InvalidDeformationForCharacterModel", null, 0uL);
			}
			return ValidationResult.NoModel;
		}
		_consideredMagnitude = Settings.Get<DeformationSliders>().MinConsideredDeformationMagnitude;
		AssetMeshDeformationTarget assetMeshDeformationTarget = (AssetMeshDeformationTarget)AssetManager.Instance.GetAsset(deformationGUID);
		List<(ulong, float, float, ulong, bool)> list = new List<(ulong, float, float, ulong, bool)>();
		list.Add((deformationGUID, 1f, 1f, 0uL, false));
		Mesh mesh = AssetManager.Instance.GetMesh(assetMeshDeformationTarget.BaseMesh);
		Mesh mesh2 = MeshDeformationManager.Instance.CreateRequest(mesh, list, characterModel, new List<Vector2>(), isTest: true).NewMeshes[0];
		Mesh mesh3 = assetMeshDeformationTarget.Mesh;
		Vector2[] array = ((mesh3.uv2 == null || mesh3.uv2.Length == 0) ? mesh3.uv : mesh3.uv2);
		Vector3[] vertices = mesh2.vertices;
		Vector3[] vertices2 = mesh3.vertices;
		bool flag = true;
		int deformationMapDimensionX = assetMeshDeformationTarget.DeformationMapDimensionX;
		int deformationMapDimensionY = assetMeshDeformationTarget.DeformationMapDimensionY;
		if (vertices.Length != vertices2.Length)
		{
			if (!automated)
			{
				UIPrompt uIPrompt = UI.Get<UIPrompt>(0);
				uIPrompt.ShowOk("UIPrompt_Error", "UIPrompt_InvalidDeformationVerticesInformation", null, 0uL);
				uIPrompt.AddMessageParameters(new string[2]
				{
					vertices.Length.ToString(),
					vertices2.Length.ToString()
				});
			}
			return ValidationResult.VerticesLength;
		}
		byte[] data = File.ReadAllBytes(assetMeshDeformationTarget.ThumbnailFilePath);
		Texture2D texture2D = new Texture2D(2, 2);
		texture2D.LoadImage(data);
		Texture2D texture2D2 = new Texture2D(deformationMapDimensionX, deformationMapDimensionY);
		texture2D.LoadImage(data);
		Color[] pixels = texture2D.GetPixels();
		texture2D2.SetPixels(assetMeshDeformationTarget.DeformationMapMinX, assetMeshDeformationTarget.DeformationMapMinY, texture2D.width, texture2D.height, pixels);
		texture2D2.Apply();
		texture2D2 = ImageService.Resize(texture2D2, 1024, 2048);
		for (int k = 0; k < vertices2.Length; k++)
		{
			Vector2 vector = array[k];
			int x = (int)(vector.x * 1024f);
			int y = (int)(vector.y * 2048f);
			if ((vertices[k] - vertices2[k]).magnitude > _consideredMagnitude)
			{
				flag = false;
				texture2D2.SetPixel(x, y, Color.red);
			}
			else
			{
				texture2D2.SetPixel(x, y, Color.green);
			}
		}
		texture2D2.Apply();
		string filename = "TestTexture" + assetMeshDeformationTarget.FileNameNoExtension + ".png";
		SaveImage(filename, texture2D2);
		if (!automated)
		{
			if (flag)
			{
				UI.Get<UIPrompt>(0).ShowOk("UIPrompt_OkExclamation", "UIPrompt_ValidDeformation", null, 0uL);
			}
			else
			{
				UI.Get<UIPrompt>(0).ShowOk("UIPrompt_Error", "UIPrompt_InvalidDeformation", null, 0uL);
			}
		}
		if (!flag)
		{
			return ValidationResult.NotValid;
		}
		return ValidationResult.Valid;
	}

	public void TestEquipmentDeformation(ulong meshGUID, ulong characterModelGUID)
	{
		DeformationSlider[] sliders = Settings.Get<DeformationSliders>().Sliders;
		Mesh mesh = AssetManager.Instance.GetMesh(meshGUID);
		Vector3[] vertices = mesh.vertices;
		Vector2[] array = ((mesh.uv2.Length == 0) ? mesh.uv : mesh.uv2);
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		for (int i = 0; i < vertices.Length; i++)
		{
			for (int j = i + 1; j < vertices.Length; j++)
			{
				if (vertices[i] == vertices[j])
				{
					if (dictionary.ContainsKey(i))
					{
						dictionary[i].Add(j);
						continue;
					}
					dictionary.Add(i, new List<int> { j });
				}
			}
		}
		int num = 0;
		string text = "";
		CharacterModel modelByGUID = Settings.Get<CharacterModels>().GetModelByGUID(characterModelGUID);
		bool flag = true;
		DeformationSlider[] array2 = sliders;
		foreach (DeformationSlider deformationSlider in array2)
		{
			if (deformationSlider.CharacterModelGUID != characterModelGUID || deformationSlider.MeshDeformationSliderItems == null)
			{
				continue;
			}
			MeshDeformationSliderItem[] meshDeformationSliderItems = deformationSlider.MeshDeformationSliderItems;
			foreach (MeshDeformationSliderItem meshDeformationSliderItem in meshDeformationSliderItems)
			{
				AssetMeshDeformationTarget assetMeshDeformationTarget = (AssetMeshDeformationTarget)AssetManager.Instance.GetAsset(meshDeformationSliderItem.DeformationTargetGUID);
				float3[] deformationData = assetMeshDeformationTarget.GetDeformationData(modelByGUID);
				if (deformationData == null)
				{
					continue;
				}
				int croppedWidth = assetMeshDeformationTarget.DeformationMapMaxX - assetMeshDeformationTarget.DeformationMapMinX;
				int deformationMapDimensionX = assetMeshDeformationTarget.DeformationMapDimensionX;
				int deformationMapDimensionY = assetMeshDeformationTarget.DeformationMapDimensionY;
				int deformationMapMinX = assetMeshDeformationTarget.DeformationMapMinX;
				int deformationMapMinY = assetMeshDeformationTarget.DeformationMapMinY;
				int deformationMapMaxX = assetMeshDeformationTarget.DeformationMapMaxX;
				int deformationMapMaxY = assetMeshDeformationTarget.DeformationMapMaxY;
				bool flag2 = true;
				byte[] data = File.ReadAllBytes(assetMeshDeformationTarget.ThumbnailFilePath);
				Texture2D texture2D = new Texture2D(2, 2);
				texture2D.LoadImage(data);
				Texture2D texture2D2 = new Texture2D(deformationMapDimensionX, deformationMapDimensionY);
				texture2D.LoadImage(data);
				Color[] pixels = texture2D.GetPixels();
				texture2D2.SetPixels(deformationMapMinX, deformationMapMinY, texture2D.width, texture2D.height, pixels);
				texture2D2.Apply();
				texture2D2 = ImageService.Resize(texture2D2, 1024, 2048);
				int num2 = 0;
				foreach (KeyValuePair<int, List<int>> item in dictionary)
				{
					int key = item.Key;
					Vector3 deformation = Vector3.zero;
					bool deformationAtIndex = GetDeformationAtIndex(key, array, deformationMapDimensionX, deformationMapDimensionY, deformationMapMinX, deformationMapMinY, deformationMapMaxX, deformationMapMaxY, deformationData, croppedWidth, out deformation);
					int x = (int)(array[key].x * 1024f);
					int y = (int)(array[key].y * 2048f);
					foreach (int item2 in item.Value)
					{
						Vector3 deformation2 = Vector3.zero;
						bool deformationAtIndex2 = GetDeformationAtIndex(item2, array, deformationMapDimensionX, deformationMapDimensionY, deformationMapMinX, deformationMapMinY, deformationMapMaxX, deformationMapMaxY, deformationData, croppedWidth, out deformation2);
						int x2 = (int)(array[item2].x * 1024f);
						int y2 = (int)(array[item2].y * 2048f);
						if (deformationAtIndex && deformationAtIndex2 && deformation != deformation2)
						{
							flag2 = false;
							flag = false;
							texture2D2.SetPixel(x, y, Color.HSVToRGB((float)num2 / 15f % 1f, 1f, 1f));
							texture2D2.SetPixel(x2, y2, Color.HSVToRGB((float)num2 / 15f % 1f, 1f, 1f));
							num2++;
						}
					}
				}
				if (!flag2)
				{
					string text2 = "Test" + mesh.name + "_" + assetMeshDeformationTarget.FileNameNoExtension + ".png";
					num++;
					if (num == 1)
					{
						text = text2;
					}
					texture2D2.Apply();
					SaveImage(text2, texture2D2);
				}
			}
		}
		if (flag)
		{
			UI.Get<UIPrompt>(0).ShowErrorOk("UIPrompt_NoIssuesWithEquipmentUV", null, 0uL);
			return;
		}
		UIPrompt uIPrompt = UI.Get<UIPrompt>(0);
		if (num == 1)
		{
			uIPrompt.ShowOk("UIPrompt_Success", "UIPrompt_DebugImageSavedToDesktop", null, 0uL);
			uIPrompt.AddMessageParameters(new string[1] { text });
		}
		else
		{
			uIPrompt.ShowOk("UIPrompt_Success", "UIPrompt_DebugMultipleImagesSavedToDesktop", null, 0uL);
			uIPrompt.AddMessageParameters(new string[1] { num.ToString() });
		}
	}

	public bool GetDeformationAtIndex(int index, Vector2[] UVs, int width, int height, int minX, int minY, int maxX, int maxY, float3[] points, int croppedWidth, out Vector3 deformation)
	{
		Vector2 vector = UVs[index];
		int num = (int)(vector.x * (float)width);
		int num2 = (int)(vector.y * (float)height);
		if (num >= minX && num2 >= minY && num < maxX && num2 < maxY)
		{
			int num3 = num - minX;
			int num4 = num2 - minY;
			deformation = points[num4 * croppedWidth + num3];
			return true;
		}
		deformation = Vector3.zero;
		return false;
	}

	private void SaveImage(string filename, Texture2D debugTexture)
	{
		if (!Directory.Exists(_debugDirectory))
		{
			Directory.CreateDirectory(_debugDirectory);
		}
		File.WriteAllBytes(_debugDirectory + filename, debugTexture.EncodeToPNG());
	}
}
