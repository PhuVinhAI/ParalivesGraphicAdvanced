using System.Collections.Generic;
using Setting;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

public class BedDeformationManager : RequestManagerBase<BedDeformationRequest>
{
	public Dictionary<ItemMeshDeformation, List<ulong>> BedDeformationCharacters;

	private BedDeformation _bedDeformationSetting;

	public static BedDeformationManager Instance { get; private set; }

	public VertexAttributeDescriptor[] Layout { get; set; }

	private void Awake()
	{
		Instance = this;
		Layout = new VertexAttributeDescriptor[4]
		{
			new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3, 0),
			new VertexAttributeDescriptor(VertexAttribute.Normal),
			new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.Float32, 4),
			new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2)
		};
		BedDeformationCharacters = new Dictionary<ItemMeshDeformation, List<ulong>>();
	}

	private void Start()
	{
		_bedDeformationSetting = Settings.Get<BedDeformation>();
		MaxActiveRequestsCount = _bedDeformationSetting.NumberOfBedsToUpdatePerFrame;
	}

	public BedDeformationRequest CreateRequest(Transform objectTransform, Mesh mesh, VerticeData[] verticeData, List<Vector3> bodyLocatorPositions, Vector3 maximumVector, Vector3 minimumVector, float[] deformationValues, float[] heightFactors, bool async = false)
	{
		BedDeformationRequest bedDeformationRequest = new BedDeformationRequest
		{
			ObjectTransform = objectTransform,
			DeformedMesh = mesh,
			VerticeData = verticeData,
			BodyLocatorPositions = new NativeArray<Vector3>(bodyLocatorPositions.ToArray(), Allocator.TempJob),
			MaximumVector = maximumVector,
			MinimumVector = minimumVector,
			DeformationValues = deformationValues,
			HeightFactors = heightFactors,
			Async = async
		};
		RunRequest(bedDeformationRequest);
		return bedDeformationRequest;
	}

	protected override void RunRequest(BedDeformationRequest request)
	{
		if (request.DeformedMesh == null)
		{
			request.Aborted = true;
			request.BodyLocatorPositions.Dispose();
			return;
		}
		request.OriginalVertices = new NativeArray<VerticeData>(request.VerticeData, Allocator.TempJob);
		request.DeformedVertices = new NativeArray<VerticeData>(request.VerticeData, Allocator.TempJob);
		request.Job = new BedDeformationJob
		{
			OriginalVertices = request.OriginalVertices,
			DeformedVertices = request.DeformedVertices,
			BodyLocators = request.BodyLocatorPositions,
			NumberOfLocators = request.BodyLocatorPositions.Length,
			ObjectWorldToLocalMatrix = request.ObjectTransform.worldToLocalMatrix,
			ObjectLocalToWorldMatrix = request.ObjectTransform.localToWorldMatrix,
			XZRadius = _bedDeformationSetting.XZRadius,
			XZInnerRadius = ((_bedDeformationSetting.XZInnerRadius > _bedDeformationSetting.XZRadius) ? _bedDeformationSetting.XZRadius : _bedDeformationSetting.XZInnerRadius),
			YPadding = _bedDeformationSetting.YPadding,
			InfluenceCurvePadding = _bedDeformationSetting.InfluenceCurvePadding,
			BedUnmadeDistance = _bedDeformationSetting.BedUnmadeDistance,
			RightValue = request.DeformationValues[0],
			LeftValue = request.DeformationValues[1],
			MaximumVector = request.MaximumVector,
			MinimumVector = request.MinimumVector,
			RightHeightFactor = request.HeightFactors[0],
			LeftHeightFactor = request.HeightFactors[1]
		};
		request.Handle = request.Job.Schedule(request.OriginalVertices.Length, 4);
		if (!request.Async)
		{
			request.Complete();
		}
	}

	protected override bool IsCompleted(BedDeformationRequest request)
	{
		if (!request.Aborted)
		{
			return request.Handle.IsCompleted;
		}
		return true;
	}

	public void RemoveCharacterOccupationOnBed(ulong characterGUID)
	{
		ItemMeshDeformation itemMeshDeformation = null;
		foreach (ItemMeshDeformation key in BedDeformationCharacters.Keys)
		{
			itemMeshDeformation = key;
			if (BedDeformationCharacters[key].Contains(characterGUID))
			{
				BedDeformationCharacters[key].Remove(characterGUID);
			}
		}
		itemMeshDeformation.RequiresUpdate = true;
	}

	public void StartCharacterGetInBedDeformation(ulong characterGUID, ItemIDAndSlotOption usedItem)
	{
		if (!usedItem.IsSome(out var value))
		{
			return;
		}
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(value.ItemInstanceID);
		if (itemByInstanceID == null)
		{
			return;
		}
		ItemMeshDeformation component = itemByInstanceID.GetComponent<ItemMeshDeformation>();
		if (!(component == null))
		{
			if (!BedDeformationCharacters.ContainsKey(component))
			{
				BedDeformationCharacters.Add(component, new List<ulong>());
			}
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(characterGUID);
			if (characterByGUID != null && value.ItemSlotGUID.Count != 0)
			{
				BedDeformation bedDeformation = Settings.Get<BedDeformation>();
				ContextData data = new ContextData
				{
					CharacterGUID = characterGUID,
					ItemInstanceID = value.ItemInstanceID
				};
				int num = (ContextEvaluationManager.Instance.Evaluate(bedDeformation.UsingLeftBedSideContextRequirement, data) ? 1 : 0);
				BedDeformationSlotData obj = component.OccupiedItemSlotData[num];
				Logger<BedDeformationManager>.GetLogger()?.LogMsg($"Adding character {characterGUID} in bed deformation, on side {num}", "StartCharacterGetInBedDeformation", 159, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Items\\Managers\\BedDeformationManager.cs");
				obj.CharacterGUID = characterByGUID.GUID;
				obj.InUse = true;
				obj.State = BedDeformationSlotState.GetInDelayStart;
				obj.HeightState = BedHeightDeformationSlotState.StartDelay;
				obj.AnimationStartTime = Time.time;
				obj.AnimationHeightStartTime = Time.time;
				(AssetManager.Instance.GetAsset(itemByInstanceID.LotPlacedOnGUID) as AssetLot).IsSaveDirty = true;
			}
		}
	}

	public void StartAnimateRemoveCharacterInBedDeformation(ulong characterGUID, int itemInstanceID)
	{
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(itemInstanceID);
		if (itemByInstanceID == null)
		{
			return;
		}
		ItemMeshDeformation component = itemByInstanceID.GetComponent<ItemMeshDeformation>();
		if (component == null)
		{
			return;
		}
		if (!BedDeformationCharacters.ContainsKey(component))
		{
			BedDeformationCharacters.Add(component, new List<ulong>());
		}
		if (CharacterManager.Instance.GetCharacterByGUID(characterGUID) == null)
		{
			return;
		}
		BedDeformationSlotData[] occupiedItemSlotData = component.OccupiedItemSlotData;
		foreach (BedDeformationSlotData bedDeformationSlotData in occupiedItemSlotData)
		{
			if (bedDeformationSlotData != null && bedDeformationSlotData.CharacterGUID == characterGUID)
			{
				bedDeformationSlotData.State = BedDeformationSlotState.AnimateCharacterGetOutOpening;
				bedDeformationSlotData.HeightState = BedHeightDeformationSlotState.EndDelay;
				bedDeformationSlotData.AnimationStartTime = Time.time;
				bedDeformationSlotData.AnimationHeightStartTime = Time.time;
			}
		}
		(AssetManager.Instance.GetAsset(itemByInstanceID.LotPlacedOnGUID) as AssetLot).IsSaveDirty = true;
	}

	public void OnCharacterGetOut(ItemMeshDeformation itemBedDeformation, ulong characterGUID)
	{
		if (itemBedDeformation != null && BedDeformationCharacters[itemBedDeformation].Count == 0)
		{
			BedDeformationCharacters.Remove(itemBedDeformation);
		}
	}
}
