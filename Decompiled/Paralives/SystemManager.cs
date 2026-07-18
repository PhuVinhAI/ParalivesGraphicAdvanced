using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Setting;
using UnityEngine;

public class SystemManager : MonoBehaviour
{
	public readonly Dictionary<Type, long> SystemExecutionTimeInTicks = new Dictionary<Type, long>();

	public readonly Dictionary<Type, long> SystemMemoryAllocation = new Dictionary<Type, long>();

	private readonly Stopwatch _stopwatch = new Stopwatch();

	private long _totalMemoryBefore;

	private int _lastFrameIndex;

	public static SystemManager Instance;

	public List<ParaSystemBase> SystemsToUpdate = new List<ParaSystemBase>();

	public bool CalculateSystemExecutionTimes { get; set; }

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		RegisterSystem<UpdateLoggers>(State.All);
		RegisterSystem<DirtyZonesEvent>(State.All);
		RegisterSystem<AdvanceTime>(State.Game);
		RegisterSystem<UpdateCharacterHouseholdStatus>(State.Game);
		RegisterSystem<UpdateCharacterParticlesFromRequirement>(State.Game);
		RegisterSystem<UpdateCharacterStatusEffects>(State.Game);
		RegisterSystem<UpdateGizmos>(State.All);
		RegisterPlayerSystem<CheckIfPlayerActionsAreBlockedByUIWindow>(State.Game);
		RegisterPlayerSystem<UpdateUndoRedo>(State.Game);
		RegisterPlayerSystem<StartResizeItem>(State.Game);
		RegisterPlayerSystem<StartScaleItem>(State.Game);
		RegisterPlayerSystem<RaycastSystem>(State.Game);
		RegisterPlayerSystem<StartMoveSegment>(State.Game);
		RegisterPlayerSystem<StartRaiseSegment>(State.Game);
		RegisterPlayerSystem<UpdateRaiseSegment>(State.Game);
		RegisterPlayerSystem<StartNewPlatform>(State.Game);
		RegisterPlayerSystem<UpdateNewPlatform>(State.Game);
		RegisterPlayerSystem<StartMovePlatform>(State.Game);
		RegisterPlayerSystem<UpdateMovePlatform>(State.Game);
		RegisterPlayerSystem<UpdateHover>(State.Game);
		RegisterPlayerSystem<UpdateSelect>(State.Game);
		RegisterPlayerSystem<EndNewPlatform>(State.Game);
		RegisterPlayerSystem<EndMovePlatform>(State.Game);
		RegisterPlayerSystem<UpdateDrawSelectionBox>(State.Game);
		RegisterPlayerSystem<UpdateDisabledVisibleVerticalSections>(State.Game);
		RegisterPlayerSystem<UpdateDisabledVisiblePlatforms>(State.Game);
		RegisterPlayerSystem<UpdatePipetteMode>(State.Game);
		RegisterPlayerSystem<UpdatePaintMode>(State.Game);
		RegisterPlayerSystem<UpdateFenceReplacementMode>(State.Game);
		RegisterPlayerSystem<UpdateBulldozerMode>(State.Game);
		RegisterPlayerSystem<UpdateBulldozerModePriceLabel>(State.Game);
		RegisterPlayerSystem<EndRaiseSegment>(State.Game);
		RegisterPlayerSystem<EndMoveSegment>(State.Game);
		RegisterPlayerSystem<UpdateKeyboardShortcuts>(State.All);
		RegisterPlayerSystem<UpdateCurrentLayer>(State.Loading | State.Game);
		RegisterPlayerSystem<UpdateMoveRotateCharacterInPhotoMode>(State.Game);
		RegisterPlayerSystem<UpdateCharacterCreatorScene>(State.Game);
		RegisterSystem<UpdateSocialCluster>(State.Game);
		RegisterSystem<UpdateSocialClusterDebugger>(State.Game);
		RegisterPlayerSystem<UpdateRightClickShortcut>(State.Game);
		RegisterSystem<UpdateCharacterInteractions>(State.Game);
		RegisterSystem<UpdateCharacterActions>(State.Game);
		RegisterSystem<UpdateCharacterLocomotion>(State.Game);
		RegisterSystem<UpdateCharacterMoveToItemLocator>(State.Game);
		RegisterSystem<UpdateDoorIsOnItemState>(State.Game);
		RegisterSystem<UpdateCharacterVisualLoaded>(State.Loading | State.Game);
		RegisterSystem<UpdateCharacterPositionRotationAndVisibility>(State.Loading | State.Game);
		RegisterSystem<UpdateCharacterCarrying>(State.Game);
		RegisterSystem<FindCurrentLotAndZoneOfCharacters>(State.Game);
		RegisterSystem<StartCharacterAnimationsBasedOnCurrentActions>(State.Game);
		RegisterSystem<UpdateCharacterAnimationsBasedOnCurrentActions>(State.Game);
		RegisterSystem<UpdateCharacterRiggingConstraints>(State.Game);
		RegisterSystem<UpdateLookAtTarget>(State.Game);
		RegisterSystem<UpdateCharacterCreatorAnimations>(State.Game);
		RegisterSystem<UpdateCharacterAutonomy>(State.Game);
		RegisterSystem<UpdateCharacterSkillProgressArrows>(State.Game);
		RegisterSystem<UpdateCharacterBoneDeformations>(State.Game);
		RegisterSystem<UpdateCharacterBedDeformation>(State.Game);
		RegisterSystem<UpdateActiveCharacterAuras>(State.Game);
		RegisterSystem<CreateCharacterAnimationItems>(State.Game);
		RegisterSystem<UpdateCharacterAnimationItems>(State.Game);
		RegisterSystem<DestroyCharacterAnimationItems>(State.Game);
		RegisterSystem<UpdateSocialGroupActivity>(State.Game);
		RegisterSystem<UpdateSocialGroups>(State.Game);
		RegisterSystem<UpdateCharacterRelationships>(State.Game);
		RegisterSystem<UpdateTogetherEnergy>(State.Game);
		RegisterSystem<UpdateGroupRelationships>(State.Game);
		RegisterSystem<UpdateCharacterWants>(State.Game);
		RegisterSystem<UpdateCharacterGrowingUp>(State.Game);
		RegisterSystem<UpdateCharacterPregnancy>(State.Game);
		RegisterSystem<UpdateCharacterSchoolEnrollment>(State.Game);
		RegisterSystem<UpdateCharacterOccupations>(State.Game);
		RegisterSystem<UpdateCharacterDynamicBodySliderChange>(State.Game);
		RegisterSystem<GenerateMail>(State.Game);
		RegisterSystem<GenerateNewspaper>(State.Game);
		RegisterSystem<UpdatePathRenderer>(State.Game);
		RegisterSystem<ChangeItemTextEvent>(State.All);
		RegisterSystem<UpdateSpawnTownies>(State.Game);
		RegisterPlayerSystem<UpdateGameUI>(State.All);
		RegisterPlayerSystem<UpdateMainMenu>(State.All);
		RegisterPlayerSystem<UpdateUICharacterCreator>(State.Game);
		RegisterPlayerSystem<UpdateOpenTranslationEditingPopup>(State.All);
		RegisterPlayerSystem<UpdateOpenSettingReferenceSearchPopup>(State.All);
		RegisterPlayerSystem<UpdateOpenPriceEditingPopup>(State.All);
		RegisterPlayerSystem<UpdateSelectedSegmentUI>(State.Game);
		RegisterPlayerSystem<UpdateSelectedPlatformUI>(State.Game);
		RegisterSystem<Back>(State.All);
		RegisterSystem<UpdateSelectedCharacterOnStart>(State.Game);
		RegisterSystem<UpdateCharacterHeight>(State.Game);
		RegisterSystem<UpdateCharacterSelector>(State.Game);
		RegisterSystem<UpdateCharacterVisualMesh>(State.Loading | State.Game);
		RegisterSystem<UpdateCharacterVisualTexture>(State.Loading | State.Game);
		RegisterSystem<UpdateCharacterVisualCombineMeshTexture>(State.Loading | State.Game);
		RegisterSystem<UpdateCharacterEquipmentFromGenome>(State.Game);
		RegisterPlayerSystem<UpdateCharacterHighlightZone>(State.Game);
		RegisterSystem<UpdateCharacterLocatorWidget>(State.Game);
		RegisterPlayerSystem<UnloadEquipmentTextures>(State.Game);
		RegisterPlayerSystem<CreateNodeCursor>(State.Game);
		RegisterPlayerSystem<UpdateNodeCursor>(State.Game);
		RegisterPlayerSystem<UpdateMoveSegment>(State.Game);
		RegisterPlayerSystem<CreateNodeCursorExtensionLines>(State.Game);
		RegisterPlayerSystem<UpdateTerrainCursor>(State.Game);
		RegisterSystem<SetMovementRotationScaleWidgetTargetEvent>(State.All);
		RegisterPlayerSystem<UpdateMovementRotationScaleWidget>(State.Game);
		RegisterPlayerSystem<UpdateMovementRotationScaleWidgetInPrefabEditor>(State.Game);
		RegisterPlayerSystem<UpdateItemAlignmentLinesWidget>(State.Game);
		RegisterPlayerSystem<CreateItemScaleWidget>(State.Game);
		RegisterPlayerSystem<CreateItemResizeWidget>(State.Game);
		RegisterPlayerSystem<CreatePlacementSlotWidget>(State.Game);
		RegisterPlayerSystem<CreateChairSlotWidget>(State.Game);
		RegisterSystem<UpdateDirtyWidgetMaterials>(State.Game);
		RegisterPlayerSystem<CreateVisualNodeCircle>(State.Game);
		RegisterPlayerSystem<UpdateVisualNodeCircle>(State.Game);
		RegisterPlayerSystem<DestroyVisualNodeCircle>(State.Game);
		RegisterPlayerSystem<UpdateRaiseSegmentWidget>(State.Game);
		RegisterPlayerSystem<UpdateMoveWallWidget>(State.Game);
		RegisterPlayerSystem<UpdateNewPlatformWidget>(State.Game);
		RegisterPlayerSystem<UpdateMovePlatformWidget>(State.Game);
		RegisterPlayerSystem<UpdatePrefabEditorIconWidgets>(State.Game);
		RegisterPlayerSystem<UpdatePointLightRadiusWidget>(State.Game);
		RegisterPlayerSystem<UpdateSpotLightRangeWidget>(State.Game);
		RegisterPlayerSystem<UpdatePlacementSlotWidget>(State.Game);
		RegisterPlayerSystem<UpdateChairSlotWidget>(State.Game);
		RegisterPlayerSystem<StartMoveLot>(State.Game);
		RegisterPlayerSystem<UpdateMoveLot>(State.Game);
		RegisterPlayerSystem<EndMoveLot>(State.Game);
		RegisterPlayerSystem<CancelMoveLot>(State.Game);
		RegisterSystem<RotateLotEvent>(State.All);
		RegisterSystem<UpdateItemOnWall>(State.Loading | State.Game);
		RegisterPlayerSystem<UpdateNodeSegmentSnappability>(State.Loading | State.Game);
		RegisterSystem<UpdateDirtyLotPerimeterNodeVisibilities>(State.Loading | State.Game);
		RegisterPlayerSystem<CancelCreateSegment>(State.Loading | State.Game);
		RegisterPlayerSystem<StartCreateSegment>(State.Loading | State.Game);
		RegisterPlayerSystem<CreateAngleSnaps>(State.Loading | State.Game);
		RegisterPlayerSystem<UpdateCreateSegmentCurved>(State.Loading | State.Game);
		RegisterPlayerSystem<CheckToReplaceSegment>(State.Loading | State.Game);
		RegisterPlayerSystem<EndCreateSegment>(State.Loading | State.Game);
		RegisterSystem<UpdateDirtySegmentPoints>(State.Loading | State.Game);
		RegisterPlayerSystem<UpdateCreateSegment>(State.Loading | State.Game);
		RegisterSystem<UpdateWallSplits>(State.Loading | State.Game);
		RegisterSystem<UpdateDirtyFenceNodes>(State.Loading | State.Game);
		RegisterSystem<UpdateWallModeVisibility>(State.Loading | State.Game);
		RegisterPlayerSystem<UpdateCheckSegmentsCameraVisibility>(State.Loading | State.Game);
		RegisterSystem<UpdateDirtySegmentVisibilities>(State.Loading | State.Game);
		RegisterPlayerSystem<UpdateSegmentAngleWidget>(State.Loading | State.Game);
		RegisterPlayerSystem<UpdateWallSnappingToCurvedWallBelow>(State.Loading | State.Game);
		RegisterSystem<UpdateZones>(State.Loading | State.Game);
		RegisterSystem<UpdateClusters>(State.Loading | State.Game);
		RegisterSystem<UpdateTerrainChunk>(State.Loading | State.Game);
		RegisterSystem<UpdateTerrainFootprint>(State.Loading | State.Game);
		RegisterSystem<UpdateWallZones>(State.Loading | State.Game);
		RegisterSystem<UpdateLayerVisibility>(State.Loading | State.Game);
		RegisterPlayerSystem<UpdateTownMap>(State.Game);
		RegisterSystem<UpdateDirtyPlatformMeshes>(State.Loading | State.Game);
		RegisterSystem<UpdateDirtyPlatformMaterials>(State.Loading | State.Game);
		RegisterSystem<UpdateDirtyPlatformVisibilities>(State.Loading | State.Game);
		RegisterPlayerSystem<CancelMoveSegment>(State.Loading | State.Game);
		RegisterPlayerSystem<UpdateToBeSelectedPlatformToFloorAbove>(State.Loading | State.Game);
		RegisterPlayerSystem<UpdateWallCollidersForItemPlacement>(State.Loading | State.Game);
		RegisterPlayerSystem<UpdateSetMolding>(State.Loading | State.Game);
		RegisterSystem<UpdateDirtyMoldingMaterials>(State.Loading | State.Game);
		RegisterSystem<SpawnStars>(State.Game);
		RegisterSystem<UpdateStarOrbit>(State.Game);
		RegisterSystem<UpdateSkybox>(State.Game);
		RegisterSystem<UpdateSunbeams>(State.Game);
		RegisterPlayerSystem<StartOffsetItem>(State.Game);
		RegisterPlayerSystem<UpdateOffsetItem>(State.Game);
		RegisterPlayerSystem<EndOffsetItem>(State.Game);
		RegisterPlayerSystem<UpdateItemRotationWidget>(State.Game);
		RegisterPlayerSystem<UpdateItemMoveWidget>(State.Game);
		RegisterPlayerSystem<StartMoveItem>(State.Game);
		RegisterPlayerSystem<StartRotateItem>(State.Game);
		RegisterPlayerSystem<EndMoveItem>(State.Game);
		RegisterPlayerSystem<EndRotateItem>(State.Game);
		RegisterPlayerSystem<CreateItemOffsetLineWidget>(State.Game);
		RegisterPlayerSystem<UpdateItemOffsetLineWidget>(State.Game);
		RegisterPlayerSystem<EndScaleItem>(State.Game);
		RegisterPlayerSystem<EndResizeItem>(State.Game);
		RegisterPlayerSystem<CancelResizeOrScaleItem>(State.Game);
		RegisterPlayerSystem<CancelMoveItem>(State.Game);
		RegisterSystem<UpdateAnimateItem>(State.Game);
		RegisterPlayerSystem<UpdateItemLocatorWidget>(State.Game);
		RegisterPlayerSystem<UpdateItemSlotWidget>(State.Game);
		RegisterPlayerSystem<UpdateCheckItemsForCameraVisibility>(State.Game);
		RegisterSystem<UpdateItemStatesWithTimer>(State.Loading | State.Game);
		RegisterSystem<UpdateItemsWithContextRequirements>(State.Loading | State.Game);
		RegisterSystem<UpdateItemsWithItemStateEffectBasedOnItemSize>(State.Loading | State.Game);
		RegisterSystem<UpdateParticlesOnItemsAndCharacters>(State.Game);
		RegisterSystem<UpdateItemStateLerp>(State.Game);
		RegisterSystem<UpdateBrokenItemsToSpawnPuddles>(State.Game);
		RegisterPlayerSystem<UpdateItemStateAnimation>(State.Game);
		RegisterSystem<UpdateActiveItemAuras>(State.Game);
		RegisterSystem<SpreadFireFromItemToCharacters>(State.Game);
		RegisterSystem<UpdateItemsOnFire>(State.Game);
		RegisterSystem<UpdateActiveAudioUnits>(State.All);
		RegisterSystem<UpdateItemActiveAudioUnitsPosition>(State.All);
		RegisterSystem<UpdateItemStateAudioTimers>(State.Game);
		RegisterSystem<ForceUndoEvent>(State.All);
		RegisterSystem<SetPlayerLiveModeEvent>(State.All);
		RegisterSystem<SetPlayerCharacterCreatorModeEvent>(State.All);
		RegisterSystem<SetPlayerBuildModeEvent>(State.All);
		RegisterSystem<SetPlayerSearchBuildModeEvent>(State.All);
		RegisterSystem<TogglePlayerMainModeEvent>(State.All);
		RegisterSystem<SetPlayerTerrainModeEvent>(State.All);
		RegisterSystem<SetPlayerLotModeEvent>(State.All);
		RegisterSystem<SetPlayerRoadModeEvent>(State.All);
		RegisterSystem<SetPlayerPipetteModeEvent>(State.All);
		RegisterSystem<SetPlayerBulldozerModeEvent>(State.All);
		RegisterSystem<SetPlayerMoldingModeEvent>(State.All);
		RegisterSystem<SetPlayerPaintingModeEvent>(State.All);
		RegisterSystem<SetPlayerWallModeEvent>(State.All);
		RegisterSystem<SetPlayerPhotoModeEvent>(State.All);
		RegisterSystem<SetPlayerCatalogueModeEvent>(State.All);
		RegisterSystem<TogglePauseEvent>(State.All);
		RegisterSystem<SetTimeSpeedNormalEvent>(State.All);
		RegisterSystem<SetTimeSpeedFastEvent>(State.All);
		RegisterSystem<SetTimeSpeedFastestEvent>(State.All);
		RegisterSystem<UpdateUICheatCommands>(State.All);
		RegisterSystem<ProcessCheatCommandEvent>(State.All);
		RegisterSystem<ChangeVisibleLayerEvent>(State.All);
		RegisterSystem<ChangeWallVisibilityStateEvent>(State.All);
		RegisterSystem<NewGameEvent>(State.All);
		RegisterSystem<SaveGameEvent>(State.All);
		RegisterSystem<UnloadGameEvent>(State.All);
		RegisterSystem<LoadGameEvent>(State.All);
		RegisterSystem<OpenPrefabEditorEvent>(State.All);
		RegisterSystem<ContinueGameEvent>(State.All);
		RegisterSystem<QuitToDesktopEvent>(State.All);
		RegisterSystem<QuitApplicationEvent>(State.All);
		RegisterSystem<CreateNewHouseholdEvent>(State.All);
		RegisterSystem<QuitToMainMenuEvent>(State.All);
		RegisterSystem<AddPrefabEditorObjectEvent>(State.All);
		RegisterSystem<DuplicatePrefabEditorObjectEvent>(State.All);
		RegisterSystem<DeletePrefabEditorObjectEvent>(State.All);
		RegisterSystem<SavePrefabEditorObjectEvent>(State.All);
		RegisterSystem<UnloadPrefabEditorObjectEvent>(State.All);
		RegisterSystem<MessageInspectorPreviousFieldEvent>(State.All);
		RegisterSystem<MessageInspectorNextFieldEvent>(State.All);
		RegisterSystem<MessageInspectorFieldSubmitEvent>(State.All);
		RegisterSystem<CreateItemForPlacementEvent>(State.All);
		RegisterSystem<DuplicateItemEvent>(State.All);
		RegisterSystem<DeleteItemEvent>(State.All);
		RegisterSystem<FlipItemEvent>(State.All);
		RegisterSystem<ChangeItemSwatchEvent>(State.All);
		RegisterSystem<ChangeItemPreviewEvent>(State.All);
		RegisterSystem<ChangeItemPictureFitEvent>(State.All);
		RegisterSystem<ChangeItemPaddingEvent>(State.All);
		RegisterSystem<FinishItemPaddingEvent>(State.All);
		RegisterSystem<ChangeItemAlternateMeshEvent>(State.All);
		RegisterSystem<ChangeItemSkinEvent>(State.All);
		RegisterSystem<RotateItemEvent>(State.All);
		RegisterSystem<ToggleItemAdvancedWidgetEvent>(State.All);
		RegisterSystem<LoadSpecialLotEvent>(State.All);
		RegisterSystem<BulldozeLotEvent>(State.All);
		RegisterSystem<ConfirmMoveLotEvent>(State.All);
		RegisterSystem<CancelMoveLotEvent>(State.All);
		RegisterSystem<IncrementTerrainBrushSizeEvent>(State.All);
		RegisterSystem<IncrementTerrainBrushIntensityEvent>(State.All);
		RegisterSystem<UpdateTerrain3DMeshes>(State.Loading | State.Game);
		RegisterSystem<DeathEvent>(State.Game);
		RegisterSystem<UnloadCharacterVisualEvent>(State.All);
		RegisterSystem<LoadCharacterVisualEvent>(State.All);
		RegisterSystem<SetScheduledOccupationEvent>(State.Game);
		RegisterSystem<GiveStoryCardToPlayer>(State.Game);
		RegisterSystem<UpdateCharacterEmotions>(State.Game);
		RegisterSystem<UpdateCharacterWriteNeeds>(State.Game);
		RegisterSystem<UpdateCharacterPersonalities>(State.Game);
		RegisterSystem<UpdateCharacterCurrentPositionMemories>(State.Game);
		RegisterSystem<UpdateCharacterSocialGroup>(State.Game);
		RegisterSystem<UpdateCharacterClearOfferedWants>(State.Game);
		RegisterSystem<UpdateCharacterHouseholdMemories>(State.Game);
		RegisterSystem<UpdateCharacterMemories>(State.Game);
		RegisterSystem<ClearCharacterMemories>(State.Game);
		RegisterSystem<UpdateCharacterNeeds>(State.Game);
		RegisterSystem<UpdateCharacterLearningSkills>(State.Game);
		RegisterSystem<UpdateCharacterIsInsideAuras>(State.Game);
		RegisterSystem<UpdateCharacterGoals>(State.Game);
		RegisterSystem<UpdateTownAutonomy>(State.Game);
		RegisterSystem<UpdateCharacterTownAutonomyWalk>(State.Game);
		RegisterSystem<ChangeWallSwatchEvent>(State.All);
		RegisterSystem<ChangeSegmentSwatchEvent>(State.All);
		RegisterSystem<ChangeSegmentSwatchPreviewEvent>(State.All);
		RegisterSystem<CleanupSegmentPlacementEvent>(State.All);
		RegisterSystem<DeleteSplitSegmentEvent>(State.All);
		RegisterSystem<ChangeSegmentHeightEvent>(State.All);
		RegisterSystem<ChangeSegmentThicknessEvent>(State.All);
		RegisterSystem<UpdateConnectedItemOnSegmentEvent>(State.All);
		RegisterSystem<DeleteSegmentEvent>(State.All);
		RegisterSystem<TurnSegmentIntoSeparatorEvent>(State.All);
		RegisterSystem<DeleteMoldingEvent>(State.All);
		RegisterSystem<RestoreWallSectionEvent>(State.All);
		RegisterSystem<ToggleWallSectionFenceEvent>(State.All);
		RegisterSystem<MessageUseSegmentToCreateGridEvent>(State.All);
		RegisterSystem<FloorOrientationFinishedChangesEvent>(State.All);
		RegisterSystem<ChangeFloorSwatchEvent>(State.All);
		RegisterSystem<ChangePlatformPreviewEvent>(State.All);
		RegisterSystem<DeleteFloorEvent>(State.All);
		RegisterSystem<RestoreFloorEvent>(State.All);
		RegisterSystem<DuplicateFloorEvent>(State.All);
		RegisterSystem<RefreshStampedTerrainHeightEvent>(State.All);
		RegisterPlayerSystem<UpdatePhotoMode>(State.Game);
		RegisterSystem<UpdateTrainCharacterCreatorWall>(State.Game);
		RegisterPlayerSystem<UpdateFreeCameraRaycast>(State.Game);
		RegisterSystem<UpdateItemFading>(State.Game);
		RegisterPlayerSystem<UpdateItemScaleWidget>(State.Game);
		RegisterPlayerSystem<UpdateItemResizeWidget>(State.Game);
		RegisterPlayerSystem<UpdateResizeItem>(State.Game);
		RegisterPlayerSystem<UpdateScaleItem>(State.Game);
		RegisterSystem<UpdateDirtyItemFitToRoomHeight>(State.All);
		RegisterSystem<UpdateDirtyItemEnabledByTargetObjectEnableStatus>(State.All);
		RegisterPlayerSystem<UpdatePrefabEditorInspector>(State.All);
		RegisterPlayerSystem<UpdatePrefabEditorHierarchy>(State.All);
		RegisterSystem<UpdateItemInEdition>(State.All);
		RegisterPlayerSystem<UpdatePrefabEditorSelectionWidget>(State.All);
		RegisterSystem<UpdateDirtyItemRepeaters>(State.All);
		RegisterSystem<UpdateDirtyItemMeshes>(State.All);
		RegisterSystem<UpdateDirtyItemMaterials>(State.All);
		RegisterSystem<UpdatePlacementOfItemRopeBetweenTwoItems>(State.All);
		RegisterSystem<UpdateDirtyItemCubeTransforms>(State.All);
		RegisterSystem<UpdateDirtyItemTexts>(State.All);
		RegisterSystem<UpdateDirtyItemEnabledBySize>(State.All);
		RegisterSystem<UpdateDirtyItemSizes>(State.All);
		RegisterSystem<UpdateDirtyItemPictures>(State.All);
		RegisterSystem<UpdateDirtyItemPictureFits>(State.Game);
		RegisterSystem<UpdateItemMirrors>(State.All);
		RegisterSystem<UpdateItemClockHands>(State.All);
		RegisterSystem<UpdateItemLightsToOpenThemAtNight>(State.All);
		RegisterSystem<UpdateDirtyItemFlips>(State.All);
		RegisterSystem<UpdateItemOnItem>(State.All);
		RegisterSystem<UpdateItemAttachedToItem>(State.Game);
		RegisterSystem<UpdateDirtyItemVisibilities>(State.All);
		RegisterSystem<UpdateDirtyLODGroupsItem>(State.All);
		RegisterSystem<UpdateDirtyItemMeshDeformations>(State.All);
		RegisterSystem<UpdateDirtyMannequins>(State.All);
		RegisterPlayerSystem<UpdateItemsTransparentVisualWidgets>(State.Game);
		RegisterPlayerSystem<CreateItemFootprintWidget>(State.Game);
		RegisterPlayerSystem<CreateItemRotationWidget>(State.Game);
		RegisterPlayerSystem<CreateItemMoveWidget>(State.Game);
		RegisterSystem<ChangeItemPictureEvent>(State.All);
		RegisterSystem<ChangeItemPicturePreviewEvent>(State.All);
		RegisterPlayerSystem<UpdateSelectedItemUI>(State.Game);
		RegisterPlayerSystem<UpdateMoveItem>(State.Game);
		RegisterPlayerSystem<UpdateItemDoor>(State.Game);
		RegisterSystem<UpdateItemOnFloor>(State.Loading | State.Game);
		RegisterPlayerSystem<UpdateRotateItem>(State.Game);
		RegisterPlayerSystem<CreateAlignmentAndSnapLinesForItems>(State.Game);
		RegisterPlayerSystem<UpdateSnapItem>(State.Game);
		RegisterPlayerSystem<UpdateAlignItem>(State.Game);
		RegisterPlayerSystem<UpdateItemFootprintWidget>(State.Game);
		RegisterSystem<UpdateDirtySegmentMeshes>(State.All);
		RegisterSystem<UpdateDirtySegmentMaterials>(State.All);
		RegisterSystem<UpdateAnimateSegment>(State.Game);
		RegisterPlayerSystem<UpdateMeasuringLine>(State.Game);
		RegisterPlayerSystem<UpdateCurvedLineWidget>(State.Game);
		RegisterPlayerSystem<UpdateAngleWidget>(State.Game);
		RegisterPlayerSystem<UpdatePriceLabel>(State.Game);
		RegisterPlayerSystem<CancelTerrainTools>(State.Game);
		RegisterPlayerSystem<UpdateSculptTerrainTool>(State.Game);
		RegisterPlayerSystem<UpdateFlattenTerrainTool>(State.Game);
		RegisterPlayerSystem<UpdateTerrainMaterialTool>(State.Game);
		RegisterPlayerSystem<UpdateSmoothTerrain>(State.Game);
		RegisterPlayerSystem<UpdateLakifyTerrain>(State.Game);
		RegisterSystem<UpdateDirtyNavmesh>(State.All);
		RegisterPlayerSystem<UpdateNavmeshPreviewWidget>(State.Game);
		RegisterPlayerSystem<UpdateChangeTerrainChunkWidget>(State.Game);
		RegisterPlayerSystem<UpdateOutline>(State.All);
		RegisterPlayerSystem<UpdatePlayerBills>(State.Game);
		RegisterSystem<UpdateItemUsage>(State.Game);
		RegisterPlayerSystem<UpdateCheckIfItemsAreInLots>(State.Game);
		RegisterSystem<UpdateDirtyItemStates>(State.All);
		RegisterPlayerSystem<UpdateCameraShake>(State.Game);
		RegisterPlayerSystem<UpdateFreeCamera>(State.Game);
		RegisterPlayerSystem<UpdateCharacterCreatorCamera>(State.Game);
		RegisterPlayerSystem<PlayStoryboard>(State.All);
		RegisterSystem<UpdateItemOnTerrain>(State.All);
		RegisterSystem<UpdateScrollingEnvironment>(State.All);
		RegisterSystem<UpdateTrainTrack>(State.All);
		RegisterSystem<ResetItemSpawners>(State.Game);
		RegisterSystem<SpawnItemOnItemSpawners>(State.Game);
		RegisterSystem<GenerateRequests>(State.Game);
		RegisterSystem<UpdateLoopRequests>(State.Game);
		RegisterSystem<UpdateLotItemLayers>(State.Game);
		RegisterSystem<SystemsProfiler>(State.All);
		WarnIfUnregisteredSystems();
	}

	private ParaSystemBase RegisterSystem<T>(State elligibleStates = State.All) where T : ParaSystemBase
	{
		T val = new T
		{
			ElligibleStates = elligibleStates
		};
		SystemsToUpdate.Add(val);
		return val;
	}

	private ParaSystemBase RegisterPlayerSystem<T>(State elligibleStates = State.All) where T : ParaSystemBase
	{
		ParaSystemBase paraSystemBase = RegisterSystem<T>(elligibleStates);
		paraSystemBase.IsPlayerSystem = true;
		return paraSystemBase;
	}

	private void Update()
	{
		RunSystems(isLateUpdate: false);
	}

	private void LateUpdate()
	{
		RunSystems(isLateUpdate: true);
	}

	private void RunSystems(bool isLateUpdate)
	{
		State state = GameLoadingManager.State;
		foreach (ParaSystemBase item in SystemsToUpdate)
		{
			if (item.IsPlayerSystem)
			{
				foreach (Player player in PlayerManager.Instance.Players)
				{
					if (!IsElligibleState(item, state))
					{
						continue;
					}
					StartStopwatch();
					try
					{
						if (isLateUpdate)
						{
							item.LateUpdateForPlayer(player);
						}
						else
						{
							item.UpdateForPlayer(player);
						}
					}
					catch (Exception exception)
					{
						UnityEngine.Debug.LogException(exception);
					}
					EndStopwatch(item.GetType());
				}
			}
			else if (item.IsMessageSystem)
			{
				if (!item.HasMessages || !IsElligibleState(item, state))
				{
					continue;
				}
				StartStopwatch();
				try
				{
					if (isLateUpdate)
					{
						item.LateUpdateForMessage();
					}
					else
					{
						item.UpdateForMessage();
					}
				}
				catch (Exception exception2)
				{
					UnityEngine.Debug.LogException(exception2);
				}
				EndStopwatch(item.GetType());
			}
			else
			{
				if (!IsElligibleState(item, state))
				{
					continue;
				}
				StartStopwatch();
				try
				{
					if (isLateUpdate)
					{
						item.LateUpdate();
					}
					else
					{
						item.Update();
					}
				}
				catch (Exception exception3)
				{
					UnityEngine.Debug.LogException(exception3);
				}
				EndStopwatch(item.GetType());
			}
		}
		static bool IsElligibleState(ParaSystemBase system, State currentState)
		{
			return (system.ElligibleStates & currentState) == currentState;
		}
	}

	public void StartStopwatch()
	{
		if (CalculateSystemExecutionTimes || Settings.Get<Loggers>().LogSystemsProfiler)
		{
			_stopwatch.Reset();
			_stopwatch.Start();
			_totalMemoryBefore = GC.GetTotalMemory(forceFullCollection: false);
		}
	}

	public void EndStopwatch(Type type)
	{
		if (CalculateSystemExecutionTimes || Settings.Get<Loggers>().LogSystemsProfiler)
		{
			if (_lastFrameIndex != Time.frameCount)
			{
				SystemExecutionTimeInTicks.Clear();
				_lastFrameIndex = Time.frameCount;
			}
			_stopwatch.Stop();
			SystemExecutionTimeInTicks[type] = _stopwatch.ElapsedTicks + (SystemExecutionTimeInTicks.ContainsKey(type) ? SystemExecutionTimeInTicks[type] : 0);
			SystemMemoryAllocation[type] = GC.GetTotalMemory(forceFullCollection: false) - _totalMemoryBefore;
			if (_stopwatch.ElapsedMilliseconds >= 10)
			{
				UnityEngine.Debug.LogWarning($"{type} took {_stopwatch.ElapsedMilliseconds}ms!");
			}
		}
	}

	public MessageBase RegisterMessage(string messageClassName)
	{
		try
		{
			MessageBase message = (MessageBase)Activator.CreateInstance(Type.GetType(messageClassName + ", Paralives"));
			return RegisterMessage(message);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public MessageBase RegisterMessage(MessageBase message)
	{
		Type type = message.GetType();
		bool flag = false;
		foreach (ParaSystemBase item in SystemsToUpdate)
		{
			if (item.IsMessageSystemOfType(message.GetType()))
			{
				item.AddMessage(message);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			UnityEngine.Debug.LogError($"There is no registered message system that accepts a message of type {type}.");
		}
		return message;
	}

	private void WarnIfUnregisteredSystems()
	{
		foreach (Type item in from type in Assembly.GetAssembly(typeof(ParaSystemBase)).GetTypes()
			where type.IsClass && !type.IsAbstract && type.IsSubclassOf(typeof(ParaSystemBase))
			select type)
		{
			if (item.IsGenericType)
			{
				continue;
			}
			bool flag = false;
			foreach (ParaSystemBase item2 in SystemsToUpdate)
			{
				if (item2.GetType() == item)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				UnityEngine.Debug.LogError($"The system {item} is not registered for updates. Please register it in the SystemManager.");
			}
		}
	}

	public float GetExecutionTime(Type systemType)
	{
		if (SystemExecutionTimeInTicks.ContainsKey(systemType))
		{
			return (float)SystemExecutionTimeInTicks[systemType] / 10000f;
		}
		return 0f;
	}

	public string GetFormattedExecutionTime(float executionTime)
	{
		if (executionTime > 0f)
		{
			return executionTime.ToString("0.00") + "ms";
		}
		return "-";
	}
}
