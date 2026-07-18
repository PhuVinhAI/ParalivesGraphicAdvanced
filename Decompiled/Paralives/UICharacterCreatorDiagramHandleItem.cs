using Setting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UICharacterCreatorDiagramHandleItem : UIListItemBase, IDragHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
{
	public RectTransform Parent;

	public Transform HandleScale;

	public Image HandleButton;

	public Image DragStartPoint;

	public Image HandleIcon;

	public Transform MovingImage;

	public Image LineOrGridImage;

	public RectTransform LineOrGridRectTransform;

	public TooltipOpenerSimple Tooltip;

	private bool _previousReachedLimit;

	private DiagramHandle _diagramHandle;

	private AssetCharacter _character;

	private UICharacterCreatorBodyPartDiagram _uiCharacterCreatorBodyPartDiagram;

	private float[] _startDragValuesX;

	private float[] _startDragValuesY;

	public int HandleIndex { get; set; }

	public bool IsSelected { get; set; }

	public void Init(DiagramHandle diagramHandle, AssetCharacter character, UICharacterCreatorBodyPartDiagram uiCharacterCreatorBodyPartDiagram, int handleIndex)
	{
		_diagramHandle = diagramHandle;
		_character = character;
		_uiCharacterCreatorBodyPartDiagram = uiCharacterCreatorBodyPartDiagram;
		HandleIndex = handleIndex;
		HandleIcon.sprite = AssetManager.Instance.GetSprite(diagramHandle.HandleIcon);
		HandleScale.localScale = new Vector3(diagramHandle.HandleScale, diagramHandle.HandleScale, 1f);
		BodySlider bodySliderByGUID = Settings.Get<BodySliders>().GetBodySliderByGUID(_diagramHandle.BodySlider);
		Tooltip.TranslationKeyOfTextToShow = bodySliderByGUID.TranslationKey;
		float x = 0f - Parent.sizeDelta.x / 2f + _diagramHandle.XPosition * Parent.sizeDelta.x;
		float y = 0f - Parent.sizeDelta.y / 2f + _diagramHandle.YPosition * Parent.sizeDelta.y;
		base.transform.localPosition = new Vector3(x, y, 0f);
		UpdateWidgets(isDragging: false);
	}

	private void InitGrid()
	{
		BodySliders bodySliders = Settings.Get<BodySliders>();
		BodySlider bodySliderByGUID = Settings.Get<BodySliders>().GetBodySliderByGUID(_diagramHandle.BodySlider);
		float x = 0f;
		float y = 0f;
		if (bodySliderByGUID.YAxis != null && bodySliderByGUID.YAxis.Length != 0)
		{
			Sprite sprite = AssetManager.Instance.GetSprite(bodySliders.VerticalLineTexture);
			Vector2 size = sprite.rect.size;
			LineOrGridRectTransform.sizeDelta = size;
			LineOrGridImage.sprite = sprite;
			float characterSliderValue = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(_character, bodySliderByGUID.YAxis[0]);
			y = ((!bodySliderByGUID.IsYAxisInverted) ? Mathf.Lerp(0f - size.y / 2f, size.y / 2f, 1f - characterSliderValue) : Mathf.Lerp(0f - size.y / 2f, size.y / 2f, characterSliderValue));
		}
		if (bodySliderByGUID.XAxis != null && bodySliderByGUID.XAxis.Length != 0)
		{
			Sprite sprite2 = AssetManager.Instance.GetSprite(bodySliders.HorizontalLineTexture);
			Vector2 size2 = sprite2.rect.size;
			LineOrGridRectTransform.sizeDelta = size2;
			LineOrGridImage.sprite = sprite2;
			float characterSliderValue2 = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(_character, bodySliderByGUID.XAxis[0]);
			x = ((!bodySliderByGUID.IsXAxisInverted) ? Mathf.Lerp(0f - size2.x / 2f, size2.x / 2f, 1f - characterSliderValue2) : Mathf.Lerp(0f - size2.x / 2f, size2.x / 2f, characterSliderValue2));
		}
		LineOrGridRectTransform.localPosition = new Vector3(x, y, 100f);
		if (bodySliderByGUID.XAxis != null && bodySliderByGUID.YAxis != null && bodySliderByGUID.YAxis.Length != 0 && bodySliderByGUID.XAxis.Length != 0)
		{
			Sprite sprite3 = AssetManager.Instance.GetSprite(bodySliders.GridTexture);
			Vector2 size3 = sprite3.rect.size;
			LineOrGridRectTransform.sizeDelta = size3;
			LineOrGridImage.sprite = sprite3;
		}
	}

	public new void OnPointerDown(PointerEventData eventData)
	{
		base.OnPointerDown(eventData);
		IsSelected = true;
		InitGrid();
		_uiCharacterCreatorBodyPartDiagram.ForceChangeDropdownValue(HandleIndex + 1);
		MovingImage.transform.position = base.transform.position;
		BodySlider bodySliderByGUID = Settings.Get<BodySliders>().GetBodySliderByGUID(_diagramHandle.BodySlider);
		if (bodySliderByGUID.XAxis != null && bodySliderByGUID.XAxis.Length != 0)
		{
			_startDragValuesX = new float[bodySliderByGUID.XAxis.Length];
			for (int i = 0; i < bodySliderByGUID.XAxis.Length; i++)
			{
				_startDragValuesX[i] = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(_character, bodySliderByGUID.XAxis[i]);
			}
		}
		if (bodySliderByGUID.YAxis != null && bodySliderByGUID.YAxis.Length != 0)
		{
			_startDragValuesY = new float[bodySliderByGUID.YAxis.Length];
			for (int j = 0; j < bodySliderByGUID.YAxis.Length; j++)
			{
				_startDragValuesY[j] = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(_character, bodySliderByGUID.YAxis[j]);
			}
		}
		UpdateWidgets(isDragging: true);
		_uiCharacterCreatorBodyPartDiagram.UpdateHandleVisibility(isPointerDown: true, HandleIndex);
		Settings.Get<Audio>().CharacterCreator.AudioClickDownSlider.Play();
		CharacterCreatorCamera characterCreatorCamera = Settings.Get<CharacterCreatorCamera>();
		if (bodySliderByGUID.GUID == characterCreatorCamera.HeightSliderGUID)
		{
			int playerIndex = _uiCharacterCreatorBodyPartDiagram.PlayerOwner.Player.PlayerIndex;
			HybridCameraCharacterCreator characterCreatorCamera2 = PlayerManager.Instance.GetHybridPlayer(playerIndex).HybridCamera.CharacterCreatorCamera;
			characterCreatorCamera2.IsChangingHeightSlider = true;
			characterCreatorCamera2.StartingHeightSliderHeight = _character.Visual.Data.CharacterHeight;
			CharacterCreatorHeightChart heightChart = characterCreatorCamera2.HeightChart;
			ulong currentCharacterModelGUID = _character.Data.CurrentCharacterModelGUID;
			CharacterCreatorCameraItem cameraSettingsByModelID = characterCreatorCamera.GetCameraSettingsByModelID(currentCharacterModelGUID);
			LimitedCreatorAccess limitedCreatorAccessByGUID = Settings.Get<CharacterCreatorAccess>().GetLimitedCreatorAccessByGUID(PlayerManager.Instance.Players[playerIndex].LimitedCharacterCreatorAccess);
			heightChart.Init(characterCreatorCamera2.LookTarget, characterCreatorCamera.GetEditInPlaceInfo(cameraSettingsByModelID).editsInPlace || (limitedCreatorAccessByGUID?.EditInPlace ?? false), _uiCharacterCreatorBodyPartDiagram.PlayerOwner);
		}
		Settings.Get<CharacterCreatorCamera>().AutozoomCharacterCreatorCamera(_uiCharacterCreatorBodyPartDiagram.PlayerOwnerIndex, bodySliderByGUID.ZoomRange, bodySliderByGUID.IsCloseZoom);
	}

	public void OnDrag(PointerEventData data)
	{
		Canvas componentInParent = GetComponentInParent<Canvas>();
		RectTransformUtility.ScreenPointToWorldPointInRectangle(componentInParent.transform as RectTransform, Input.mousePosition, componentInParent.worldCamera, out var worldPoint);
		BodySlider bodySliderByGUID = Settings.Get<BodySliders>().GetBodySliderByGUID(_diagramHandle.BodySlider);
		Vector3 vector = Vector3.Scale(LineOrGridRectTransform.sizeDelta, LineOrGridRectTransform.lossyScale);
		float num = 0f;
		float num2 = 0f;
		bool flag = false;
		if (bodySliderByGUID.YAxis != null && bodySliderByGUID.YAxis.Length != 0)
		{
			float num3 = LineOrGridRectTransform.position.y - vector.y / 2f;
			float num4 = LineOrGridRectTransform.position.y + vector.y / 2f;
			float a = Mathf.Min(worldPoint.y, num4);
			a = Mathf.Max(a, num3);
			flag |= worldPoint.y > num4 || worldPoint.y < num3;
			MovingImage.position = new Vector3(MovingImage.position.x, a, 100f);
			UlongAndGuid[] yAxis = bodySliderByGUID.YAxis;
			foreach (UlongAndGuid ulongAndGuid in yAxis)
			{
				float num5 = (MovingImage.position.y - (LineOrGridRectTransform.position.y - vector.y / 2f)) / vector.y;
				num5 = (bodySliderByGUID.IsYAxisInverted ? (1f - num5) : num5);
				num2 = num5;
				CharacterDeformationSliderManager.Instance.SetCharacterSlider(_character, ulongAndGuid, num5);
			}
		}
		if (bodySliderByGUID.XAxis != null && bodySliderByGUID.XAxis.Length != 0)
		{
			float num6 = LineOrGridRectTransform.position.x - vector.x / 2f;
			float num7 = LineOrGridRectTransform.position.x + vector.x / 2f;
			float a2 = Mathf.Min(worldPoint.x, num7);
			a2 = Mathf.Max(a2, num6);
			flag |= worldPoint.x > num7 || worldPoint.x < num6;
			MovingImage.position = new Vector3(a2, MovingImage.position.y, 100f);
			UlongAndGuid[] yAxis = bodySliderByGUID.XAxis;
			foreach (UlongAndGuid ulongAndGuid2 in yAxis)
			{
				float num8 = (MovingImage.position.x - (LineOrGridRectTransform.position.x - vector.x / 2f)) / vector.x;
				num8 = (bodySliderByGUID.IsXAxisInverted ? (1f - num8) : num8);
				num = num8;
				CharacterDeformationSliderManager.Instance.SetCharacterSlider(_character, ulongAndGuid2, num8);
			}
		}
		float num9 = ((bodySliderByGUID.YAxis != null && bodySliderByGUID.YAxis.Length != 0 && bodySliderByGUID.XAxis != null && bodySliderByGUID.XAxis.Length != 0) ? ((num + num2) / 2f) : ((bodySliderByGUID.YAxis != null && bodySliderByGUID.YAxis.Length != 0) ? num2 : num));
		if (flag && !_previousReachedLimit)
		{
			_previousReachedLimit = flag;
			Settings.Get<Audio>().CharacterCreator.AudioReachSliderLimit.Play();
		}
		else if (_uiCharacterCreatorBodyPartDiagram.BodyPartDiagram.DisplayName == "Body")
		{
			Settings.Get<Audio>().CharacterCreator.AudioDragBodySlider.Play(new AudioUserActionData
			{
				Float = num9
			});
		}
		else
		{
			Settings.Get<Audio>().CharacterCreator.AudioDragFaceSlider.Play(new AudioUserActionData
			{
				Float = num9
			});
		}
		_previousReachedLimit = flag;
	}

	public new void OnPointerUp(PointerEventData eventData)
	{
		IsSelected = false;
		base.OnPointerUp(eventData);
		UpdateWidgets(isDragging: false);
		_uiCharacterCreatorBodyPartDiagram.UpdateHandleVisibility(isPointerDown: false, HandleIndex);
		int actionID = UndoRedoManager.Instance.GenerateID(_uiCharacterCreatorBodyPartDiagram.PlayerOwnerIndex);
		BodySlider bodySliderByGUID = Settings.Get<BodySliders>().GetBodySliderByGUID(_diagramHandle.BodySlider);
		if (bodySliderByGUID.XAxis != null && bodySliderByGUID.XAxis.Length != 0)
		{
			for (int i = 0; i < bodySliderByGUID.XAxis.Length; i++)
			{
				UndoRedoManager.Instance.AddAction(new SetSliderAction
				{
					ActionID = actionID,
					AssetCharacterGUID = _character.GUID,
					SliderGUID = bodySliderByGUID.XAxis[i],
					Difference = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(_character, bodySliderByGUID.XAxis[i]) - _startDragValuesX[i]
				}, _uiCharacterCreatorBodyPartDiagram.PlayerOwnerIndex);
			}
		}
		if (bodySliderByGUID.YAxis != null && bodySliderByGUID.YAxis.Length != 0)
		{
			for (int j = 0; j < bodySliderByGUID.YAxis.Length; j++)
			{
				UndoRedoManager.Instance.AddAction(new SetSliderAction
				{
					ActionID = actionID,
					AssetCharacterGUID = _character.GUID,
					SliderGUID = bodySliderByGUID.YAxis[j],
					Difference = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(_character, bodySliderByGUID.YAxis[j]) - _startDragValuesY[j]
				}, _uiCharacterCreatorBodyPartDiagram.PlayerOwnerIndex);
			}
		}
		int playerIndex = _uiCharacterCreatorBodyPartDiagram.PlayerOwner.Player.PlayerIndex;
		HybridCameraCharacterCreator characterCreatorCamera = PlayerManager.Instance.GetHybridPlayer(playerIndex).HybridCamera.CharacterCreatorCamera;
		if (bodySliderByGUID.GUID == Settings.Get<CharacterCreatorCamera>().HeightSliderGUID)
		{
			characterCreatorCamera.HeightChart.gameObject.SetActive(value: false);
		}
		characterCreatorCamera.IsChangingHeightSlider = false;
		characterCreatorCamera.StartingHeightSliderHeight = 0f;
	}

	private void UpdateWidgets(bool isDragging)
	{
		Tooltip.enabled = !isDragging;
		HandleIcon.gameObject.SetActive(!isDragging);
		LineOrGridRectTransform.gameObject.SetActive(isDragging);
		MovingImage.gameObject.SetActive(isDragging);
		HandleButton.gameObject.SetActive(!isDragging);
		DragStartPoint.gameObject.SetActive(isDragging);
	}

	public override void OnF12SearchReferences()
	{
		SettingSearchManager.Instance.CreateDirectRequest(_diagramHandle.BodySlider, base.OnF12SearchCompleted);
	}
}
