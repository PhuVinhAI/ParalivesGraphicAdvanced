using System.Collections.Generic;
using System.Text;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIStoryboardElement : UIListItemBase, IPointerDownHandler, IEventSystemHandler
{
	[Header("References")]
	public RectTransform RectTransform;

	public TextMeshProUGUI LabelName;

	public TranslatedText LabelNameTranslatedText;

	public ParaButton ResizeHandleLeft;

	public ParaButton ResizeHandleRight;

	public RectTransform PanelHasDurationAndCanBeResized;

	public RectTransform PanelEvent;

	public Image PanelEventIcon;

	private UIStoryboardChannel _uiChannel;

	private bool _isDraggingToMove;

	private float _dragStartPositionX;

	private float _dragStartStoryboardElementDuration;

	private bool _isDragToResize;

	private bool _isDragToResizeWithRightHandle;

	private float _minimumElementWidth = 24f;

	private float DragStartStoryboardElementTime { get; set; }

	public UIStoryboards UIStoryboards { get; private set; }

	public StoryboardElement StoryboardElement { get; private set; }

	public bool HasBeenSorted { get; set; }

	public int OverlapOffet { get; set; }

	public void Refresh(UIStoryboards uiStoryboards, UIStoryboardChannel uiChannel, Storyboard storyboard, StoryboardElement storyboardElement)
	{
		UIStoryboards = uiStoryboards;
		_uiChannel = uiChannel;
		StoryboardElement = storyboardElement;
		bool flag = StoryboardManager.Instance.IsStoryboardElementTypeAnEvent(storyboardElement.Type);
		PanelEvent.gameObject.SetActive(flag);
		PanelHasDurationAndCanBeResized.gameObject.SetActive(!flag);
		if (flag)
		{
			PanelEventIcon.sprite = uiStoryboards.GetElementIcon(StoryboardElement.Type);
		}
		float x = (flag ? 0f : Mathf.Max(storyboardElement.Duration * uiStoryboards.PixelsPerUnit, _minimumElementWidth));
		RectTransform.sizeDelta = new Vector2(x, RectTransform.sizeDelta.y);
		float x2 = storyboardElement.Time * uiStoryboards.PixelsPerUnit;
		RectTransform.anchoredPosition = new Vector2(x2, (float)OverlapOffet * (0f - uiChannel.OffsetAmountWhenElementsOverlap));
		RefreshDisplayLabel();
		ResizeHandleLeft.Interactable = !_isDraggingToMove;
		ResizeHandleRight.Interactable = !_isDraggingToMove;
		if (!_isDraggingToMove && !_isDragToResize)
		{
			return;
		}
		float x3 = UIStoryboards.GetCurrentCursorPositionInUI().x;
		float num = (x3 - _dragStartPositionX) / UIStoryboards.PixelsPerUnit;
		int index = StoryboardManager.IndexOfStoryboard(storyboard.GUID);
		int index2 = StoryboardManager.IndexOfStoryboardElement(storyboard, storyboardElement.GUID);
		float num2 = DragStartStoryboardElementTime;
		if (_isDraggingToMove || (_isDragToResize && !_isDragToResizeWithRightHandle))
		{
			num2 = DragStartStoryboardElementTime + num;
			if (!InputManager.Alt)
			{
				num2 = SnapTime(num2, _isDragToResize, _isDraggingToMove);
			}
			num2 = Mathf.Max(0f, num2);
			if (_isDragToResize && !_isDragToResizeWithRightHandle)
			{
				num2 = Mathf.Clamp(num2, 0f, DragStartStoryboardElementTime + _dragStartStoryboardElementDuration);
			}
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboard.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).SetTime(num2);
			float num3 = num2 - DragStartStoryboardElementTime;
			if (_isDraggingToMove && !_isDragToResize)
			{
				foreach (UIStoryboardElement allSelectedStoryboardElement in UIStoryboards.GetAllSelectedStoryboardElements())
				{
					if (allSelectedStoryboardElement != this)
					{
						int index3 = StoryboardManager.IndexOfStoryboardElement(storyboard, allSelectedStoryboardElement.StoryboardElement.GUID);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboard.GUID).StoryboardElements_GetArrayElement(index3, allSelectedStoryboardElement.StoryboardElement.GUID).SetTime(allSelectedStoryboardElement.DragStartStoryboardElementTime + num3);
					}
				}
			}
		}
		if (_isDragToResize)
		{
			float num4 = 0f;
			if (_isDragToResizeWithRightHandle)
			{
				num4 = _dragStartStoryboardElementDuration + num;
				if (!InputManager.Alt)
				{
					num4 = SnapTime(num4 + StoryboardElement.Time, snapToOtherSelectedElements: true, alsoSnapEndOfElementToOtherElements: false) - StoryboardElement.Time;
				}
			}
			else
			{
				num4 = _dragStartStoryboardElementDuration - (num2 - DragStartStoryboardElementTime);
			}
			num4 = Mathf.Max(0f, num4);
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboard.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).SetDuration(num4);
		}
		if (Input.GetMouseButtonUp(0))
		{
			_isDraggingToMove = false;
			_isDragToResize = false;
			UIStoryboards.IsDraggingOrResizingAnElement = false;
			if (Mathf.Abs(x3 - _dragStartPositionX) < 3f && !InputManager.Shift && !InputManager.ControlOrCommand)
			{
				UIStoryboards.DeselectAllOtherElements(StoryboardElement);
			}
		}
	}

	private float SnapTime(float value, bool snapToOtherSelectedElements, bool alsoSnapEndOfElementToOtherElements)
	{
		Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
		if (storyboardByGUID.SnapToTimeInterval && storyboardByGUID.SnapTimeInterval > 0f)
		{
			return Mathf.Round(value / storyboardByGUID.SnapTimeInterval) * storyboardByGUID.SnapTimeInterval;
		}
		float snapTresholdInPixels;
		float closestSnapPoint;
		float closestDistance;
		if (storyboardByGUID.SnapToOtherElements)
		{
			snapTresholdInPixels = 15f;
			closestSnapPoint = -1f;
			closestDistance = float.MaxValue;
			foreach (UIStoryboardElement allStoryboardElement in UIStoryboards.GetAllStoryboardElements())
			{
				if (!(allStoryboardElement == this) && (!allStoryboardElement.IsOn || snapToOtherSelectedElements))
				{
					FindClosestSnapPoint(allStoryboardElement.StoryboardElement.Time, 0f);
					FindClosestSnapPoint(allStoryboardElement.StoryboardElement.Time + allStoryboardElement.StoryboardElement.Duration, 0f);
					if (alsoSnapEndOfElementToOtherElements)
					{
						FindClosestSnapPoint(allStoryboardElement.StoryboardElement.Time, StoryboardElement.Duration);
						FindClosestSnapPoint(allStoryboardElement.StoryboardElement.Time + allStoryboardElement.StoryboardElement.Duration, StoryboardElement.Duration);
					}
				}
			}
			if (closestSnapPoint != -1f)
			{
				return closestSnapPoint;
			}
		}
		return value;
		void FindClosestSnapPoint(float snapPoint, float offset)
		{
			float num = Mathf.Abs(value + offset - snapPoint) * UIStoryboards.PixelsPerUnit;
			if (num <= snapTresholdInPixels && num < closestDistance)
			{
				closestSnapPoint = snapPoint - offset;
				closestDistance = num;
			}
		}
	}

	public void RefreshDisplayLabel()
	{
		LabelNameTranslatedText.Key = StoryboardElement.DisplayName;
		LabelNameTranslatedText.SetParameters();
		if (StoryboardElement.Type == StoryboardElementType.CharacterAnimation)
		{
			LabelNameTranslatedText.Key = "";
			AnimationUnit animationByGUID = Settings.Get<Animations>().GetAnimationByGUID(StoryboardElement.AnimationContainer);
			AssetData asset = AssetManager.Instance.GetAsset(StoryboardElement.Animation);
			if (animationByGUID != null)
			{
				LabelName.text = animationByGUID.DisplayName;
			}
			else if (asset != null)
			{
				LabelName.text = asset.FileNameNoExtension;
			}
			else
			{
				LabelNameTranslatedText.Key = "UIStoryboard_NoAnimationSelected";
			}
		}
		else if (StoryboardElement.Type == StoryboardElementType.CharacterInteraction)
		{
			InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(StoryboardElement.Interaction);
			LabelNameTranslatedText.Key = "";
			if (interactionByGUID == null)
			{
				LabelNameTranslatedText.Key = "UIStoryboard_NoInteractionSelected";
			}
			else
			{
				LabelName.text = interactionByGUID.DisplayName;
			}
		}
		else if (StoryboardElement.Type == StoryboardElementType.TimeOfDay)
		{
			LabelNameTranslatedText.Key = "";
			LabelName.text = FormatService.GetTimeOfDay(StoryboardElement.TimeOfDay, Settings.Get<GeneralOptions>().Hour24Mode);
		}
		else if (StoryboardElement.Type == StoryboardElementType.TimeSpeed)
		{
			LabelNameTranslatedText.Key = "UIStoryboard_SpeedSelected";
			LabelNameTranslatedText.SetParameters(StoryboardElement.TimeSpeed.ToString());
		}
		else if (StoryboardElement.Type == StoryboardElementType.Text)
		{
			LabelNameTranslatedText.Key = "";
			if (StoryboardElement.Text == null || StoryboardElement.Text.Length == 0)
			{
				LabelNameTranslatedText.Key = "UIStoryboard_NoTextSelected";
			}
			else
			{
				LabelName.text = StoryboardElement.Text;
			}
		}
		else if (StoryboardElement.Type == StoryboardElementType.Image)
		{
			AssetData asset2 = AssetManager.Instance.GetAsset(StoryboardElement.Image);
			LabelNameTranslatedText.Key = "";
			if (asset2 == null)
			{
				LabelNameTranslatedText.Key = "UIStoryboard_NoImageSelected";
			}
			else
			{
				LabelName.text = asset2.FileNameNoExtension;
			}
		}
		else
		{
			if ((StoryboardElement.Type != StoryboardElementType.HideItem && StoryboardElement.Type != StoryboardElementType.AnimateItemAppearing) || StoryboardElement.Items == null)
			{
				return;
			}
			LabelNameTranslatedText.Key = "";
			StringBuilder stringBuilder = new StringBuilder();
			int num = ((StoryboardElement.Items != null) ? StoryboardElement.Items.Length : 0);
			if (StoryboardElement.Type == StoryboardElementType.HideItem)
			{
				stringBuilder.Append(TranslationManager.Get("UIStoryboard_HidesXItems", num));
			}
			else if (StoryboardElement.Type == StoryboardElementType.AnimateItemAppearing)
			{
				stringBuilder.Append(TranslationManager.Get("UIStoryboard_AnimateItemAppearingAssignedItems", num));
			}
			for (int i = 0; i < num; i++)
			{
				ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(StoryboardElement.Items[i].ItemInstanceID);
				if (itemByInstanceID == null)
				{
					stringBuilder.Append(TranslationManager.Get("UIStoryboard_UnknownItemInstanceID", StoryboardElement.Items[i].ItemInstanceID.ToString()));
					continue;
				}
				CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemByInstanceID.CatalogueGUID);
				if (itemByGUID == null)
				{
					stringBuilder.Append(TranslationManager.Get("UIStoryboard_UnknownItemInstanceIDAndGUID", StoryboardElement.Items[i].ItemInstanceID.ToString(), itemByInstanceID.CatalogueGUID.ToString()));
				}
				else
				{
					stringBuilder.Append("\n   " + itemByGUID.DisplayName);
				}
			}
			LabelName.text = stringBuilder.ToString();
		}
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		base.OnPointerDown(eventData);
		if (eventData.button == PointerEventData.InputButton.Left || eventData.button == PointerEventData.InputButton.Right)
		{
			if (!base.IsOn && !InputManager.Shift && !InputManager.ControlOrCommand)
			{
				UIStoryboards.DeselectAllOtherElements(StoryboardElement);
			}
			base.IsOn = true;
		}
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			StartDragToMove();
		}
	}

	public void StartDragToMove()
	{
		_isDraggingToMove = true;
		StartDrag();
	}

	public void StartDragToResize(bool isResizeTowardsRight)
	{
		_isDragToResize = true;
		_isDragToResizeWithRightHandle = isResizeTowardsRight;
		StartDrag();
	}

	private void StartDrag()
	{
		_dragStartPositionX = UIStoryboards.GetCurrentCursorPositionInUI().x;
		DragStartStoryboardElementTime = StoryboardElement.Time;
		_dragStartStoryboardElementDuration = StoryboardElement.Duration;
		UIStoryboards.IsDraggingOrResizingAnElement = true;
		foreach (UIStoryboardElement allSelectedStoryboardElement in UIStoryboards.GetAllSelectedStoryboardElements())
		{
			allSelectedStoryboardElement.DragStartStoryboardElementTime = allSelectedStoryboardElement.StoryboardElement.Time;
		}
	}

	protected override void OnRightClick()
	{
		OpenContextualMenu();
	}

	public void OpenContextualMenu()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		list.Add(new UIContextMenuItemData
		{
			ItemName = TranslationManager.Get("General_Delete"),
			ClickAction = delegate
			{
				foreach (UIStoryboardElement allSelectedStoryboardElement in UIStoryboards.GetAllSelectedStoryboardElements())
				{
					allSelectedStoryboardElement.OnDelete();
				}
			}
		});
		list.Add(new UIContextMenuItemData
		{
			ItemName = TranslationManager.Get("General_Duplicate"),
			ClickAction = delegate
			{
				foreach (UIStoryboardElement allSelectedStoryboardElement2 in UIStoryboards.GetAllSelectedStoryboardElements())
				{
					StoryboardElementDuplicator.Duplicate(allSelectedStoryboardElement2.StoryboardElement, Settings.Get<Storyboards>().GetStoryboardIndex(StoryboardManager.Instance.CurrentStoryboardBeingEdited));
				}
			}
		});
		if (StoryboardElement.Type == StoryboardElementType.Camera)
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_SetCamPosAtStart"),
				ClickAction = delegate
				{
					StoryboardManager.Instance.SetStoryboardElementStartCameraPosition(Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited), StoryboardElement, 0uL);
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_SetCamPosAtEnd"),
				ClickAction = delegate
				{
					StoryboardManager.Instance.SetStoryboardElementEndCameraPosition(Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited), StoryboardElement, 0uL);
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_SetCamPosAtStartRelativeToSelectedChara"),
				ClickAction = delegate
				{
					ulong relativeToCharacterOrItemOfGUID = 0uL;
					if (PlayerManager.Instance.Players[0].ItemSelected != null)
					{
						relativeToCharacterOrItemOfGUID = (ulong)PlayerManager.Instance.Players[0].ItemSelected.InstanceID;
					}
					else if (PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID.Count > 0)
					{
						relativeToCharacterOrItemOfGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID[0];
					}
					StoryboardManager.Instance.SetStoryboardElementStartCameraPosition(Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited), StoryboardElement, relativeToCharacterOrItemOfGUID);
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_SetCamPosAtEndRelativeToSelectedChara"),
				ClickAction = delegate
				{
					ulong relativeToCharacterOrItemOfGUID = 0uL;
					if (PlayerManager.Instance.Players[0].ItemSelected != null)
					{
						relativeToCharacterOrItemOfGUID = (ulong)PlayerManager.Instance.Players[0].ItemSelected.InstanceID;
					}
					else if (PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID.Count > 0)
					{
						relativeToCharacterOrItemOfGUID = PlayerManager.Instance.GetHybridPlayer(0).Player.SelectedCharactersGUID[0];
					}
					StoryboardManager.Instance.SetStoryboardElementEndCameraPosition(Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited), StoryboardElement, relativeToCharacterOrItemOfGUID);
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_SetViewToCamPos"),
				ClickAction = delegate
				{
					if (StoryboardElement.PlayerView != null)
					{
						HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(0);
						hybridPlayer.HybridCamera.FreeCamera.LookTarget.position = StoryboardElement.PlayerView.CameraPosition;
						hybridPlayer.HybridCamera.FreeCamera.LookTarget.localEulerAngles = StoryboardElement.PlayerView.CameraRotation;
						hybridPlayer.HybridCamera.FreeCamera.Distance = StoryboardElement.PlayerView.CameraDistance;
						hybridPlayer.HybridCamera.FreeCamera.TargetDistance = StoryboardElement.PlayerView.CameraDistance;
						hybridPlayer.HybridCamera.FreeCamera.XAngleRatio = StoryboardElement.PlayerView.CameraXAngleRatio;
						hybridPlayer.Player.SetLayerInLot(0uL, StoryboardElement.PlayerView.CurrentSelectedFloorLayer);
					}
				}
			});
		}
		if (StoryboardElement.Type == StoryboardElementType.PlayerViewPosition)
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_SetPlayerViewToCurrent"),
				ClickAction = delegate
				{
					StoryboardManager.Instance.SetStoryboardElementPlayerView(Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited), StoryboardElement);
				}
			});
		}
		if (StoryboardElement.Type == StoryboardElementType.TimeOfDay)
		{
			UIStoryboardElementEditTimeOfDay editTimeOfDay = new UIStoryboardElementEditTimeOfDay
			{
				TimeOfDay = StoryboardElement.TimeOfDay
			};
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_SelectTimeOfDay"),
				ClickAction = delegate
				{
					UI.Get<UIInspectorPopup>(UIStoryboards.PlayerOwnerIndex).Show(editTimeOfDay, TranslationManager.Get("UIStoryboard_SelectTimeOfDay"), null, null, delegate
					{
						Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, StoryboardElement.GUID);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetTimeOfDay(editTimeOfDay.TimeOfDay);
					});
				}
			});
		}
		if (StoryboardElement.Type == StoryboardElementType.AudioDiegeticTransition)
		{
			UIStoryboardElementAudioDiegeticTransitionSpatialBlend editAudioDiegeticTransitionSpatialBlend = new UIStoryboardElementAudioDiegeticTransitionSpatialBlend
			{
				AudioDiegeticTransitionSpatialBlend = StoryboardElement.AudioDiegeticTransitionSpatialBlend
			};
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_SelectAudioSpatialBlendValue"),
				ClickAction = delegate
				{
					UI.Get<UIInspectorPopup>(UIStoryboards.PlayerOwnerIndex).Show(editAudioDiegeticTransitionSpatialBlend, TranslationManager.Get("UIStoryboard_SelectAudioSpatialBlendDescriptive"), null, null, delegate
					{
						Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, StoryboardElement.GUID);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetAudioDiegeticTransitionSpatialBlend(editAudioDiegeticTransitionSpatialBlend.AudioDiegeticTransitionSpatialBlend);
					});
				}
			});
		}
		if (StoryboardElement.Type == StoryboardElementType.TimeSpeed)
		{
			UIStoryboardElementEditTimeSpeed editTimeSpeed = new UIStoryboardElementEditTimeSpeed
			{
				TimeSpeed = StoryboardElement.TimeSpeed
			};
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_SelectTimeSpeed"),
				ClickAction = delegate
				{
					UI.Get<UIInspectorPopup>(UIStoryboards.PlayerOwnerIndex).Show(editTimeSpeed, TranslationManager.Get("UIStoryboard_SelectTimeSpeed"), null, null, delegate
					{
						Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, StoryboardElement.GUID);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetTimeSpeed(editTimeSpeed.TimeSpeed);
					});
				}
			});
		}
		if (StoryboardElement.Type == StoryboardElementType.CameraShake)
		{
			UIStoryboardElementEditCameraShake editCameraShake = new UIStoryboardElementEditCameraShake
			{
				CameraShakeProfile = StoryboardElement.CameraShakeProfile
			};
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_SelectCameraShakeProfile"),
				ClickAction = delegate
				{
					UI.Get<UIInspectorPopup>(UIStoryboards.PlayerOwnerIndex).Show(editCameraShake, TranslationManager.Get("UIStoryboard_SelectCameraShakeProfile"), null, null, delegate
					{
						Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, StoryboardElement.GUID);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetCameraShakeProfile(editCameraShake.CameraShakeProfile);
					});
				}
			});
		}
		if (StoryboardElement.Type == StoryboardElementType.CameraPerspective)
		{
			UIStoryboardElementEditPerspective editCameraPerspective = new UIStoryboardElementEditPerspective
			{
				IsOrthographic = StoryboardElement.IsOrthographic,
				FieldOfViewAtStart = StoryboardElement.FieldOfViewAtStart,
				FieldOfViewAtEnd = StoryboardElement.FieldOfViewAtEnd,
				OrthographicSizeAtStart = StoryboardElement.OrthographicSizeAtStart,
				OrthographicSizeAtEnd = StoryboardElement.OrthographicSizeAtEnd
			};
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_SelectCameraPerspectiveOptions"),
				ClickAction = delegate
				{
					UI.Get<UIInspectorPopup>(UIStoryboards.PlayerOwnerIndex).Show(editCameraPerspective, TranslationManager.Get("UIStoryboard_SelectCameraPerspectiveOptions"), null, null, delegate
					{
						Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, StoryboardElement.GUID);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetIsOrthographic(editCameraPerspective.IsOrthographic);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetFieldOfViewAtStart(editCameraPerspective.FieldOfViewAtStart);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetFieldOfViewAtEnd(editCameraPerspective.FieldOfViewAtEnd);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetOrthographicSizeAtStart(editCameraPerspective.OrthographicSizeAtStart);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetOrthographicSizeAtEnd(editCameraPerspective.OrthographicSizeAtEnd);
					});
				}
			});
		}
		if (StoryboardElement.Type == StoryboardElementType.Text)
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_EditText"),
				ClickAction = delegate
				{
					Settings.Get<Storyboards>();
					UI.Get<UIForm>(0).Show("UIStoryboard_EditText", new UIFormItemData
					{
						LabelKey = "UIStoryboard_Text",
						InputFieldText = StoryboardElement.Text,
						Multiline = true,
						CharacterLimit = 10000,
						SetAction = delegate(int index, string newText)
						{
							if (newText != null)
							{
								Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
								int index2 = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
								int index3 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, StoryboardElement.GUID);
								Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index2, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index3, StoryboardElement.GUID).SetText(newText);
							}
						}
					});
				}
			});
			UIStoryboardElementEditText editText = new UIStoryboardElementEditText
			{
				Text = StoryboardElement.Text,
				TextColor = StoryboardElement.TextColor,
				TextSize = StoryboardElement.TextSize,
				TextAlignment = StoryboardElement.TextAlignment
			};
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_EditTextOptions"),
				ClickAction = delegate
				{
					UI.Get<UIInspectorPopup>(UIStoryboards.PlayerOwnerIndex).Show(editText, TranslationManager.Get("UIStoryboard_EditTextOptions"), null, null, delegate
					{
						Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, StoryboardElement.GUID);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetText(editText.Text);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetTextColor(editText.TextColor);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetTextAlignment(editText.TextAlignment);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetTextSize(editText.TextSize);
					});
				}
			});
		}
		if (StoryboardElement.Type == StoryboardElementType.Image)
		{
			UIStoryboardElementEditImage editImage = new UIStoryboardElementEditImage
			{
				Image = StoryboardElement.Image,
				Scale = StoryboardElement.Scale,
				Offset = StoryboardElement.Offset
			};
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_EditImage"),
				ClickAction = delegate
				{
					UI.Get<UIInspectorPopup>(UIStoryboards.PlayerOwnerIndex).Show(editImage, TranslationManager.Get("UIStoryboard_EditImage"), null, null, delegate
					{
						Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, StoryboardElement.GUID);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetImage(editImage.Image);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetScale(editImage.Scale);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetOffset(editImage.Offset);
					});
				}
			});
		}
		if (StoryboardElement.Type == StoryboardElementType.Camera || StoryboardElement.Type == StoryboardElementType.BlackBars)
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_EditItemFading"),
				ClickAction = delegate
				{
					if (StoryboardElement.FadeInOut == null)
					{
						StoryboardElement.FadeInOut = new StoryboardFadeInOutDuration();
					}
					UI.Get<UIInspectorPopup>(UIStoryboards.PlayerOwnerIndex).Show(StoryboardElement.FadeInOut, TranslationManager.Get("UIStoryboard_EditItemFading"), null, null, delegate
					{
						Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, StoryboardElement.GUID);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).FadeInOut.SetInDuration(StoryboardElement.FadeInOut.InDuration);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).FadeInOut.SetInEasing(StoryboardElement.FadeInOut.InEasing);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).FadeInOut.SetOutDuration(StoryboardElement.FadeInOut.OutDuration);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).FadeInOut.SetOutEasing(StoryboardElement.FadeInOut.OutEasing);
					});
				}
			});
		}
		if (StoryboardElement.Type == StoryboardElementType.Audio)
		{
			UIStoryboardElementEditAudio editAudio = new UIStoryboardElementEditAudio
			{
				AudioContainer = StoryboardElement.AudioContainer
			};
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_SelectAudioToPlay"),
				ClickAction = delegate
				{
					UI.Get<UIInspectorPopup>(UIStoryboards.PlayerOwnerIndex).Show(editAudio, TranslationManager.Get("UIStoryboard_SelectAudioToPlay"), null, null, delegate
					{
						Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, StoryboardElement.GUID);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetAudioContainer(editAudio.AudioContainer);
					});
				}
			});
		}
		if (StoryboardManager.Instance.IsStoryboardElementTiedToCharacters(StoryboardElement.Type))
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_AssignSelectedCharacter"),
				ClickAction = delegate
				{
					foreach (UIStoryboardElement allSelectedStoryboardElement3 in UIStoryboards.GetAllSelectedStoryboardElements())
					{
						if (StoryboardManager.Instance.IsStoryboardElementTiedToCharacters(allSelectedStoryboardElement3.StoryboardElement.Type))
						{
							StoryboardManager.Instance.AssignStoryboardElementToSelectedCharacters(allSelectedStoryboardElement3.StoryboardElement.GUID, setTheirPositionAsWell: false);
						}
					}
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_AssignSelectedCharacterAndSetPos"),
				ClickAction = delegate
				{
					foreach (UIStoryboardElement allSelectedStoryboardElement4 in UIStoryboards.GetAllSelectedStoryboardElements())
					{
						if (StoryboardManager.Instance.IsStoryboardElementTiedToCharacters(allSelectedStoryboardElement4.StoryboardElement.Type))
						{
							StoryboardManager.Instance.AssignStoryboardElementToSelectedCharacters(allSelectedStoryboardElement4.StoryboardElement.GUID, setTheirPositionAsWell: true);
						}
					}
				}
			});
		}
		if (StoryboardElement.Type == StoryboardElementType.CharacterPositionAndRotation)
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_SetToCurrentPosition"),
				ClickAction = delegate
				{
					foreach (UIStoryboardElement allSelectedStoryboardElement5 in UIStoryboards.GetAllSelectedStoryboardElements())
					{
						if (allSelectedStoryboardElement5.StoryboardElement.Type == StoryboardElementType.CharacterPositionAndRotation)
						{
							StoryboardManager.Instance.AssignStoryboardElementPositionAndRotation(allSelectedStoryboardElement5.StoryboardElement.GUID, usePositionOfFirstSelectedCharacter: false);
						}
					}
				}
			});
			if (StoryboardElement.Characters.Length >= 2)
			{
				list.Add(new UIContextMenuItemData
				{
					ItemName = TranslationManager.Get("UIStoryboard_SetToFirstCharactersPosition"),
					ClickAction = delegate
					{
						foreach (UIStoryboardElement allSelectedStoryboardElement6 in UIStoryboards.GetAllSelectedStoryboardElements())
						{
							if (allSelectedStoryboardElement6.StoryboardElement.Type == StoryboardElementType.CharacterPositionAndRotation)
							{
								StoryboardManager.Instance.AssignStoryboardElementPositionAndRotation(allSelectedStoryboardElement6.StoryboardElement.GUID, usePositionOfFirstSelectedCharacter: true);
							}
						}
					}
				});
			}
			UIStoryboardElementEditCharacterPosition editCharacterPosition = new UIStoryboardElementEditCharacterPosition
			{
				ShouldResetPositionIfCharacterIsNotAnimated = StoryboardElement.ShouldResetPositionIfCharacterIsNotAnimated
			};
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_EditPositionSettings"),
				ClickAction = delegate
				{
					UI.Get<UIInspectorPopup>(UIStoryboards.PlayerOwnerIndex).Show(editCharacterPosition, TranslationManager.Get("UIStoryboard_EditPositionSettings"), null, null, delegate
					{
						Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, StoryboardElement.GUID);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetShouldResetPositionIfCharacterIsNotAnimated(editCharacterPosition.ShouldResetPositionIfCharacterIsNotAnimated);
					});
				}
			});
		}
		if (StoryboardElement.Type == StoryboardElementType.CharacterAnimation)
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_SelectAnimation"),
				ClickAction = delegate
				{
					AssetManager.Instance.ShowAssetSelectionUI(RectTransform, UIStoryboards.PlayerOwnerIndex, StoryboardElement.Animation, AssetType.Animation, OnAnimationAssetSelected);
				}
			});
			UIStoryboardElementEditCharacterAnimation editAnimationParameters = new UIStoryboardElementEditCharacterAnimation
			{
				Animation = StoryboardElement.Animation,
				AnimationContainer = StoryboardElement.AnimationContainer,
				AnimationFadeInDuration = StoryboardElement.AnimationFadeInDuration,
				FreezeAnimationPose = StoryboardElement.FreezeAnimationPose,
				FreezeAnimationPoseNormalizedTime = StoryboardElement.FreezeAnimationPoseNormalizedTime
			};
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_EditAnimationParameters"),
				ClickAction = delegate
				{
					UI.Get<UIInspectorPopup>(UIStoryboards.PlayerOwnerIndex).Show(editAnimationParameters, TranslationManager.Get("UIStoryboard_EditAnimationParameters"), null, null, delegate
					{
						Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, StoryboardElement.GUID);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetAnimation(editAnimationParameters.Animation);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetAnimationContainer(editAnimationParameters.AnimationContainer);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetAnimationFadeInDuration(editAnimationParameters.AnimationFadeInDuration);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetFreezeAnimationPose(editAnimationParameters.FreezeAnimationPose);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetFreezeAnimationPoseNormalizedTime(editAnimationParameters.FreezeAnimationPoseNormalizedTime);
					});
				}
			});
		}
		if (StoryboardElement.Type == StoryboardElementType.Fog)
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_EditFog"),
				ClickAction = delegate
				{
					if (StoryboardElement.Fog == null)
					{
						StoryboardElement.Fog = new StoryboardFog();
					}
					UI.Get<UIInspectorPopup>(UIStoryboards.PlayerOwnerIndex).Show(StoryboardElement.Fog, TranslationManager.Get("UIStoryboard_EditFog"), null, null, delegate
					{
						Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, StoryboardElement.GUID);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).Fog.SetFogIntensity(StoryboardElement.Fog.FogIntensity);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).Fog.SetOverrideFogColor(StoryboardElement.Fog.OverrideFogColor);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).Fog.SetFogColor(StoryboardElement.Fog.FogColor);
					});
				}
			});
		}
		if (StoryboardElement.Type == StoryboardElementType.HideItem || StoryboardElement.Type == StoryboardElementType.AnimateItemAppearing)
		{
			if (PlayerManager.Instance.Players[0].ItemSelected != null)
			{
				list.Add(new UIContextMenuItemData
				{
					ItemName = TranslationManager.Get("UIStoryboard_AddSelectedItem"),
					ClickAction = delegate
					{
						foreach (UIStoryboardElement allSelectedStoryboardElement7 in UIStoryboards.GetAllSelectedStoryboardElements())
						{
							if (allSelectedStoryboardElement7.StoryboardElement.Type == StoryboardElementType.HideItem || allSelectedStoryboardElement7.StoryboardElement.Type == StoryboardElementType.AnimateItemAppearing)
							{
								StoryboardElement storyboardElement = allSelectedStoryboardElement7.StoryboardElement;
								Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
								int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
								int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, storyboardElement.GUID);
								int num = ((storyboardElement.Items != null) ? storyboardElement.Items.Length : 0);
								ulong newGUID = AssetManager.GetNewGUID();
								Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).Items_SetArraySize(num + 1);
								Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).Items_GetArrayElement(num, newGUID)
									.SetGUID(newGUID);
								Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).Items_GetArrayElement(num, newGUID)
									.SetItemInstanceID(PlayerManager.Instance.Players[0].ItemSelected.InstanceID);
							}
						}
					}
				});
				list.Add(new UIContextMenuItemData
				{
					ItemName = TranslationManager.Get("UIStoryboard_RemoveSelectedItem"),
					ClickAction = delegate
					{
						ItemObjectRoot itemSelected = PlayerManager.Instance.Players[0].ItemSelected;
						foreach (UIStoryboardElement allSelectedStoryboardElement8 in UIStoryboards.GetAllSelectedStoryboardElements())
						{
							if (allSelectedStoryboardElement8.StoryboardElement.Type == StoryboardElementType.HideItem || allSelectedStoryboardElement8.StoryboardElement.Type == StoryboardElementType.AnimateItemAppearing)
							{
								StoryboardElement storyboardElement = allSelectedStoryboardElement8.StoryboardElement;
								if (storyboardElement.Items != null)
								{
									Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
									int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
									int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, storyboardElement.GUID);
									for (int i = 0; i < storyboardElement.Items.Length; i++)
									{
										if (storyboardElement.Items[i].ItemInstanceID == itemSelected.InstanceID)
										{
											Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).Items_RemoveAtIndex(i);
											i--;
										}
									}
								}
							}
						}
					}
				});
			}
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_RemoveAllItem"),
				ClickAction = delegate
				{
					_ = PlayerManager.Instance.Players[0].ItemSelected;
					foreach (UIStoryboardElement allSelectedStoryboardElement9 in UIStoryboards.GetAllSelectedStoryboardElements())
					{
						if (allSelectedStoryboardElement9.StoryboardElement.Type == StoryboardElementType.HideItem || allSelectedStoryboardElement9.StoryboardElement.Type == StoryboardElementType.AnimateItemAppearing)
						{
							StoryboardElement storyboardElement = allSelectedStoryboardElement9.StoryboardElement;
							if (storyboardElement.Items != null)
							{
								Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
								int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
								int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, storyboardElement.GUID);
								Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, storyboardElement.GUID).Items_SetArraySize(0);
							}
						}
					}
				}
			});
		}
		if (StoryboardElement.Type == StoryboardElementType.AnimateItemAppearing)
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_EditItemAppearAnimationParameters"),
				ClickAction = delegate
				{
					if (StoryboardElement.ItemAppearAnimation == null)
					{
						StoryboardElement.ItemAppearAnimation = new StoryboardItemAppearAnimation();
					}
					UI.Get<UIInspectorPopup>(UIStoryboards.PlayerOwnerIndex).Show(StoryboardElement.ItemAppearAnimation, TranslationManager.Get("UIStoryboard_EditItemAppearAnimationParameters"), null, null, delegate
					{
						Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, StoryboardElement.GUID);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).ItemAppearAnimation.SetAnimation(StoryboardElement.ItemAppearAnimation.Animation);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).ItemAppearAnimation.SetAssignedItemFiltering(StoryboardElement.ItemAppearAnimation.AssignedItemFiltering);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).ItemAppearAnimation.SetInvertOrder(StoryboardElement.ItemAppearAnimation.InvertOrder);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).ItemAppearAnimation.SetPlayItemAppearAnimationTween(StoryboardElement.ItemAppearAnimation.PlayItemAppearAnimationTween);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).ItemAppearAnimation.SetStartDelayInSeconds(StoryboardElement.ItemAppearAnimation.StartDelayInSeconds);
					});
				}
			});
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_SetCurrentPosAsPivotForAppearAnim"),
				ClickAction = delegate
				{
					Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
					int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
					int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, StoryboardElement.GUID);
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).ItemAppearAnimation.SetPivotNormal(PlayerManager.Instance.HybridPlayer1.MainCameraTransform.right);
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).ItemAppearAnimation.SetPivotPosition(PlayerManager.Instance.HybridPlayer1.MainCameraTransform.position - PlayerManager.Instance.HybridPlayer1.MainCameraTransform.right * 1000f);
				}
			});
		}
		if (StoryboardElement.Type == StoryboardElementType.DepthOfField)
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_EditDepthOfField"),
				ClickAction = delegate
				{
					if (StoryboardElement.DepthOfField == null)
					{
						StoryboardElement.DepthOfField = new StoryboardDepthOfField();
					}
					UI.Get<UIInspectorPopup>(UIStoryboards.PlayerOwnerIndex).Show(StoryboardElement.DepthOfField, TranslationManager.Get("UIStoryboard_EditDepthOfField"), null, null, delegate
					{
						Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, StoryboardElement.GUID);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).DepthOfField.SetFocusDistance(StoryboardElement.DepthOfField.FocusDistance);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).DepthOfField.SetFocalLength(StoryboardElement.DepthOfField.FocalLength);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).DepthOfField.SetAperture(StoryboardElement.DepthOfField.Aperture);
					});
				}
			});
		}
		if (StoryboardElement.Type == StoryboardElementType.Filter)
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_EditFilter"),
				ClickAction = delegate
				{
					if (StoryboardElement.Filter == null)
					{
						StoryboardElement.Filter = new StoryboardPostProcessingFilter();
					}
					UI.Get<UIInspectorPopup>(UIStoryboards.PlayerOwnerIndex).Show(StoryboardElement.Filter, TranslationManager.Get("UIStoryboard_EditFilter"), null, null, delegate
					{
						Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, StoryboardElement.GUID);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).Filter.SetFilter(StoryboardElement.Filter.Filter);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).Filter.SetFilterIntensity(StoryboardElement.Filter.FilterIntensity);
					});
				}
			});
		}
		UI.Get<UIContextMenuWidget>(UIStoryboards.PlayerOwnerIndex).Show(RectTransform, itemSelectionMode: false, multiSelect: false, showSearchBox: false, string.Empty, placeVerticaly: true, switchDefaultDirection: false, list.ToArray());
	}

	public void OnAnimationAssetSelected(UIContextMenuItemData[] selectedItems)
	{
		if (selectedItems.Length != 0)
		{
			ulong itemGUID = selectedItems[0].ItemGUID;
			Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
			int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
			int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, StoryboardElement.GUID);
			Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetAnimation(itemGUID);
			AnimationClip animation = AssetManager.Instance.GetAnimation(itemGUID);
			if (animation != null)
			{
				Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_GetArrayElement(index2, StoryboardElement.GUID).SetDuration(animation.length);
			}
		}
	}

	public void OnDelete()
	{
		Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
		int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
		int index2 = StoryboardManager.IndexOfStoryboardElement(storyboardByGUID, StoryboardElement.GUID);
		Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index, storyboardByGUID.GUID).StoryboardElements_RemoveAtIndex(index2);
	}
}
