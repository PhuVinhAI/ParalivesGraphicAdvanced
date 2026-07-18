using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class Player
{
	public enum SaveStatus
	{
		CanSave,
		NotLoaded,
		GameOver,
		PendingLoad,
		PendingSave,
		InIntro,
		ItemIssue,
		SegmentPlatformIssue
	}

	public int PlayerIndex;

	public int GamePadIndex;

	public bool MouseAndKeyboardOwner;

	public bool FreezeCameraMovement;

	public bool IsDoingCancelableAction;

	public bool PlayerActionBlockedByUIWindow;

	public float LastStartUndoRedoTime;

	public float LastActionUndoRedoTime;

	public bool HasPressedUndoButton;

	public bool HasPressedRedoButton;

	public bool ShowUI = true;

	public GameStates State = GameStates.BuildMode;

	public SegmentTypes CurrentSegmentType;

	public TerrainTools CurrentTerrainTool;

	public TerrainHeightTools CurrentTerrainHeightTool;

	public bool StartedTerrainAction;

	public Option<TerrainHeightTools> LastFrameTerrainHeightTool = Option<TerrainHeightTools>.None;

	public bool LastFrameWasUsingTerrainMaterialTool;

	public int CurrentHoveredFloorLayer;

	public Dictionary<ulong, (int current, int min, int max)> LotLayers = new Dictionary<ulong, (int, int, int)>();

	public bool CatalogueOpened;

	public float CameraDistance;

	public float CameraLookTargetRaycastedYPosition;

	public ulong CameraCurrentCharacterFollowTarget;

	public ZoneWallPlatformObject CameraLookTargetRaycastedPlatform;

	public WallHeightType CurrentWallHeightType;

	public PaintCategory PaintCategory;

	public PaintMode PaintMode;

	public ulong SelectedMolding;

	public bool RightClickWasUsedForDraggingTheView;

	public bool RightClickWasUSedForSelectingNewCharacter;

	public WallPlacementMode WallPlacementMode;

	public bool ReplacingFenceMode;

	public ulong CharacterCreatorAnimationForCategory;

	public ulong CharacterCreatorReactionAnimationToPlay;

	public ulong LastPlayedCharacterCreatorReactionAnimation;

	public float LastTimePlayedCharacterCreatorReactionAnimation;

	public bool IsPlayingCharacterCreatorReactionAnimation;

	public PrefabCreationData NewPrefabData;

	public List<ulong> SelectedCharactersGUID = new List<ulong>();

	private float _currentTerrainBrushSize;

	private float _currentTerrainBrushIntensity;

	public Dictionary<int2, float> CurrentTerrainElevationChanges = new Dictionary<int2, float>();

	public Dictionary<int2, (int, int)> CurrentTerrainMaterialChanges = new Dictionary<int2, (int, int)>();

	public Dictionary<int2, (float[], float[])> CurrentTerrainSplatChanges = new Dictionary<int2, (float[], float[])>();

	public Dictionary<Vector2, bool> CurrentTerrainToolZoneCheckedPoints = new Dictionary<Vector2, bool>();

	public Vector2[] CurrentTerrainToolZonePoints;

	public ulong CurrentTerrainToolZoneGUID;

	public Vector3 PreviousValidTerrainCursorPosition;

	public Vector3 PreviousTerrainCursorPosition;

	public float CurrentTerrainTargetHeight;

	public bool IsMouseRotatingTheCamera;

	public quaternion LastItemRotation = quaternion.identity;

	public bool IsDrawingSelectionBox;

	public bool IsStartingToDrawSelectionBox;

	public Rect SelectionBox = new Rect(0f, 0f, 0f, 0f);

	public Transform MovedCharacterInPhotoMode;

	public Transform RotatedCharacterInPhotoMode;

	public Quaternion RotatedCharacterInPhotoModeAngle = Quaternion.identity;

	public Vector3 CharacterInPhotoModeOffset = Vector3.zero;

	public Vector3 RotatedCharacterRotationOffset = Vector3.zero;

	public float CharacterInPhotoModeShoeHeight;

	public bool HoverShiftHeld;

	public bool AlreadySelected;

	public bool StartedShiftOffsetOverUI;

	public bool IsMovingLot;

	public ulong LotInMovement;

	public MoveLotData InitialMoveLotData;

	public MoveLotActionData MoveLotData;

	public List<ObjectToMove> LotInMovementList = new List<ObjectToMove>();

	public SegmentObject FirstSegmentForGrid;

	public bool IsMovingItemInLivemode;

	public ItemObjectInPlacement ItemInPlacement;

	public ItemObjectInPlacement ItemInPlacementPreviousFrame;

	public ItemObjectInRotation ItemInRotation;

	public ItemObjectInResize ItemInResize;

	public ItemObjectInScale ItemInScale;

	public ItemObjectRoot ItemStartingPlacement;

	public ItemObjectRoot ItemHovered;

	public ItemObjectRoot ItemSelected;

	public ItemObjectRoot ItemSelectedPreviousFrame;

	public ItemObjectRoot ItemBulldozed;

	public ItemObjectRoot PreviousItemOn;

	public SegmentWallObject PreviousSnapLineWall;

	public List<ItemAlignmentLine> ItemAlignmentLines = new List<ItemAlignmentLine>();

	public List<ItemSnapLine> ItemSnapLines = new List<ItemSnapLine>();

	public List<(float, float)> ItemRotationWallSnap = new List<(float, float)>();

	public bool HasSnap;

	public Quaternion DefaultSnapRotation;

	public Vector3 SnapOffset;

	public int InstanceIDOfLastItemPlacedForConnectingItemsWithRopeItems = -1;

	public bool RemoveSelectedPreviousFrame;

	public int FramesBeforeRefreshPreviousSelected = 2;

	public bool ToOpenFrameUI;

	public bool HasRaycastObject;

	public GameObject RaycastGameObject;

	public MeshCollider RaycastHitCollider;

	public int RaycastHitTriangleIndex;

	public int CurrentlyRaycastItemInstanceID;

	public ColliderType CurrentObjectRaycastMeshColliderType;

	public Vector3 CurrentObjectRaycastWorldPosition;

	public Vector3 CurrentCharacterRaycastWorldPosition;

	public CharacterVisual CurrentRaycastCharacterVisual;

	public Vector2 CurrentCharacterUVCoords;

	public bool CurrentRaycastCharacterNearerThanItem;

	public float AudioSystemCameraZoomRatio;

	public float AudioSystemCameraZoomDistance;

	public float AudioSystemCameraPositionX;

	public float AudioSystemCameraPositionZ;

	public AudioSystemGameMode AudioSystemGameMode;

	public float AudioSystemCameraIsInsideHouse;

	public float AudioSystemTimeSpeed = 1f;

	public float AudioSystemIsMouseCursorMoving;

	public float AudioSystemMouseCursorSpeed;

	public float MouseCursorXPositionRatio;

	public float MouseCursorYPositionRatio;

	public NodeObject ExistingStartNode;

	public NodeObject NodeInPlacement;

	public NodeObject SnappedNode;

	public NodeObject SnappedNodeBelow;

	public SegmentObject SegmentInPlacement;

	public bool SegmentInPlacementIsReplacement;

	public bool StartNewSegment;

	public NodeCursorData NodeCursor;

	public ulong PreviousNodeCursotLotGUID;

	public AssetLot PreviousLotData;

	public SegmentObject SegmentBeingSplit;

	public List<NodeAngleSnaps> NodeAngleSnaps = new List<NodeAngleSnaps>();

	public List<GameObject> DestroyWhenSegmentIsDone = new List<GameObject>();

	public SegmentObject SegmentSelected;

	public SegmentObject SegmentSelectedPreviousFrame;

	public int SegmentSectionSelectedIndex = -1;

	public int SegmentSectionHoveredIndex = -1;

	public SegmentObject SegmentHovered;

	public List<SegmentWallSectionRenderer> SegmentSidesHovered = new List<SegmentWallSectionRenderer>();

	public SegmentWallSectionRenderer SegmentSideHovered;

	public SegmentObject SegmentBulldozed;

	public int PriceLabelID = -1;

	public MoldingObject MoldingHovered;

	public ZoneWallPlatformObject PlatformHovered;

	public bool PlatformHoveredIsUnderside;

	public ZoneWallPlatformObject PlatformSelected;

	public ZoneWallPlatformObject PlatformSelectedPreviousFrame;

	public ZoneWallPlatformObject PlatformToBeSelected;

	public PlatformInPlacement PlatformInPlacement;

	public Vector3 PreviousGridPosition;

	public bool HasJustStartedSegmentPlacingFromPipetteMode;

	public ulong CameraLookingAtLotGUID;

	public bool StartNewSegmentNextFrame;

	public NodeObject StickToNodeNextFrame;

	public SegmentWallObject[] SegmentUsedForAlignment = new SegmentWallObject[2];

	public ItemObjectRoot[] ItemUsedForAlignment = new ItemObjectRoot[2];

	public List<UndoRedoAction> UndoRedoStack = new List<UndoRedoAction>();

	public GameObject WidgetHovered;

	public bool LastTownMapState;

	public bool IsEditingTown;

	public ulong LotBuiltOnAnywhere;

	public bool AlignGridWithWorld;

	private int _currentFullWallHeight = -1;

	private int _currentHalfWallHeight = -1;

	private List<(ulong SwatchGUID, int colorIndex, bool isSpecialized, SpecializedColor specializedColor, Vector2? colorCoordinates)> _lastSpecializedColorWheelIndexes = new List<(ulong, int, bool, SpecializedColor, Vector2?)>();

	public float CurrentCamereShakeX;

	public float CurrentCamereShakeY;

	public ulong[] BuildModeCatalogueTags = new ulong[4];

	public bool BuildModeCatalogueListDirty = true;

	public bool BuildModeCatalogueListUnselect;

	public bool BuildModeCataloguePressedBack;

	public string BuildModeCatalogueSearchTerm = "";

	public bool BuildModeCatalogueModesDirty = true;

	public bool IsInIntro;

	public bool CanChangeSelectionIntro = true;

	public bool IsInSelectHouseholdTutorial;

	public bool IsInSelectStoryteller;

	public bool HasOverlayOpen;

	public bool IsInTownMapViaShortcut;

	public ulong TownMapForFastTravelMethod;

	public Vector3 CachedCameraFastTravelLookTarget;

	public float CachedCameraTownMapZoom;

	public ulong CharacterForFastTravel;

	private List<GameStates> _allowedModes = new List<GameStates>
	{
		GameStates.PlaceSegment,
		GameStates.Bulldozer,
		GameStates.Pipette,
		GameStates.Terrain,
		GameStates.Painting,
		GameStates.Molding,
		GameStates.ReplaceWallWithFence
	};

	public float CurrentTerrainBrushSize
	{
		get
		{
			return _currentTerrainBrushSize;
		}
		set
		{
			_currentTerrainBrushSize = value;
		}
	}

	public float CurrentTerrainBrushIntensity
	{
		get
		{
			if (_currentTerrainBrushIntensity == 0f)
			{
				_currentTerrainBrushIntensity = Settings.Get<Setting.Terrain>().DefaultBrushIntensity;
			}
			return _currentTerrainBrushIntensity;
		}
		set
		{
			_currentTerrainBrushIntensity = value;
		}
	}

	public byte SelectedTerrain3dMeshGUID { get; set; }

	public ulong[] CharacterCreatorTags { get; set; } = new ulong[4];

	public ulong[] CharacterCreatorCurrentTagGUIDs { get; set; }

	public ulong[] CharacterCreatorSelectedParentTagGUIDs { get; set; }

	public bool ResetCreatorTagHash { get; set; }

	public UndoRedoConfiguration UndoRedo { get; set; } = new UndoRedoConfiguration();

	public ulong SelectedFence { get; set; }

	public Color[] SelectedColors { get; set; }

	public ulong SelectedSurface { get; set; }

	public bool PlayerActionsAreAllowed
	{
		get
		{
			if (!PlayerActionBlockedByUIWindow && State != GameStates.PrefabEditor)
			{
				return !IsGameOver();
			}
			return false;
		}
	}

	public bool IsUsingFreeCamera => !IsUsingCharacterCreatorCamera;

	public bool IsUsingCharacterCreatorCamera => State == GameStates.CharacterCreator;

	public ulong LimitedCharacterCreatorAccess { get; set; }

	public List<ActiveCameraShakeData> ActiveCameraShakeData { get; set; } = new List<ActiveCameraShakeData>();

	public int CurrentFullWallHeight
	{
		get
		{
			if (_currentFullWallHeight == -1)
			{
				_currentFullWallHeight = Settings.Get<Wall>().DefaultWallHeightSteps;
			}
			return _currentFullWallHeight;
		}
		set
		{
			_currentFullWallHeight = value;
		}
	}

	public int CurrentHalfWallHeight
	{
		get
		{
			if (_currentHalfWallHeight == -1)
			{
				_currentHalfWallHeight = Settings.Get<Wall>().DefaultHalfWallHeightSteps;
			}
			return _currentHalfWallHeight;
		}
		set
		{
			_currentHalfWallHeight = value;
		}
	}

	public bool IsInMoveLotMode
	{
		get
		{
			if ((!(ItemSelected != null) || !ItemSelected.IsLotMovementItem) && (ItemInPlacement == null || !ItemInPlacement.Item.IsLotMovementItem))
			{
				if (ItemInRotation != null)
				{
					return ItemInRotation.Item.IsLotMovementItem;
				}
				return false;
			}
			return true;
		}
	}

	public (bool, SpecializedColor, Vector2?) GetLastSpecializedColorWheelIndex(ulong swatchGUID, int colorIndex)
	{
		foreach (var lastSpecializedColorWheelIndex in _lastSpecializedColorWheelIndexes)
		{
			if (lastSpecializedColorWheelIndex.SwatchGUID == swatchGUID && lastSpecializedColorWheelIndex.colorIndex == colorIndex && lastSpecializedColorWheelIndex.isSpecialized)
			{
				return (lastSpecializedColorWheelIndex.isSpecialized, lastSpecializedColorWheelIndex.specializedColor, lastSpecializedColorWheelIndex.colorCoordinates.Value);
			}
		}
		return (false, null, null);
	}

	public void SetLastSpecializedColorWheelIndex(ulong swatchGUID, int colorIndex, bool isSpecializedColorWheel, SpecializedColor specializedColor = null, Vector2? positionOnSpecialized = null)
	{
		for (int i = 0; i < _lastSpecializedColorWheelIndexes.Count; i++)
		{
			(ulong, int, bool, SpecializedColor, Vector2?) tuple = _lastSpecializedColorWheelIndexes[i];
			if (tuple.Item1 == swatchGUID && tuple.Item2 == colorIndex)
			{
				_lastSpecializedColorWheelIndexes[i] = (swatchGUID, colorIndex, isSpecializedColorWheel, specializedColor, positionOnSpecialized);
				return;
			}
		}
		_lastSpecializedColorWheelIndexes.Add((swatchGUID, colorIndex, isSpecializedColorWheel, specializedColor, positionOnSpecialized));
	}

	public ulong GetCurrentCharacterCreatorTagsHash()
	{
		if (ResetCreatorTagHash)
		{
			ResetCreatorTagHash = false;
			return 0uL;
		}
		ulong num = 0uL;
		if (CharacterCreatorCurrentTagGUIDs != null)
		{
			ulong[] characterCreatorCurrentTagGUIDs = CharacterCreatorCurrentTagGUIDs;
			foreach (ulong num2 in characterCreatorCurrentTagGUIDs)
			{
				num += num2 % 10000000;
			}
		}
		return num;
	}

	public bool CanUndoRedo()
	{
		if (!PlayerActionsAreAllowed)
		{
			return false;
		}
		if (State == GameStates.CharacterCreator)
		{
			AssetCharacter assetCharacter = (AssetCharacter)AssetManager.Instance.GetAsset(GetSelectedCharacterGUID());
			if (assetCharacter == null || assetCharacter.Visual == null || assetCharacter.Visual.Data == null)
			{
				return true;
			}
			if (assetCharacter.Visual.Data.MeshStatus != CharacterVisualComponentUpdateStatus.Idle || assetCharacter.Visual.Data.TextureStatus != CharacterVisualComponentUpdateStatus.Idle)
			{
				return false;
			}
		}
		else if (State == GameStates.BuildMode)
		{
			if (ItemInPlacement != null || ItemInResize != null || ItemInScale != null)
			{
				return false;
			}
			SegmentRaisePreviewWidget segmentRaisePreviewWidget = WidgetManager.Instance.GetWidget(PlayerIndex, Settings.Get<Widgets>().WidgetSegmentRaisePreview.GUID) as SegmentRaisePreviewWidget;
			if (segmentRaisePreviewWidget != null && segmentRaisePreviewWidget.SegmentToRaise != null)
			{
				return false;
			}
			SegmentMovePreviewWidget segmentMovePreviewWidget = WidgetManager.Instance.GetWidget(PlayerIndex, Settings.Get<Widgets>().WidgetSegmentMovePreview.GUID) as SegmentMovePreviewWidget;
			if (segmentMovePreviewWidget != null && segmentMovePreviewWidget.SegmentToMove != null)
			{
				return false;
			}
		}
		else if (State == GameStates.PlaceSegment && NodeInPlacement != null)
		{
			return false;
		}
		if (UI.Get<UIStyleCreation>(PlayerIndex).IsVisible)
		{
			return false;
		}
		return true;
	}

	public bool CanChangeCharacterSelection()
	{
		if (IsInIntro && !CanChangeSelectionIntro)
		{
			return false;
		}
		return true;
	}

	public bool CanGoToBuildMode()
	{
		if (((!HasHousehold() || HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots.Count == 0) && !IsEditingTown) || IsInIntro)
		{
			return false;
		}
		UICharacters orNull = UI.GetOrNull<UICharacters>(0);
		if (orNull != null && orNull.IsTogetherCardsMode)
		{
			return false;
		}
		return true;
	}

	public bool HasHousehold()
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return false;
		}
		if (HouseholdManager.Instance.CurrentHousehold.IsTemporaryHousehold)
		{
			return false;
		}
		return true;
	}

	public bool HasCharacterSelected(ulong characterGUID)
	{
		return SelectedCharactersGUID.Contains(characterGUID);
	}

	public ulong GetSelectedCharacterGUID()
	{
		if (SelectedCharactersGUID.Count > 0)
		{
			return SelectedCharactersGUID[0];
		}
		return 0uL;
	}

	public (float minX, float minY, float maxX, float maxY) GetSelectionBoxBounds()
	{
		float item = ((SelectionBox.min.x > SelectionBox.max.x) ? SelectionBox.max.x : SelectionBox.min.x);
		float item2 = ((SelectionBox.min.x < SelectionBox.max.x) ? SelectionBox.max.x : SelectionBox.min.x);
		float item3 = ((SelectionBox.min.y > SelectionBox.max.y) ? SelectionBox.max.y : SelectionBox.min.y);
		float item4 = ((SelectionBox.min.y < SelectionBox.max.y) ? SelectionBox.max.y : SelectionBox.min.y);
		return (minX: item, minY: item3, maxX: item2, maxY: item4);
	}

	public void BuildModeCatalogueBack()
	{
		for (int num = 3; num >= 0; num--)
		{
			if (BuildModeCatalogueTags[num] != 0L)
			{
				if (Settings.Get<BuildModeCatalogTags>().GetTagByGUID(BuildModeCatalogueTags[num]).BackExitsTag)
				{
					BuildModeCatalogueTags[num] = 0uL;
				}
				num = -1;
			}
		}
		SelectedFence = 0uL;
		SelectedSurface = 0uL;
		SelectedMolding = 0uL;
		SelectedTerrain3dMeshGUID = 0;
		BuildModeCataloguePressedBack = true;
		BuildModeCatalogueListDirty = true;
		BuildModeCatalogueListUnselect = true;
	}

	public bool HasPauseOverride()
	{
		if (State == GameStates.Photo)
		{
			return true;
		}
		if (State != GameStates.LiveMode && State != GameStates.CharacterCreator && Settings.Get<Gameplay>().PauseTheGameInBuildMode)
		{
			return true;
		}
		return false;
	}

	public bool IsInModeAllowingUIBuildModeModes()
	{
		return _allowedModes.Contains(State);
	}

	public void HideGrid()
	{
		Shader.SetGlobalFloat("_HasGrid", 0f);
	}

	public void ShowGrid(float cameraDistance, Vector2 cameraPosition, float gridSize, float gridRotation, Vector2 gridOffset)
	{
		Shader.SetGlobalFloat("_CameraDistance", cameraDistance);
		Shader.SetGlobalVector("_CameraPosition", cameraPosition);
		Shader.SetGlobalFloat("_HasGrid", 1f);
		Shader.SetGlobalFloat("_GridSize", gridSize);
		Shader.SetGlobalFloat("_GridRotation", gridRotation);
		Shader.SetGlobalVector("_GridOffset", gridOffset * -1f);
	}

	public void ShakeCamera(ulong cameraShakeProfile, float startDelay = 0f)
	{
		if (Settings.Get<CameraShake>().GetCameraShakeProfileByGUID(cameraShakeProfile) == null)
		{
			return;
		}
		ActiveCameraShakeData activeCameraShakeData = null;
		foreach (ActiveCameraShakeData activeCameraShakeDatum in ActiveCameraShakeData)
		{
			if (activeCameraShakeDatum.CameraShakeProfile == cameraShakeProfile)
			{
				activeCameraShakeData = activeCameraShakeDatum;
			}
		}
		if (activeCameraShakeData == null)
		{
			activeCameraShakeData = new ActiveCameraShakeData();
			activeCameraShakeData.CameraShakeProfile = cameraShakeProfile;
			ActiveCameraShakeData.Add(activeCameraShakeData);
		}
		activeCameraShakeData.StartTime = Time.unscaledTime + startDelay;
	}

	public bool IsGameOver()
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return false;
		}
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		if (currentHousehold.Data.WasSavedOnce)
		{
			return currentHousehold.Data.Characters.Count == 0;
		}
		return false;
	}

	public int GetLotLayer(ulong lotGUID)
	{
		if (!LotLayers.ContainsKey(lotGUID))
		{
			return 0;
		}
		return LotLayers[lotGUID].current;
	}

	public void SetLayerInLot(ulong lotGUID, int layer)
	{
		if (!LotLayers.ContainsKey(lotGUID))
		{
			LotLayers[lotGUID] = (layer, layer, layer);
		}
		LotLayers[lotGUID] = (layer, LotLayers[lotGUID].min, LotLayers[lotGUID].max);
	}

	public bool IsInTutorialThatShowsSubMenuBar()
	{
		if (EmotionsTutorialManager.Instance.IsInTutorial)
		{
			return true;
		}
		if (WantsTutorialManager.Instance.TutorialStep != WantsTutorialSteps.Inactive)
		{
			return true;
		}
		return false;
	}

	public SaveStatus CanSave()
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame || !SavedGameManager.Instance.IsGameLoaded)
		{
			return SaveStatus.NotLoaded;
		}
		if (IsGameOver())
		{
			return SaveStatus.GameOver;
		}
		if (GameLoadingManager.Instance.HasRequests)
		{
			return SaveStatus.PendingLoad;
		}
		if (GameSavingManager.Instance.HasRequests)
		{
			return SaveStatus.PendingSave;
		}
		if (IsInIntro)
		{
			return SaveStatus.InIntro;
		}
		if (ItemInPlacement != null || ItemInRotation != null || ItemInResize != null || ItemInScale != null)
		{
			return SaveStatus.ItemIssue;
		}
		if (SegmentInPlacement != null || PlatformInPlacement != null)
		{
			return SaveStatus.SegmentPlatformIssue;
		}
		return SaveStatus.CanSave;
	}
}
