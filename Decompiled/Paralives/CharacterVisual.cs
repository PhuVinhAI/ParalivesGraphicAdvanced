using System.Collections.Generic;
using Setting;
using UnityEngine;

public class CharacterVisual : MonoBehaviour
{
	public bool IsInEdition;

	private GameObject _rigRoot;

	private GameObject _meshObject;

	private List<SkinnedMeshRenderer> _standaloneSkinnedMeshRenderers = new List<SkinnedMeshRenderer>();

	private SkinnedMeshRenderer _skinnedMeshRenderer;

	private Material _material;

	private HybridPlayer _inEditionHybridPlayer;

	private CharacterClothPhysics _clothPhysics;

	private Transform[] _bones;

	public bool IsVisible { get; private set; } = true;

	public bool IsVisibilityDirty { get; set; } = true;

	public CharacterSelectionObject SelectionObject { get; set; }

	public bool MeshSetOnce { get; private set; }

	public ulong CharacterGUID { get; set; }

	public Material HighlightMaterial { get; set; }

	public CharacterAnimator CharacterAnimator { get; set; }

	public ProceduralAnimator ProceduralAnimator { get; set; }

	public Dictionary<string, BoneTransform> BoneTransformByName { get; set; }

	public List<(ulong locatorGUID, Vector3 deformation)> LocatorDeformations { get; set; } = new List<(ulong, Vector3)>();

	public Texture SkinAlbedoTexture { get; private set; }

	public Texture SkinNormalTexture { get; private set; }

	public Texture SkinSmoothnessTexture { get; private set; }

	public Dictionary<string, Texture> TextureDictionary { get; private set; } = new Dictionary<string, Texture>();

	public Renderer Renderer => _skinnedMeshRenderer;

	public Mesh Mesh
	{
		get
		{
			if (Renderer == null)
			{
				return null;
			}
			return _skinnedMeshRenderer.sharedMesh;
		}
	}

	public List<GameObject> StandaloneMeshObjects { get; private set; } = new List<GameObject>();

	public bool IsFakePhotoModeModel { get; set; }

	public CensoredRectangleVisual CensoredRectangleVisual { get; private set; }

	public float RigRootScale
	{
		get
		{
			if (!(_rigRoot == null))
			{
				return _rigRoot.transform.localScale.y;
			}
			return 1f;
		}
	}

	public Vector3 RootScale { get; set; } = Vector3.one;

	public Dictionary<ulong, List<ParticleEffectInstance>> ParticlesOnCharacter { get; set; } = new Dictionary<ulong, List<ParticleEffectInstance>>();

