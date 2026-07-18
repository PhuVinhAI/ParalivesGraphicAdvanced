using System.Collections.Generic;
using System.Threading;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class CharacterModel
{
	public ulong GUID;

	public string DisplayName;

	public bool HasAvatar;

	[SettingItemReference(typeof(Species), "SpeciesItems", true)]
	public ulong SpeciesGUID;

	[AssetInspector(AssetType.Rig)]
	public ulong AssetRigGUID;

	[Header("Height Ranges For Locators")]
	public float MinimumHeight;

	public float MaximumHeight;

	[Header("Sliders that require height refresh")]
	[SettingItemReference(typeof(DeformationSliders), "Sliders", true)]
	public UlongAndGuid[] SlidersThatRequireHeightRefresh;

	[Header("Textures")]
	public int2 ReferenceTextureSize = new int2(1024, 2048);

	[AssetInspector(AssetType.Texture)]
	public ulong DeformationAntiBleedingTextureMap;

	[AssetInspector(AssetType.Texture)]
	public ulong SkinColorVariationTexture;

	[AssetInspector(AssetType.Texture)]
	public ulong HighlightTextureMapGUID;

	[Header("Axis Fix Mapping")]
	public AxisFixMapping DeformationAxisRemappingX = AxisFixMapping.X;

	public AxisFixMapping DeformationAxisRemappingY = AxisFixMapping.Y;

	public AxisFixMapping DeformationAxisRemappingZ = AxisFixMapping.Z;

	[Header("Thumbnail Dummy")]
	[AssetInspector(AssetType.Character)]
	public ulong DefaultThumbnailModel;

	[Header("Raycast primitives")]
	public RaycastPrimitive[] RaycastPrimitives;

	[Header("Default Premade")]
	[AssetInspector(AssetType.Character)]
	public ulong DefaultPremade;

	[SettingItemReference(typeof(LifeStages), "AllLifeStages", true)]
	public UlongAndGuid[] DefaultLifestages;

	[Header("Shader")]
	public ShaderDefiner ShaderDefiner;

	public ShaderParameters ShaderParameters;

	[Header("Animations")]
	[AssetInspector(AssetType.Animation)]
	public ulong DefaultCharacterCreatorIdleAnimation;

	[AssetInspector(AssetType.Animation)]
	public ulong SubtleCharacterCreatorIdleAnimation;

	[AssetInspector(AssetType.Animation)]
	[Tooltip("Used in the character creator when the character is rotated")]
	public ulong DizzyRotationAnimation;

	[AssetInspector(AssetType.Animation)]
	[Tooltip("Used in the character creator when the character is rotated a lot")]
	public ulong DizzyAnimation;

	[Header("Thumbnail")]
	[SettingItemReference(typeof(CharacterCreatorThumbnails), "ThumbnailFramingRules", true)]
	public ulong ThumbnailPositionForHeadshot;

	private Color[] _uvZonesPixels;

	private NativeArray<float3> _allDeformations;

	private List<float3> _currentData;

	private bool _hasData;

	private bool _lastWasTest;

	private Thread _currentThread;

	private bool _stopThreadOnDestroy;

	public bool DeformationsAddedToList { get; set; }

	public Dictionary<ulong, int> DeformationBeginnings { get; set; }

	public void DisposeAll()
	{
		_stopThreadOnDestroy = true;
		_currentThread.Join();
		if (DeformationsAddedToList)
		{
			DeformationsAddedToList = false;
			if (_allDeformations.IsCreated)
			{
				_allDeformations.Dispose();
			}
			if (_hasData)
			{
				_currentData.Clear();
			}
		}
	}

	private void AddDeformations()
	{
		if (_stopThreadOnDestroy)
		{
			return;
		}
		while (AssetManager.Instance.IsReimporting || AssetManager.Instance.ReimportNeeded)
		{
			Thread.Sleep(1);
		}
		DeformationBeginnings = new Dictionary<ulong, int>();
		DeformationSliders deformationSliders = Settings.Get<DeformationSliders>();
		_currentData = new List<float3>();
		DeformationSlider[] sliders = deformationSliders.Sliders;
		foreach (DeformationSlider deformationSlider in sliders)
		{
			if (deformationSlider.CharacterModelGUID != GUID || deformationSlider.MeshDeformationSliderItems == null)
			{
				continue;
			}
			MeshDeformationSliderItem[] meshDeformationSliderItems = deformationSlider.MeshDeformationSliderItems;
			foreach (MeshDeformationSliderItem meshDeformationSliderItem in meshDeformationSliderItems)
			{
				ulong deformationTargetGUID = meshDeformationSliderItem.DeformationTargetGUID;
				AddSingleDeformation(deformationTargetGUID);
				if (meshDeformationSliderItem.AlternateDeformationGUID != 0L && !DeformationBeginnings.ContainsKey(meshDeformationSliderItem.AlternateDeformationGUID))
				{
					AddSingleDeformation(meshDeformationSliderItem.AlternateDeformationGUID);
				}
			}
		}
		DeformationsAddedToList = true;
		_allDeformations = new NativeArray<float3>(_currentData.ToArray(), Allocator.Persistent);
		_currentData.Clear();
		_hasData = false;
	}

	private void AddSingleDeformation(ulong guid)
	{
		if (!DeformationBeginnings.ContainsKey(guid))
		{
			AssetMeshDeformationTarget assetMeshDeformationTarget = (AssetMeshDeformationTarget)AssetManager.Instance.GetAsset(guid);
			DeformationBeginnings.Add(guid, _currentData.Count);
			_currentData.AddRange(assetMeshDeformationTarget.GetDeformationData(this));
			_hasData = true;
		}
	}

	public void AddDeformationsToList()
	{
		if (!DeformationsAddedToList)
		{
			_currentThread = new Thread(AddDeformations);
			_currentThread.Start();
		}
	}

	public NativeArray<float3> GetAllDeformationPoints(bool isTest = false)
	{
		if (!DeformationsAddedToList)
		{
			AddDeformationsToList();
		}
		if (isTest != _lastWasTest)
		{
			_lastWasTest = isTest;
			int deformationAxisRemappingX = (int)DeformationAxisRemappingX;
			int deformationAxisRemappingY = (int)DeformationAxisRemappingY;
			int deformationAxisRemappingZ = (int)DeformationAxisRemappingZ;
			for (int i = 0; i < _allDeformations.Length; i++)
			{
				float x = math.sign(deformationAxisRemappingX) * _allDeformations[i][math.abs(deformationAxisRemappingX) - 1];
				float y = math.sign(deformationAxisRemappingY) * _allDeformations[i][math.abs(deformationAxisRemappingY) - 1];
				float z = math.sign(deformationAxisRemappingZ) * _allDeformations[i][math.abs(deformationAxisRemappingZ) - 1];
				_allDeformations[i] = new float3(x, y, z);
			}
		}
		return _allDeformations;
	}

	public Color[] GetUVZonesPixels()
	{
		if (_uvZonesPixels == null)
		{
			if (DeformationAntiBleedingTextureMap != 0L)
			{
				Texture2D texture = AssetManager.Instance.GetTexture(DeformationAntiBleedingTextureMap);
				_uvZonesPixels = texture.GetPixels();
			}
			else
			{
				_uvZonesPixels = new Color[0];
			}
		}
		return _uvZonesPixels;
	}
}
