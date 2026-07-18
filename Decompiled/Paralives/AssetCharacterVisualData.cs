using System.Collections.Generic;
using UnityEngine;

public class AssetCharacterVisualData
{
	public ulong CurrentSpeciesGUID;

	public ulong CurrentCharacterModelGUID;

	public List<SaveDataCharacterModel> CharacterModels = new List<SaveDataCharacterModel>();

	public List<SaveDataCharacterSpecies> CharacterSpecies = new List<SaveDataCharacterSpecies>();

	public List<SaveDataCharacterGlobalColor> GlobalColors = new List<SaveDataCharacterGlobalColor>();

	private bool _isTextureDirty = true;

	public float CharacterHeight;

	public bool HasComputedCharacterHeightOnce;

	public bool IsTextureDirty
	{
		get
		{
			return _isTextureDirty;
		}
		set
		{
			if (!_isTextureDirty && value)
			{
				TextureRenderQueueIDs.Clear();
			}
			_isTextureDirty = value;
		}
	}

	public Dictionary<string, int> TextureRenderQueueIDs { get; set; } = new Dictionary<string, int>();

	public bool IsAutoEquipedDirty { get; set; } = true;

	public bool IsMeshCompositionDirty { get; set; } = true;

	public bool AreBoneDeformationsDirty { get; set; } = true;

	public CharacterVisualComponentUpdateStatus TextureStatus { get; set; }

	public CharacterVisualComponentUpdateStatus MeshStatus { get; set; }

	public bool WaitToBeRaycast { get; set; }

	public bool IsStandaloneItemsDirty { get; set; } = true;

	public bool IsStandaloneItemsDeformationDirty { get; set; }

	public List<Mesh> NewMeshes { get; set; } = new List<Mesh>();

	public List<Material> NewStandaloneMaterials { get; set; } = new List<Material>();

	public Dictionary<string, Texture> NewTextures { get; set; } = new Dictionary<string, Texture>();

	public int LastGenomeToEquipmentDirtyIndex { get; set; }

	public bool IsCreatedFromGenetics { get; set; }

	public bool HasComputedGlobalColorsFromGenetics { get; set; }

	public Texture2D DebugTexture { get; set; }

	public List<SaveDataCharacterEquipment> AutoEquipedEquipments { get; set; } = new List<SaveDataCharacterEquipment>();

	public List<ulong> CurrentAudioEquipment { get; set; } = new List<ulong>();

	public float CharacterYOffset { get; set; }

	public bool InPhotoMode { get; set; }

	public bool ForThumbnail { get; set; }

	public bool ForMannequin { get; set; }

	public SaveDataCharacterModel CurrentCharacterModel { get; set; }
}
