using System.Collections.Generic;
using System.Reflection;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class HybridPlayer : MonoBehaviour
{
	[Header("References")]
	public HybridCamera HybridCamera;

	public Transform MainCameraTransform;

	public UIManager UIManager;

	public UniversalAdditionalCameraData UICameraData;

	[Header("Character Creator")]
	public Transform CharacterCreatorScene;

	public Transform DefaultCharacterCreatorLookTargetPosition;

	public CharacterVisual CharacterVisualInEdition;

	private List<InputBase> _inputs;

	public Vector2 StartClickPosition;

	public InputVector2 CameraMovement = new InputVector2
	{
		SmoothingSpeed = 8f
	};

	public InputButton ButtonConfirm = new InputButton();

	public InputButton ButtonUndo = new InputButton();

	public InputButton ButtonRedo = new InputButton();

	public InputButton ButtonCancel = new InputButton();

	public InputButton ButtonMenu = new InputButton();

	public InputButton ButtonToggleUI = new InputButton();

	public InputButton ButtonRightClick = new InputButton();

	public InputButton ButtonMiddleClick = new InputButton();

	public InputButton ButtonLeftShoulder = new InputButton();

	public InputButton ButtonRightShoulder = new InputButton();

	public InputButton ButtonDPadLeft = new InputButton();

	public InputButton ButtonDPadRight = new InputButton();

	public InputButton ButtonDPadDown = new InputButton();

	public InputButton ButtonDPadUp = new InputButton();

	public InputButton ButtonFloorUp = new InputButton();

	public InputButton ButtonFloorDown = new InputButton();

	public InputVector2 View = new InputVector2();

	public InputVector2 MousePosition = new InputVector2();

	public InputFloat Zoom = new InputFloat();

	public InputFloat Pivot = new InputFloat
	{
		SmoothingSpeed = 9f
	};

	public InputButton ButtonPauseTime = new InputButton();

	public InputButton ButtonTimeSpeed0 = new InputButton();

	public InputButton ButtonTimeSpeed1 = new InputButton();

	public InputButton ButtonTimeSpeed2 = new InputButton();

	public InputButton ButtonDelete = new InputButton();

	public InputButton ButtonToggleParaBuild = new InputButton();

	public InputButton ButtonTownMap = new InputButton();

	public InputButton ButtonCalendar = new InputButton();

	public InputButton ButtonFamilyTree = new InputButton();

	public InputButton ButtonSmallRotateItemLeft = new InputButton();

	public InputButton ButtonSmallRotateItemRight = new InputButton();

	public InputButton ButtonLargeRotateItem = new InputButton();

	public InputButton ButtonMoveWallVisibilityStateForwards = new InputButton();

	public InputButton ButtonMoveWallVisibilityStateBackwards = new InputButton();

	public InputButton ButtonBuildWall = new InputButton();

	public InputButton ButtonSearchBuildModeCatalogue = new InputButton();

	public InputButton ButtonDuplicateItem = new InputButton();

	public InputButton ButtonPipetteMode = new InputButton();

	public InputButton ButtonSledgehammerMode = new InputButton();

	public InputButton ButtonCatalog = new InputButton();

	public InputButton ButtonPhotoMode = new InputButton();

	public InputButton ButtonLotMode = new InputButton();

	public InputButton ButtonSelectAllCharactersInHousehold = new InputButton();

	public InputButton ButtonCenterCameraOnCharacter = new InputButton();

	public InputButton ButtonInspectorNextField = new InputButton();

	public InputButton ButtonInspectorPreviousField = new InputButton();

	public InputButton ButtonInspectorFieldSubmit = new InputButton();

	public InputButton ButtonQuickSave = new InputButton();

	public InputButton ButtonToggleGrid = new InputButton();

	public InputButton ButtonToggleAdvancedWidget = new InputButton();

	public InputButton ButtonIncreaseTerrainBrushSize = new InputButton();

	public InputButton ButtonDecreaseTerrainBrushSize = new InputButton();

	public InputButton ButtonIncreaseTerrainBrushIntensity = new InputButton();

	public InputButton ButtonDecreaseTerrainBrushIntensity = new InputButton();

	public Player Player { get; set; }

	public PlayerInput PlayerInput { get; private set; }

	public Vector2 MouseDelta { get; set; }

	public Vector2 CombinedMouseMovementDuringRightClickDrag { get; set; }

	public Rect CameraRect { get; private set; }

	public Vector3 ScreenCenterPosition { get; private set; }

	public Vector2 MousePosNormalized { get; private set; }

	public bool IsUsingGamePad => PlayerInput.currentControlScheme == "Gamepad";

	public bool HasInputFieldFocused { get; set; }

	public bool SkipFaultyMouseDelta { get; set; }

	public bool ForceTriggerCancelEscapeBackWithRightClick { get; set; }

	private void Start()
	{
		PlayerInput = GetComponent<PlayerInput>();
		_inputs = new List<InputBase>();
		FieldInfo[] fields = GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (typeof(InputBase).IsAssignableFrom(fieldInfo.FieldType))
			{
				InputBase inputBase = fieldInfo.GetValue(this) as InputBase;
				inputBase.InputName = fieldInfo.Name.Replace("Button", "");
				_inputs.Add(inputBase);
			}
		}
	}

	public bool IsInTownMap(bool checkForHouseholdStatus = true)
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame || (Player.State != GameStates.LiveMode && Player.State != GameStates.BuildMode))
		{
			return false;
		}
		if (checkForHouseholdStatus && (!HouseholdManager.Instance.HasCurrentHousehold || HouseholdManager.Instance.CurrentHousehold.IsTemporaryHousehold || HouseholdManager.Instance.CurrentHousehold.JustCameOutOfTheIntro))
		{
			return true;
		}
		if (Player.TownMapForFastTravelMethod != 0L)
		{
			return true;
		}
		return HybridCamera.FreeCamera.DistanceRatio >= Settings.Get<TownMap>().CameraRatioToShowTownMap;
	}

	private void LateUpdate()
	{
		foreach (InputBase input in _inputs)
		{
			input.Update();
		}
		GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
		if (currentSelectedGameObject != null && !currentSelectedGameObject.activeInHierarchy)
		{
			EventSystem.current.SetSelectedGameObject(null);
		}
		HasInputFieldFocused = IsCursorInsideInputField();
	}

	private void OnMoveCamera(InputValue value)
	{
		CameraMovement.SetValue(value.Get<Vector2>());
	}

	private void OnConfirm(InputValue value)
	{
		ButtonConfirm.SetValue(value.Get<float>());
	}

	private void OnUndo(InputValue value)
	{
		ButtonUndo.SetValue(value.Get<float>());
	}

	private void OnRedo(InputValue value)
	{
		ButtonRedo.SetValue(value.Get<float>());
	}

	private void OnCancel(InputValue value)
	{
		ButtonCancel.SetValue(value.Get<float>());
	}

	private void OnMenu(InputValue value)
	{
		ButtonMenu.SetValue(value.Get<float>());
	}

	private void OnToggleUI(InputValue value)
	{
		ButtonToggleUI.SetValue(value.Get<float>());
	}

	private void OnRightClick(InputValue value)
	{
		ButtonRightClick.SetValue(value.Get<float>());
	}

	private void OnMiddleClick(InputValue value)
	{
		ButtonMiddleClick.SetValue(value.Get<float>());
	}

	private void OnLeftShoulder(InputValue value)
	{
		ButtonLeftShoulder.SetValue(value.Get<float>());
	}

	private void OnRightShoulder(InputValue value)
	{
		ButtonRightShoulder.SetValue(value.Get<float>());
	}

	private void OnDPadLeft(InputValue value)
	{
		ButtonDPadLeft.SetValue(value.Get<float>());
	}

	private void OnDPadRight(InputValue value)
	{
		ButtonDPadRight.SetValue(value.Get<float>());
	}

	private void OnDPadDown(InputValue value)
	{
		ButtonDPadDown.SetValue(value.Get<float>());
	}

	private void OnDPadUp(InputValue value)
	{
		ButtonDPadUp.SetValue(value.Get<float>());
	}

	private void OnFloorUp(InputValue value)
	{
		ButtonFloorUp.SetValue(value.Get<float>());
	}

	private void OnFloorDown(InputValue value)
	{
		ButtonFloorDown.SetValue(value.Get<float>());
	}

	private void OnView(InputValue value)
	{
		MouseDelta = value.Get<Vector2>() * -Vector2.one * 0.0003f;
	}

	private void OnMousePosition(InputValue value)
	{
		MousePosition.SetValue(value.Get<Vector2>());
	}

	private void OnZoom(InputValue value)
	{
		Zoom.SetValue(value.Get<float>());
	}

	private void OnPivot(InputValue value)
	{
		Pivot.SetValue(value.Get<float>());
	}

	private void OnPauseTime(InputValue value)
	{
		ButtonPauseTime.SetValue(value.Get<float>());
	}

	private void OnTimeSpeed0(InputValue value)
	{
		ButtonTimeSpeed0.SetValue(value.Get<float>());
	}

	private void OnTimeSpeed1(InputValue value)
	{
		ButtonTimeSpeed1.SetValue(value.Get<float>());
	}

	private void OnTimeSpeed2(InputValue value)
	{
		ButtonTimeSpeed2.SetValue(value.Get<float>());
	}

	private void OnDelete(InputValue value)
	{
		ButtonDelete.SetValue(value.Get<float>());
	}

	private void OnToggleParaBuild(InputValue value)
	{
		ButtonToggleParaBuild.SetValue(value.Get<float>());
	}

	private void OnTownMap(InputValue value)
	{
		ButtonTownMap.SetValue(value.Get<float>());
	}

	private void OnCalendar(InputValue value)
	{
		ButtonCalendar.SetValue(value.Get<float>());
	}

	private void OnFamilyTree(InputValue value)
	{
		ButtonFamilyTree.SetValue(value.Get<float>());
	}

	private void OnSmallRotateItemLeft(InputValue value)
	{
		ButtonSmallRotateItemLeft.SetValue(value.Get<float>());
	}

	private void OnSmallRotateItemRight(InputValue value)
	{
		ButtonSmallRotateItemRight.SetValue(value.Get<float>());
	}

	private void OnLargeRotateItem(InputValue value)
	{
		ButtonLargeRotateItem.SetValue(value.Get<float>());
	}

	private void OnMoveWallVisibilityStateForwards(InputValue value)
	{
		ButtonMoveWallVisibilityStateForwards.SetValue(value.Get<float>());
	}

	private void OnMoveWallVisibilityStateBackwards(InputValue value)
	{
		ButtonMoveWallVisibilityStateBackwards.SetValue(value.Get<float>());
	}

	private void OnBuildWall(InputValue value)
	{
		ButtonBuildWall.SetValue(value.Get<float>());
	}

	private void OnSearchBuildModeCatalogue(InputValue value)
	{
		ButtonSearchBuildModeCatalogue.SetValue(value.Get<float>());
	}

	private void OnDuplicateItem(InputValue value)
	{
		ButtonDuplicateItem.SetValue(value.Get<float>());
	}

	private void OnPipetteMode(InputValue value)
	{
		ButtonPipetteMode.SetValue(value.Get<float>());
	}

	private void OnSledgehammerMode(InputValue value)
	{
		ButtonSledgehammerMode.SetValue(value.Get<float>());
	}

	private void OnCatalog(InputValue value)
	{
		ButtonCatalog.SetValue(value.Get<float>());
	}

	private void OnPhotoMode(InputValue value)
	{
		ButtonPhotoMode.SetValue(value.Get<float>());
	}

	private void OnLotMode(InputValue value)
	{
		ButtonLotMode.SetValue(value.Get<float>());
	}

	private void OnSelectAllCharactersInHousehold(InputValue value)
	{
		ButtonSelectAllCharactersInHousehold.SetValue(value.Get<float>());
	}

	private void OnCenterCameraOnCharacter(InputValue value)
	{
		ButtonCenterCameraOnCharacter.SetValue(value.Get<float>());
	}

	private void OnInspectorNextField(InputValue value)
	{
		ButtonInspectorNextField.SetValue(value.Get<float>());
	}

	private void OnInspectorPreviousField(InputValue value)
	{
		ButtonInspectorPreviousField.SetValue(value.Get<float>());
	}

	private void OnInspectorFieldSubmit(InputValue value)
	{
		ButtonInspectorFieldSubmit.SetValue(value.Get<float>());
	}

	private void OnQuickSave(InputValue value)
	{
		ButtonQuickSave.SetValue(value.Get<float>());
	}

	private void OnToggleGrid(InputValue value)
	{
		ButtonToggleGrid.SetValue(value.Get<float>());
	}

	private void OnToggleAdvancedWidget(InputValue value)
	{
		ButtonToggleAdvancedWidget.SetValue(value.Get<float>());
	}

	private void OnIncreaseTerrainBrushSize(InputValue value)
	{
		SystemManager.Instance.RegisterMessage(new MessageIncrementTerrainBrushSize
		{
			PlayerIndex = 0,
			BrushSizeIncrement = 0.05f
		});
	}

	private void OnDecreaseTerrainBrushSize(InputValue value)
	{
		SystemManager.Instance.RegisterMessage(new MessageIncrementTerrainBrushSize
		{
			PlayerIndex = 0,
			BrushSizeIncrement = -0.05f
		});
	}

	private void OnIncreaseTerrainBrushIntensity(InputValue value)
	{
		SystemManager.Instance.RegisterMessage(new MessageIncrementTerrainBrushIntensity
		{
			PlayerIndex = 0,
			BrushIntensityIncrement = 0.05f
		});
	}

	private void OnDecreaseTerrainBrushIntensity(InputValue value)
	{
		SystemManager.Instance.RegisterMessage(new MessageIncrementTerrainBrushIntensity
		{
			PlayerIndex = 0,
			BrushIntensityIncrement = -0.05f
		});
	}

	public void SetCameraRect(Rect rect)
	{
		CameraRect = rect;
		HybridCamera.Camera.rect = CameraRect;
		HybridCamera.UICamera.rect = CameraRect;
		ScreenCenterPosition = new Vector3((rect.x + rect.width * 0.5f) * (float)Screen.width, (rect.y + rect.height * 0.5f) * (float)Screen.height);
	}

	private bool IsCursorInsideInputField()
	{
		if (IsUsingGamePad)
		{
			return false;
		}
		GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
		if (currentSelectedGameObject != null)
		{
			if (!currentSelectedGameObject.activeInHierarchy)
			{
				return false;
			}
			if (currentSelectedGameObject.GetComponent<TMP_InputField>() != null)
			{
				return true;
			}
			if (currentSelectedGameObject.GetComponent<Toggle>() != null)
			{
				return true;
			}
		}
		return false;
	}
}
