using System;
using System.Collections.Generic;
using Paralives.UIAnimations;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIStoryboards : UIWindow
{
	[Header("References")]
	public UIList UIListStoryboardChannels;

	public RectTransform RectTransformChannelHeaderXPosition;

	public ScrollRect ScrollView;

	public RectTransform RectTransformScrollViewContent;

	public RectTransform ButtonAddStoryboardElement;

	public RectTransform ButtonCurrentStoryboard;

	public RectTransform ButtonEditCurrentStoryboard;

	public TextMeshProUGUI LabelNameOfStoryboardBeingEdited;

	[Header("Main panels")]
	public GameObject PanelTopBar;

	public GameObject PanelChannels;

	public Focusable FocusablePanelChannels;

	public GameObject PanelNoStoryboards;

	public GameObject PanelFooter;

	[Header("Tools panel")]
	public UIList UIListElementsToAdd;

	public ParaButton ButtonAddMoreElements;

	[Header("Time markers and playback cursor")]
	public RectTransform RectTransformTimeMarkers;

	public UIList UIListTimeMarkers;

	public Focusable PanelTimeMarkers;

	public RectTransform PlaybackTimeCursor;

	[Header("Panel playback buttons and time")]
	public GameObject ButtonPlay;

	public GameObject ButtonStop;

	public TextMeshProUGUI LabelPlaybackTime;

	public Color LabelColorWhenPlaying;

	public Color LabelColorWhenNotPlaying;

	[Header("SelectionRectangle")]
	public GameObject GameObjectSelectionRectangle;

	public RectTransform RectTransformSelectionRectangle;

	[Header("Footer buttons")]
	public ParaToggle ButtonMaximize;

	public ParaToggle ButtonHideUIOnPlay;

	public ParaToggle ButtonFreeCamera;

	[Header("Image and Text")]
	public UIContainer UIContainerStoryboardImageAndTextItems;

	public UIList UIListStoryboardImageAndTextItems;

	[Header("Black bars")]
	public UIContainer UIContainerBlackBars;

	public AnimationScale[] UIContainerBlackBarAnimations;

	[Header("Maximize")]
	public RectTransform Panel;

	public RectTransform PanelSizeWhenNotMaximized;

	public RectTransform PanelSizeWhenMaximized;

	[Header("Element Icons")]
	public Sprite IconCamera;

	public Sprite IconAnimation;

	public Sprite IconInteraction;

	public Sprite IconPosition;

	public Sprite IconTimeOfDay;

	public Sprite IconTimeSpeed;

	public Sprite IconText;

	public Sprite IconImage;

	public Sprite IconAudio;

	public Sprite IconDefault;

	private float _mixPixelsPerUnit = 4f;

	private float _maxPixelsPerUnit = 1000f;

	private Camera _cachedUICamera;

	public bool IsDraggingOrResizingAnElement { get; set; }

	public bool IsDraggingEditorTimeCursor { get; set; }

	public bool IsDraggingSelectionRectangle { get; set; }

	public Vector2 SelectionRectangleStartPosition { get; set; }

	public List<UIStoryboardElement> ElementsSelectedAtStartOfSelectionDrag { get; set; } = new List<UIStoryboardElement>();

	public float PixelsPerUnit { get; private set; } = 64f;

	private void Start()
	{
		foreach (StoryboardElementType value in Enum.GetValues(typeof(StoryboardElementType)))
		{
			if (StoryboardManager.Instance.IsStoryboardElementTypeDisplayedInToolsPanel(value))
			{
				UIListElementsToAdd.CreateItem<UIStoryboardsAddNewElementItem>().Init(this, value);
			}
		}
		ButtonAddMoreElements.transform.SetAsLastSibling();
	}

	private void Update()
	{
		StoryboardManager instance = StoryboardManager.Instance;
		UIContainerStoryboardImageAndTextItems.IsVisible = instance.IsCurrentlyPlayingStoryboards;
		if (!base.IsVisible)
		{
			return;
		}
		Storyboards storyboards = Settings.Get<Storyboards>();
		bool flag = storyboards.AllStoryboards != null && storyboards.AllStoryboards.Length != 0;
		PanelTopBar.SetActive(flag);
		PanelChannels.SetActive(flag);
		PanelNoStoryboards.SetActive(!flag);
		if (!flag)
		{
			return;
		}
		Storyboard storyboard = storyboards.GetStoryboardByGUID(instance.CurrentStoryboardBeingEdited);
		StoryboardPlayingData storyboardPlayingData = instance.GetStoryboardPlayingData(instance.CurrentStoryboardBeingEdited);
		bool flag2 = storyboardPlayingData != null;
		float storyboardDuration = instance.GetStoryboardTotalDuration(storyboard);
		LabelNameOfStoryboardBeingEdited.text = storyboard.DisplayName;
		ButtonPlay.SetActive(!flag2);
		ButtonStop.SetActive(flag2);
		TimeSpan timeSpan = TimeSpan.FromSeconds(flag2 ? storyboardPlayingData.PlaybackTime : 0f);
		LabelPlaybackTime.text = timeSpan.ToString("mm\\:ss\\:ff");
		LabelPlaybackTime.color = (flag2 ? LabelColorWhenPlaying : LabelColorWhenNotPlaying);
		if (InputManager.Alt)
		{
			PixelsPerUnit = Mathf.Clamp(PixelsPerUnit + PlayerManager.Instance.HybridPlayer1.Zoom.Value * 0.0005f * PixelsPerUnit, _mixPixelsPerUnit, _maxPixelsPerUnit);
		}
		ScrollView.horizontal = !InputManager.Alt && !IsDraggingOrResizingAnElement;
		ScrollView.vertical = !InputManager.Alt && !IsDraggingOrResizingAnElement;
		if (IsDraggingOrResizingAnElement)
		{
			UI.GetOrNull<UITooltipGenericSimple>(0)?.Hide();
		}
		bool isMaximizeActive = instance.IsMaximizeActive;
		Panel.anchorMin = (isMaximizeActive ? PanelSizeWhenMaximized.anchorMin : PanelSizeWhenNotMaximized.anchorMin);
		Panel.anchorMax = (isMaximizeActive ? PanelSizeWhenMaximized.anchorMax : PanelSizeWhenNotMaximized.anchorMax);
		Panel.anchoredPosition = (isMaximizeActive ? PanelSizeWhenMaximized.anchoredPosition : PanelSizeWhenNotMaximized.anchoredPosition);
		Panel.sizeDelta = (isMaximizeActive ? PanelSizeWhenMaximized.sizeDelta : PanelSizeWhenNotMaximized.sizeDelta);
		int num = Mathf.CeilToInt(storyboardDuration * PixelsPerUnit / PixelsPerUnit);
		int i;
		for (i = 0; i < num; i++)
		{
			UIListTimeMarkers.GetItemAtIndex<UIStoryboardTimeMarkerItem>(i).Init(this, i);
		}
		UIListTimeMarkers.DeactivateAndPoolAllItemsAtIndexAndAfter(i);
		if (Input.GetMouseButtonDown(0) && PanelTimeMarkers.IsMouseHovered && !flag2)
		{
			IsDraggingEditorTimeCursor = true;
		}
		if (Input.GetMouseButtonUp(0))
		{
			IsDraggingEditorTimeCursor = false;
		}
		if (IsDraggingEditorTimeCursor)
		{
			instance.StoryboardEditorCursorTime = Mathf.Max(GetCurrentCursorPositionInUI().x / PixelsPerUnit, 0f);
		}
		float num2 = (flag2 ? storyboardPlayingData.PlaybackTime : instance.StoryboardEditorCursorTime);
		PlaybackTimeCursor.anchoredPosition = new Vector2(num2 * PixelsPerUnit, PlaybackTimeCursor.anchoredPosition.y);
		RectTransformTimeMarkers.sizeDelta = new Vector2(RectTransformScrollViewContent.sizeDelta.x, RectTransformTimeMarkers.sizeDelta.y);
		RectTransformTimeMarkers.anchoredPosition = new Vector2(RectTransformTimeMarkers.anchoredPosition.x, 0f - RectTransformScrollViewContent.localPosition.y);
		RectTransformTimeMarkers.SetAsLastSibling();
		PlaybackTimeCursor.SetAsLastSibling();
		if (Input.GetMouseButtonDown(0) && FocusablePanelChannels.IsMouseHovered && !IsDraggingEditorTimeCursor)
		{
			IsDraggingSelectionRectangle = true;
			SelectionRectangleStartPosition = GetCurrentCursorPositionInUI();
			if (InputManager.Shift || InputManager.ControlOrCommand)
			{
				ElementsSelectedAtStartOfSelectionDrag = GetAllSelectedStoryboardElements();
			}
			else
			{
				ElementsSelectedAtStartOfSelectionDrag.Clear();
			}
		}
		if (Input.GetMouseButtonUp(0) || IsDraggingOrResizingAnElement)
		{
			IsDraggingSelectionRectangle = false;
		}
		GameObjectSelectionRectangle.SetActive(IsDraggingSelectionRectangle);
		if (IsDraggingSelectionRectangle)
		{
			Vector2 currentCursorPositionInUI = GetCurrentCursorPositionInUI();
			RectTransformSelectionRectangle.sizeDelta = new Vector2(Mathf.Abs(currentCursorPositionInUI.x - SelectionRectangleStartPosition.x), Mathf.Abs(currentCursorPositionInUI.y - SelectionRectangleStartPosition.y));
			RectTransformSelectionRectangle.localPosition = new Vector2(Mathf.Min(SelectionRectangleStartPosition.x, currentCursorPositionInUI.x), Mathf.Min(SelectionRectangleStartPosition.y, currentCursorPositionInUI.y));
			foreach (UIStoryboardChannel currentItem in UIListStoryboardChannels.CurrentItems)
			{
				foreach (UIStoryboardElement currentItem2 in currentItem.UIListStoryboardElements.CurrentItems)
				{
					bool flag3 = AreRectTransformsOverlapping(RectTransformSelectionRectangle, currentItem2.RectTransform);
					currentItem2.IsOn = flag3 || ElementsSelectedAtStartOfSelectionDrag.Contains(currentItem2);
				}
			}
			RectTransformSelectionRectangle.SetAsLastSibling();
		}
		if (PlayerManager.Instance.HybridPlayer1.ButtonDelete.Down)
		{
			foreach (UIStoryboardElement allSelectedStoryboardElement in GetAllSelectedStoryboardElements())
			{
				allSelectedStoryboardElement.OnDelete();
			}
		}
		ButtonMaximize.IsOn = instance.IsMaximizeActive;
		ButtonFreeCamera.gameObject.SetActive(value: false);
		ButtonHideUIOnPlay.IsOn = instance.IsHideUIOnPlayActive;
		int channelIndex = 0;
		List<(List<ulong> charactersInChannel, List<StoryboardElement> elementsInChannel)> characterChannels;
		if (storyboard.StoryboardElements != null && storyboard.StoryboardElements.Length != 0)
		{
			CreateChannel(new StoryboardElementType[2]
			{
				StoryboardElementType.NOTIMPLEMENTED_Logic,
				StoryboardElementType.Outcomes
			});
			CreateChannel(new StoryboardElementType[1]);
			CreateChannel(new StoryboardElementType[2]
			{
				StoryboardElementType.CameraPerspective,
				StoryboardElementType.CameraShake
			});
			CreateChannel(new StoryboardElementType[3]
			{
				StoryboardElementType.Filter,
				StoryboardElementType.DepthOfField,
				StoryboardElementType.BlackBars
			});
			CreateChannel(new StoryboardElementType[1] { StoryboardElementType.PlayerViewPosition });
			CreateChannel(new StoryboardElementType[1] { StoryboardElementType.TimeSpeed });
			CreateChannel(new StoryboardElementType[1] { StoryboardElementType.TimeOfDay });
			CreateChannel(new StoryboardElementType[1] { StoryboardElementType.Fog });
			CreateChannel(new StoryboardElementType[1] { StoryboardElementType.Text });
			CreateChannel(new StoryboardElementType[1] { StoryboardElementType.Image });
			CreateChannel(new StoryboardElementType[2]
			{
				StoryboardElementType.Audio,
				StoryboardElementType.AudioDiegeticTransition
			});
			CreateChannel(new StoryboardElementType[3]
			{
				StoryboardElementType.NOTIMPLEMENTED_SetItemState,
				StoryboardElementType.HideItem,
				StoryboardElementType.AnimateItemAppearing
			});
			characterChannels = new List<(List<ulong>, List<StoryboardElement>)>();
			StoryboardElement[] storyboardElements = storyboard.StoryboardElements;
			foreach (StoryboardElement storyboardElement in storyboardElements)
			{
				if (StoryboardManager.Instance.IsStoryboardElementTiedToCharacters(storyboardElement.Type))
				{
					GetOfCreateChannelIndexForStoryboardElement(storyboardElement);
				}
			}
			foreach (var item2 in characterChannels)
			{
				UIStoryboardChannel uIStoryboardChannel = null;
				int index = 0;
				foreach (StoryboardElement item3 in item2.elementsInChannel)
				{
					if (StoryboardManager.Instance.IsStoryboardElementTiedToCharacters(item3.Type))
					{
						if (uIStoryboardChannel == null)
						{
							uIStoryboardChannel = UIListStoryboardChannels.GetItemAtIndex<UIStoryboardChannel>(channelIndex++);
							uIStoryboardChannel.Refresh(this, storyboardDuration, item2.charactersInChannel, item3.Type);
						}
						uIStoryboardChannel.UIListStoryboardElements.GetItemAtIndex<UIStoryboardElement>(index++).Refresh(this, uIStoryboardChannel, storyboard, item3);
					}
				}
				if (uIStoryboardChannel != null)
				{
					uIStoryboardChannel.UIListStoryboardElements.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
					uIStoryboardChannel.RefreshElementSorting();
				}
			}
		}
		UIListStoryboardChannels.DeactivateAndPoolAllItemsAtIndexAndAfter(channelIndex);
		static bool AreRectTransformsOverlapping(RectTransform rectTrans1, RectTransform rectTrans2)
		{
			Rect rect = new Rect(rectTrans1.position.x, rectTrans1.position.y, rectTrans1.rect.width, rectTrans1.rect.height);
			Rect other = new Rect(rectTrans2.position.x, rectTrans2.position.y, rectTrans2.rect.width, rectTrans2.rect.height);
			return rect.Overlaps(other);
		}
		void CreateChannel(StoryboardElementType[] elementTypes)
		{
			int index2 = 0;
			UIStoryboardChannel uIStoryboardChannel2 = null;
			StoryboardElement[] storyboardElements2 = storyboard.StoryboardElements;
			foreach (StoryboardElement storyboardElement2 in storyboardElements2)
			{
				bool flag4 = false;
				foreach (StoryboardElementType storyboardElementType in elementTypes)
				{
					if (storyboardElement2.Type == storyboardElementType)
					{
						flag4 = true;
					}
				}
				if (flag4)
				{
					if (uIStoryboardChannel2 == null)
					{
						uIStoryboardChannel2 = UIListStoryboardChannels.GetItemAtIndex<UIStoryboardChannel>(channelIndex++);
						uIStoryboardChannel2.Refresh(this, storyboardDuration, null, storyboardElement2.Type);
					}
					uIStoryboardChannel2.UIListStoryboardElements.GetItemAtIndex<UIStoryboardElement>(index2++).Refresh(this, uIStoryboardChannel2, storyboard, storyboardElement2);
				}
			}
			if (uIStoryboardChannel2 != null)
			{
				uIStoryboardChannel2.UIListStoryboardElements.DeactivateAndPoolAllItemsAtIndexAndAfter(index2);
				uIStoryboardChannel2.RefreshElementSorting();
			}
		}
		int GetOfCreateChannelIndexForStoryboardElement(StoryboardElement storyboardElement2)
		{
			for (int k = 0; k < characterChannels.Count; k++)
			{
				(List<ulong>, List<StoryboardElement>) tuple = characterChannels[k];
				if (tuple.Item1.Count == ((storyboardElement2.Characters != null) ? storyboardElement2.Characters.Length : 0))
				{
					int num3 = 0;
					if (storyboardElement2.Characters != null)
					{
						StoryboardCharacter[] characters = storyboardElement2.Characters;
						foreach (StoryboardCharacter storyboardCharacter in characters)
						{
							if (tuple.Item1.Contains(storyboardCharacter.Character))
							{
								num3++;
							}
						}
					}
					if (num3 == tuple.Item1.Count)
					{
						tuple.Item2.Add(storyboardElement2);
						return k;
					}
				}
			}
			List<ulong> list = new List<ulong>();
			if (storyboardElement2.Characters != null)
			{
				StoryboardCharacter[] characters = storyboardElement2.Characters;
				foreach (StoryboardCharacter storyboardCharacter2 in characters)
				{
					list.Add(storyboardCharacter2.Character);
				}
			}
			List<StoryboardElement> item = new List<StoryboardElement> { storyboardElement2 };
			characterChannels.Add((list, item));
			return characterChannels.Count - 1;
		}
	}

	public void DeselectAllOtherElements(StoryboardElement storyboardElement)
	{
		foreach (UIStoryboardChannel currentItem in UIListStoryboardChannels.CurrentItems)
		{
			foreach (UIStoryboardElement currentItem2 in currentItem.UIListStoryboardElements.CurrentItems)
			{
				if (currentItem2.StoryboardElement != storyboardElement)
				{
					currentItem2.IsOn = false;
				}
			}
		}
	}

	public List<UIStoryboardElement> GetAllSelectedStoryboardElements()
	{
		List<UIStoryboardElement> list = new List<UIStoryboardElement>();
		foreach (UIStoryboardChannel currentItem in UIListStoryboardChannels.CurrentItems)
		{
			foreach (UIStoryboardElement currentItem2 in currentItem.UIListStoryboardElements.CurrentItems)
			{
				if (currentItem2.IsOn)
				{
					list.Add(currentItem2);
				}
			}
		}
		return list;
	}

	public List<UIStoryboardElement> GetAllStoryboardElements()
	{
		List<UIStoryboardElement> list = new List<UIStoryboardElement>();
		foreach (UIStoryboardChannel currentItem in UIListStoryboardChannels.CurrentItems)
		{
			foreach (UIStoryboardElement currentItem2 in currentItem.UIListStoryboardElements.CurrentItems)
			{
				list.Add(currentItem2);
			}
		}
		return list;
	}

	public Vector2 GetCurrentCursorPositionInUI()
	{
		if (_cachedUICamera == null)
		{
			_cachedUICamera = GetComponentInParent<Canvas>().worldCamera;
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(RectTransformScrollViewContent, Input.mousePosition, _cachedUICamera, out var localPoint);
		return localPoint;
	}

	public void OnAddStoryboardElementButtonPressed()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		foreach (StoryboardElementType type in Enum.GetValues(typeof(StoryboardElementType)))
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = type.ToString(),
				ClickAction = delegate
				{
					StoryboardManager.Instance.CreateNewStoryboardElementOfType(type);
				}
			});
		}
		UI.Get<UIContextMenuWidget>(base.PlayerOwnerIndex).Show(ButtonAddStoryboardElement, itemSelectionMode: false, multiSelect: false, showSearchBox: false, string.Empty, placeVerticaly: true, switchDefaultDirection: false, list.ToArray());
	}

	public void OnAddMoreStoryboardElementButtonPressed()
	{
		bool flag = true;
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		foreach (StoryboardElementType type in Enum.GetValues(typeof(StoryboardElementType)))
		{
			if (flag && type.ToString().StartsWith("NOTIMPLEMENTED"))
			{
				continue;
			}
			string itemName = TranslationManager.Get("UIStoryboard_Tooltip" + type);
			if (StoryboardManager.Instance.IsStoryboardElementTypeDisplayedInToolsPanel(type))
			{
				continue;
			}
			if (type == StoryboardElementType.AssignStoryboardToItem && base.PlayerOwner.Player.ItemSelected != null)
			{
				list.Add(new UIContextMenuItemData
				{
					ItemName = itemName,
					ClickAction = delegate
					{
						StoryboardManager.Instance.AssignStoryboardToItem(base.PlayerOwner.Player);
					}
				});
			}
			else if (type != StoryboardElementType.AssignStoryboardToItem)
			{
				list.Add(new UIContextMenuItemData
				{
					ItemName = itemName,
					ClickAction = delegate
					{
						StoryboardManager.Instance.CreateNewStoryboardElementOfType(type);
					}
				});
			}
		}
		UI.Get<UIContextMenuWidget>(base.PlayerOwnerIndex).Show(ButtonAddStoryboardElement, itemSelectionMode: false, multiSelect: false, showSearchBox: false, string.Empty, placeVerticaly: true, switchDefaultDirection: false, list.ToArray());
	}

	public void OnSelectCurrentStoryboardButtonPressed()
	{
		Storyboards storyboards = Settings.Get<Storyboards>();
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>
		{
			new UIContextMenuItemData
			{
				ItemName = TranslationManager.Get("UIStoryboard_CreateNewStoryboard"),
				ClickAction = delegate
				{
					OnButtonCreateNewStoryboardPressed();
				}
			}
		};
		Storyboard[] allStoryboards = storyboards.AllStoryboards;
		foreach (Storyboard storyboard in allStoryboards)
		{
			list.Add(new UIContextMenuItemData
			{
				ItemName = storyboard.DisplayName,
				ClickAction = delegate
				{
					OnStoryboardSelected(storyboard);
				}
			});
		}
		UI.Get<UIContextMenuWidget>(base.PlayerOwnerIndex).Show(ButtonCurrentStoryboard, itemSelectionMode: false, multiSelect: false, showSearchBox: true, "SelectStoryboards", placeVerticaly: true, switchDefaultDirection: false, list.ToArray());
	}

	public void OnButtonCreateNewStoryboardPressed()
	{
		Storyboards settings = Settings.Get<Storyboards>();
		UI.Get<UIForm>(base.PlayerOwnerIndex).Show("UIStoryboard_CreateAStoryboard", new UIFormItemData
		{
			LabelKey = "UIStoryboard_StoryboardName",
			InputFieldText = TranslationManager.Get("UIStoryboard_StoryboardNamePlaceholderText"),
			Multiline = false,
			CharacterLimit = 64,
			SetAction = delegate(int index, string newStoryboardDisplayName)
			{
				if (newStoryboardDisplayName != null && newStoryboardDisplayName.Length > 0)
				{
					int num = ((settings.AllStoryboards != null) ? settings.AllStoryboards.Length : 0);
					ulong newGUID = AssetManager.GetNewGUID();
					Settings.StoryboardsSetterAPI.AllStoryboards_SetArraySize(num + 1);
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).SetGUID(newGUID);
					Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(num, newGUID).SetDisplayName(newStoryboardDisplayName);
					StoryboardManager.Instance.CurrentStoryboardBeingEdited = newGUID;
				}
			}
		});
	}

	public void OnEditStoryboardButtonPresed()
	{
		List<UIContextMenuItemData> list = new List<UIContextMenuItemData>();
		list.Add(new UIContextMenuItemData
		{
			ItemName = TranslationManager.Get("UIStoryboard_EditName"),
			ClickAction = delegate
			{
				Storyboard storyboardByGUID = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
				UI.Get<UIForm>(base.PlayerOwnerIndex).Show("UIStoryboard_EditStoryboard", new UIFormItemData
				{
					LabelKey = "UIStoryboard_StoryboardName",
					InputFieldText = storyboardByGUID.DisplayName,
					Multiline = false,
					CharacterLimit = 64,
					SetAction = delegate(int index, string newDisplayName)
					{
						Storyboard storyboardByGUID2 = Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						int index2 = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
						Settings.StoryboardsSetterAPI.AllStoryboards_GetArrayElement(index2, storyboardByGUID2.GUID).SetDisplayName(newDisplayName);
					}
				});
			}
		});
		list.Add(new UIContextMenuItemData
		{
			ItemName = TranslationManager.Get("UIStoryboard_DeleteStoryboard"),
			ClickAction = delegate
			{
				Settings.Get<Storyboards>().GetStoryboardByGUID(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
				int index = StoryboardManager.IndexOfStoryboard(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
				Settings.StoryboardsSetterAPI.AllStoryboards_RemoveAtIndex(index);
			}
		});
		UI.Get<UIContextMenuWidget>(base.PlayerOwnerIndex).Show(ButtonEditCurrentStoryboard, itemSelectionMode: false, multiSelect: false, showSearchBox: true, string.Empty, placeVerticaly: true, switchDefaultDirection: false, list.ToArray());
	}

	public Sprite GetElementIcon(StoryboardElementType type)
	{
		switch (type)
		{
		case StoryboardElementType.Camera:
			return IconDefault;
		case StoryboardElementType.CharacterAnimation:
			return IconAnimation;
		case StoryboardElementType.CharacterInteraction:
			return IconInteraction;
		case StoryboardElementType.CharacterPositionAndRotation:
			return IconPosition;
		case StoryboardElementType.TimeOfDay:
			return IconTimeOfDay;
		case StoryboardElementType.TimeSpeed:
			return IconTimeSpeed;
		case StoryboardElementType.Text:
			return IconText;
		case StoryboardElementType.Image:
			return IconImage;
		case StoryboardElementType.Audio:
		case StoryboardElementType.AudioDiegeticTransition:
			return IconAudio;
		default:
			return IconDefault;
		}
	}

	public void OnStoryboardSelected(Storyboard storyboard)
	{
		StoryboardManager.Instance.CurrentStoryboardBeingEdited = storyboard.GUID;
	}

	public void OnButtonTogglePlayPausePressed()
	{
		if (StoryboardManager.Instance.IsCurrentlyPlayingTheStoryboardBeingEdited)
		{
			StoryboardManager.Instance.Stop(StoryboardManager.Instance.CurrentStoryboardBeingEdited);
		}
		else if (StoryboardManager.Instance.IsCurrentlyEditingAStoryboard)
		{
			StoryboardManager.Instance.Play(StoryboardManager.Instance.CurrentStoryboardBeingEdited, StoryboardManager.Instance.StoryboardEditorCursorTime);
		}
	}

	public void ToggleIsMaximize()
	{
		StoryboardManager.Instance.IsMaximizeActive = !StoryboardManager.Instance.IsMaximizeActive;
	}

	public void ToggleIsFreeCameraActive()
	{
		StoryboardManager.Instance.IsFreeCameraActive = !StoryboardManager.Instance.IsFreeCameraActive;
	}

	public void ToggleIsHideUIOnPlayActive()
	{
		StoryboardManager.Instance.IsHideUIOnPlayActive = !StoryboardManager.Instance.IsHideUIOnPlayActive;
	}

	public override void Back()
	{
		Hide();
		StoryboardManager.Instance.IsCurrentlyEditingAStoryboard = false;
	}
}