	public HybridPlayer InEditionHybridPlayer
	{
		get
		{
			if (!IsInEdition)
			{
				return null;
			}
			if (_inEditionHybridPlayer == null)
			{
				_inEditionHybridPlayer = GetComponentInParent<HybridPlayer>();
			}
			return _inEditionHybridPlayer;
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(CharacterGUID);
		if (character == null || character.IsDummy || character.DoNotLoadVisual)
		{
			return;
		}
		Debug.DrawLine(character.Data.Position, character.Data.Position + Vector3.up * 0.3f, Color.white);
		Debug.DrawLine(base.transform.position, base.transform.position + base.transform.forward * 0.5f, Color.white);
		if (character.Data.CurrentTownAutonomyWalkPath != null && character.Data.CurrentTownAutonomyWalkPath.Count > 0)
		{
			Vector3 vector = Vector3.up * 2f;
			Gizmos.color = Color.cyan;
			AssetCharacterTownAutonomyWalkPaths assetCharacterTownAutonomyWalkPaths = character.Data.CurrentTownAutonomyWalkPath[0];
			Gizmos.DrawWireSphere(Vector3.Lerp(assetCharacterTownAutonomyWalkPaths.From, assetCharacterTownAutonomyWalkPaths.To, assetCharacterTownAutonomyWalkPaths.Progress) + vector, 0.3f);
			for (int i = 0; i < character.Data.CurrentTownAutonomyWalkPath.Count; i++)
			{
				Vector3 vector2 = vector + Vector3.up * 0.1f * i;
				AssetCharacterTownAutonomyWalkPaths assetCharacterTownAutonomyWalkPaths2 = character.Data.CurrentTownAutonomyWalkPath[i];
				Gizmos.DrawLine(assetCharacterTownAutonomyWalkPaths2.From + vector2, assetCharacterTownAutonomyWalkPaths2.To + vector2);
				if (assetCharacterTownAutonomyWalkPaths2.ProgressStart > 0f)
				{
					Gizmos.color = Color.yellow;
					Gizmos.DrawWireSphere(Vector3.Lerp(assetCharacterTownAutonomyWalkPaths2.From, assetCharacterTownAutonomyWalkPaths2.To, assetCharacterTownAutonomyWalkPaths2.ProgressStart) + vector2, 0.2f);
				}
				if (assetCharacterTownAutonomyWalkPaths2.ProgressTarget < 1f)
				{
					Gizmos.color = Color.green;
					Gizmos.DrawWireSphere(Vector3.Lerp(assetCharacterTownAutonomyWalkPaths2.From, assetCharacterTownAutonomyWalkPaths2.To, assetCharacterTownAutonomyWalkPaths2.ProgressTarget) + vector2, 0.2f);
				}
			}
		}
		CharacterPathfindingData pathfindingData = AssetManager.Instance.GetCharacter(CharacterGUID).Data.PathfindingData;
		if (pathfindingData != null && pathfindingData.PathNodesSegments != null && pathfindingData.PathNodesSegments.Count > 0)
		{
			int num = 0;
			Gizmos.color = Color.yellow;
			Gizmos.DrawSphere(pathfindingData.PathStartingPosition, 0.1f);
			Gizmos.DrawLine(pathfindingData.PathStartingPosition, pathfindingData.PathStartingPosition + Vector3.up);
			for (int j = 0; j < pathfindingData.PathNodesSegments.Count; j++)
			{
				PathNodesSegment pathNodesSegment = pathfindingData.PathNodesSegments[j];
				Vector3 vector3 = pathNodesSegment.StartPosition;
				for (int k = 0; k < pathNodesSegment.Nodes.Count; k++)
				{
					num++;
					if (j < pathfindingData.CurrentNodesSegmentIndex)
					{
						Gizmos.color = Color.green;
					}
					else if (j == pathfindingData.CurrentNodesSegmentIndex)
					{
						if (k < pathfindingData.CurrentPoint)
						{
							Gizmos.color = new Color(0.5f, 1f, 0f);
						}
						else if (k == pathfindingData.CurrentPoint)
						{
							Gizmos.color = Color.yellow;
						}
						else
						{
							Gizmos.color = new Color(1f, 0.5f, 0.1f);
						}
					}
					else
					{
						Gizmos.color = Color.red;
					}
					PathNode pathNode = pathNodesSegment.Nodes[k];
					Gizmos.DrawLine(vector3, pathNode.Position);
					if (pathNode.Link.NavMeshLinkType == NavMeshLinkType.Walk)
					{
						Gizmos.color = new Color(0f, 0.7f, 1f, 1f);
					}
					else
					{
						Gizmos.color = Color.cyan;
					}
					Gizmos.DrawSphere(pathNode.Position, 0.1f);
					if (pathNode.IsTownAutonomyPoint)
					{
						Gizmos.DrawLine(pathNode.Position, pathNode.Position + Vector3.up * 0.9f);
					}
					else
					{
						Gizmos.DrawLine(pathNode.Position, pathNode.Position + Vector3.up * 0.5f);
					}
					vector3 = pathNode.Position;
				}
			}
		}
		foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
		{
			if (item.State != AssetCharacterDataInteractionState.Running)
			{
				continue;
			}
			if (item.TargetItem.IsSome(out var value))
			{
				ItemManager.Instance.GetItemByInstanceID(value.ItemInstanceID);
				Gizmos.color = Color.cyan;
				Gizmos.DrawSphere(value.LocatorPosition, 0.1f);
				Gizmos.DrawLine(value.LocatorPosition, value.LocatorPosition + Quaternion.Euler(0f, value.LocatorRotation, 0f) * Vector3.forward);
				if (value.ItemSlotGUID.Count > 0)
				{
					Settings.Get<ItemSlots>().GetSlotDisplayName(value.ItemSlotGUID[0]);
				}
			}
			if (item.UsedItem.IsSome(out var value2))
			{
				ItemManager.Instance.GetItemByInstanceID(value2.ItemInstanceID);
				Gizmos.color = Color.blue;
				Gizmos.DrawSphere(value2.LocatorPosition, 0.1f);
				Gizmos.DrawLine(value2.LocatorPosition, value2.LocatorPosition + Quaternion.Euler(0f, value2.LocatorRotation, 0f) * Vector3.forward);
				if (value2.ItemSlotGUID.Count > 0)
				{
					Settings.Get<ItemSlots>().GetSlotDisplayName(value2.ItemSlotGUID[0]);
				}
			}
		}
	}

	public void SetVisibility(bool visible)
	{
		if (visible == IsVisible && !IsVisibilityDirty)
		{
			return;
		}
		IsVisible = visible;
		IsVisibilityDirty = false;
		if (CharacterAnimator != null)
		{
			CharacterAnimator.SetRaycastPrimitiveActive(visible);
		}
		if (_skinnedMeshRenderer != null)
		{
			_skinnedMeshRenderer.gameObject.SetActive(visible);
		}
		if (StandaloneMeshObjects != null)
		{
			foreach (GameObject standaloneMeshObject in StandaloneMeshObjects)
			{
				standaloneMeshObject.gameObject.SetActive(visible);
			}
		}
		if (SelectionObject != null)
		{
			SelectionObject.Renderer.enabled = visible;
		}
		if (CensoredRectangleVisual != null)
		{
			CensoredRectangleVisual.SetVisibility(visible);
		}
		if (ParticlesOnCharacter == null || ParticlesOnCharacter.Count <= 0)
		{
			return;
		}
		foreach (List<ParticleEffectInstance> value in ParticlesOnCharacter.Values)
		{
			foreach (ParticleEffectInstance item in value)
			{
				item.GameObject.SetActive(visible);
			}
		}
	}

	public void SetHovered(bool hovered)
	{
		if (!(_material == null) && !(_skinnedMeshRenderer == null) && Settings.Get<Cursors>().EnableMouseOverEffects)
		{
			Material characterOutlineMaterial = OutlineManager.Instance.GetCharacterOutlineMaterial(hovered);
			if (characterOutlineMaterial != null)
			{
				_skinnedMeshRenderer.materials = new Material[2] { _material, characterOutlineMaterial };
			}
			else
			{
				_skinnedMeshRenderer.materials = new Material[1] { _material };
			}
		}
	}

	public void SetMesh(Mesh mesh)
	{
		ulong currentCharacterModelGUID = AssetManager.Instance.GetCharacter(CharacterGUID).Data.CurrentCharacterModelGUID;
		CharacterModels characterModels = Settings.Get<CharacterModels>();
		CharacterModel modelByGUID = characterModels.GetModelByGUID(currentCharacterModelGUID);
		ulong assetRigGUID = modelByGUID.AssetRigGUID;
		AssetRig assetRig = (AssetRig)AssetManager.Instance.GetAsset(assetRigGUID);
		bool flag = assetRig != null;
		if (_meshObject == null)
		{
			_material = MaterialBuilder.Init().WithShaderDefiner(modelByGUID.ShaderDefiner).BuildNew();
			if (modelByGUID.ShaderParameters != null)
			{
				MaterialCreationUtils.ApplyShaderParameters(ref _material, modelByGUID.ShaderParameters);
			}
			foreach (KeyValuePair<string, Texture> item in TextureDictionary)
			{
				_material.SetTexture(item.Key, item.Value);
			}
			_meshObject = new GameObject("CharacterMesh");
			_meshObject.transform.parent = base.transform;
			_meshObject.transform.localPosition = Vector3.zero;
			_meshObject.layer = HybridReferences.Instance.LayerCharacterVisual;
			_skinnedMeshRenderer = _meshObject.AddComponent<SkinnedMeshRenderer>();
			List<Material> list = new List<Material> { _material };
			if (flag && _rigRoot == null)
			{
				_rigRoot = Object.Instantiate(assetRig.Rig, base.transform);
				_rigRoot.name = _rigRoot.name.Replace("(Clone)", "");
				BoneTransformByName = new Dictionary<string, BoneTransform>();
				_bones = new Transform[assetRig.BoneNames.Length];
				FillBoneTransformArrayRecursive(assetRig.BoneNames, _bones, _rigRoot.transform);
				_skinnedMeshRenderer.bones = _bones;
				_skinnedMeshRenderer.rootBone = _rigRoot.transform;
				_skinnedMeshRenderer.updateWhenOffscreen = true;
				CharacterAnimator = base.gameObject.AddComponent<CharacterAnimator>();
				CharacterAnimator.InitAnimator(this, _rigRoot);
				ProceduralAnimator = base.gameObject.AddComponent<ProceduralAnimator>();
				ProceduralAnimator.InitProceduralAnimator(this, _rigRoot);
				CharacterManager.Instance.CharactersToDeformBones.AddUnique(this);
				_clothPhysics = _rigRoot.AddComponent<CharacterClothPhysics>();
				_clothPhysics.CharacterVisual = this;
				CensoredRectangleVisual = _rigRoot.AddComponent<CensoredRectangleVisual>();
				CensoredRectangleVisual.CharacterVisual = this;
			}
			if (IsInEdition)
			{
				HighlightMaterial = new Material(HybridReferences.Instance.HighlightMaterial);
				HighlightMaterial.mainTexture = AssetManager.Instance.GetTexture(modelByGUID.HighlightTextureMapGUID);
				if (!characterModels.DisableCharacterHighlight)
				{
					list.Add(HighlightMaterial);
				}
				CharacterAnimator.SetModeTimeToUnscaled();
			}
			_skinnedMeshRenderer.sharedMaterials = list.ToArray();
		}
		if (_skinnedMeshRenderer.sharedMesh != null)
		{
			Object.Destroy(_skinnedMeshRenderer.sharedMesh);
		}
		_skinnedMeshRenderer.sharedMesh = mesh;
		_skinnedMeshRenderer.localBounds = mesh.bounds;
		MeshSetOnce = true;
	}

	public void UpdateStandaloneEquipments(ulong characterModelGUID, List<Mesh> newMeshes, List<Material> newMaterials)
	{
		CharacterModel modelByGUID = Settings.Get<CharacterModels>().GetModelByGUID(characterModelGUID);
		AssetRig assetRig = (AssetRig)AssetManager.Instance.GetAsset(modelByGUID.AssetRigGUID);
		for (int i = 0; i < newMeshes.Count; i++)
		{
			if (StandaloneMeshObjects.Count <= i)
			{
				GameObject gameObject = new GameObject("StandaloneItem");
				StandaloneMeshObjects.Add(gameObject);
				SkinnedMeshRenderer item = gameObject.AddComponent<SkinnedMeshRenderer>();
				_standaloneSkinnedMeshRenderers.Add(item);
			}
		}
		for (int num = StandaloneMeshObjects.Count - 1; num >= newMeshes.Count; num--)
		{
			Object.Destroy(StandaloneMeshObjects[num]);
			StandaloneMeshObjects.RemoveAt(num);
			_standaloneSkinnedMeshRenderers.RemoveAt(num);
		}
		for (int j = 0; j < StandaloneMeshObjects.Count; j++)
		{
			newMeshes[j].bindposes = assetRig.BindPoses;
			StandaloneMeshObjects[j].transform.parent = base.transform;
			StandaloneMeshObjects[j].transform.localPosition = Vector3.zero;
			_standaloneSkinnedMeshRenderers[j].bones = _bones;
			_standaloneSkinnedMeshRenderers[j].rootBone = _rigRoot.transform;
			_standaloneSkinnedMeshRenderers[j].sharedMesh = newMeshes[j];
			_standaloneSkinnedMeshRenderers[j].localBounds = newMeshes[j].bounds;
			_standaloneSkinnedMeshRenderers[j].material = newMaterials[j];
			_standaloneSkinnedMeshRenderers[j].updateWhenOffscreen = true;
		}
	}

	public void AddPhotoModeStandaloneItem(GameObject standaloneItem)
	{
		GameObject obj = Object.Instantiate(standaloneItem);
		obj.transform.SetParent(base.transform);
		obj.transform.localPosition = Vector3.zero;
		SkinnedMeshRenderer component = obj.GetComponent<SkinnedMeshRenderer>();
		component.bones = _bones;
		component.rootBone = _rigRoot.transform;
	}

	private void FillBoneTransformArrayRecursive(string[] boneNames, Transform[] bones, Transform currentHierarchyObject)
	{
		for (int i = 0; i < boneNames.Length; i++)
		{
			if (boneNames[i] == currentHierarchyObject.name)
			{
				bones[i] = currentHierarchyObject;
				break;
			}
		}
		BoneTransformByName.Add(currentHierarchyObject.name, new BoneTransform
		{
			Transform = currentHierarchyObject,
			DefaultLocalPosition = currentHierarchyObject.localPosition,
			DefaultLocalEulerAngle = currentHierarchyObject.localEulerAngles,
			DefaultLocalScale = currentHierarchyObject.localScale,
			DefaultWorldPosition = currentHierarchyObject.position - _rigRoot.transform.position
		});
		for (int j = 0; j < currentHierarchyObject.childCount; j++)
		{
			FillBoneTransformArrayRecursive(boneNames, bones, currentHierarchyObject.GetChild(j));
		}
	}

	public void SetSkinTexture(string parameter, Texture texture)
	{
		if (TextureDictionary.ContainsKey(parameter) && TextureDictionary[parameter] != null)
		{
			Object.Destroy(TextureDictionary[parameter]);
		}
		TextureDictionary[parameter] = texture;
		if (_material != null)
		{
			_material.SetTexture(parameter, texture);
		}
	}

	private void OnDestroy()
	{
		if (_material != null)
		{
			Object.Destroy(_material);
		}
		foreach (KeyValuePair<string, Texture> item in TextureDictionary)
		{
			Object.Destroy(item.Value);
		}
		TextureDictionary.Clear();
		CharacterManager.Instance.CharactersToDeformBones.Remove(this);
	}

	public void ResetObjects()
	{
		if (_meshObject != null)
		{
			Object.Destroy(_meshObject);
			_meshObject = null;
		}
		if (_rigRoot != null)
		{
			Object.Destroy(_rigRoot);
			_rigRoot = null;
		}
		if (CharacterAnimator != null)
		{
			Object.Destroy(CharacterAnimator);
			CharacterAnimator = null;
		}
		if (ProceduralAnimator != null)
		{
			Object.Destroy(ProceduralAnimator);
			ProceduralAnimator = null;
		}
		if (SelectionObject != null)
		{
			Object.Destroy(SelectionObject.gameObject);
			SelectionObject = null;
		}
		CharacterManager.Instance.CharactersToDeformBones.Remove(this);
	}
}
