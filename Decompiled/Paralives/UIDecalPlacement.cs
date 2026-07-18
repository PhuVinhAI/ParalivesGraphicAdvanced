using System;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class UIDecalPlacement : UIWindow
{
	public delegate void UserChangedDecalData(Vector2 position, float scale, float rotation, bool2 flip, Vector2 startPosition, float startScale, float startRotation, bool2 startFlip, bool createUndoRedo);

	[Header("References")]
	public RectTransform Container;

	public Image ContainerImage;

	public RectTransform DecalCursor;

	public Image DecalImage;

	public GameObject OutOfBoundsLabel;

	public Transform[] ResizeAnchors;

	public Transform RotateAnchor;

	public UIInspector Inspector;

	private ulong _selectedDecalTextureGUID;

	private Camera _uiCamera;

	private Rect _diagramBounds;

	private bool _isRotating;

	private Vector2 _startingRotationVector;

	private float _startingRotation;

	private float _startingXPosition;

	private float _startingYPosition;

	private bool2 _startingFlip;

	private bool _isDragging;

	private Vector2 _decalOffset = Vector2.zero;

	private bool _isScaling;

	private float _startingScalingDistance;

	private float _startingScale;

	private Vector2 _scaleDirection;

	private float2 _scaleLimits = new float2(0f, 1f);

	private float _containerMinX = float.PositiveInfinity;

	private float _containerMinY = float.PositiveInfinity;

	private float _containerMaxX = float.NegativeInfinity;

	private float _containerMaxY = float.NegativeInfinity;

	private SaveDataCharacterEquipment _previousData;

	private int _previousActionCursor;

	private UIDecalPlacementData _currentData;

	private UIDecalPlacementData _lastFrameData;

	private Decals _settings;

	private float2 _defaultContainerSize = float2.zero;

	private float _qualityScale;

	public event UserChangedDecalData ActionUserChangedData;

	public void Show(EquipmentItem equipment, SaveDataCharacterEquipment saveData, UserChangedDecalData userChangedPositionCallback, ulong selectedDecalSectionGUID)
	{
		if (_defaultContainerSize.Equals(float2.zero))
		{
			_defaultContainerSize = Container.sizeDelta;
		}
		_settings = Settings.Get<Decals>();
		_currentData = new UIDecalPlacementData();
		_qualityScale = Settings.Get<Performance>().GetTextureQualityByGUID(Settings.Get<Video>().CharacterTextureQuality).TextureSizeRatio;
		_previousData = saveData.Copy();
		_previousActionCursor = base.PlayerOwner.Player.UndoRedo.ActionCursor;
		_scaleLimits = new float2(_settings.DecalScaleMin, _settings.DecalScaleMax);
		OutOfBoundsLabel.SetActive(value: false);
		_uiCamera = GetComponentInParent<Canvas>().worldCamera;
		_selectedDecalTextureGUID = equipment.Textures[0].TextureGUID;
		EquipmentDecalSections decalSectionByGUID = _settings.GetDecalSectionByGUID(selectedDecalSectionGUID);
		_diagramBounds = new Rect
		{
			min = decalSectionByGUID.BoundsMin,
			max = decalSectionByGUID.BoundsMax
		};
		Sprite sprite = AssetManager.Instance.GetSprite(decalSectionByGUID.TextureDiagramGUID);
		ContainerImage.sprite = sprite;
		Rect rect = sprite.rect;
		float x = _defaultContainerSize.x;
		float y = _defaultContainerSize.y;
		if (rect.height > rect.width)
		{
			ContainerImage.rectTransform.sizeDelta = new Vector2(sprite.rect.width * y / sprite.rect.height, y);
		}
		else
		{
			ContainerImage.rectTransform.sizeDelta = new Vector2(x, sprite.rect.height * x / sprite.rect.width);
		}
		Sprite sprite2 = AssetManager.Instance.GetSprite(_selectedDecalTextureGUID);
		float num = sprite2.rect.width * ContainerImage.rectTransform.sizeDelta.x / sprite.rect.width;
		float num2 = sprite2.rect.height * ContainerImage.rectTransform.sizeDelta.y / sprite.rect.height;
		DecalImage.sprite = sprite2;
		DecalImage.rectTransform.sizeDelta = new Vector3(num, num2);
		DecalCursor.sizeDelta = new Vector3(Mathf.Max(num, _settings.MinimumDecalSize), Mathf.Max(num2, _settings.MinimumDecalSize));
		_currentData.Position.x = (saveData.Position.x - _diagramBounds.xMin) / _diagramBounds.width * 100f;
		_currentData.Position.y = (saveData.Position.y - _diagramBounds.yMin) / _diagramBounds.height * 100f;
		_currentData.Scale = saveData.RealScale * _qualityScale;
		_currentData.Rotation = saveData.Rotation;
		_currentData.Flip = saveData.Flip;
		_lastFrameData = new UIDecalPlacementData();
		_startingScale = saveData.RealScale;
		_startingRotation = saveData.Rotation;
		_startingFlip = saveData.Flip;
		this.ActionUserChangedData = userChangedPositionCallback.Invoke;
		Settings.Get<Audio>().CharacterCreator.AudioDecalOpenUI.Play();
		Show();
	}

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		Inspector.CreateOrUpdateComponentVisualFromObject(_currentData);
		DecalCursor.anchoredPosition = new Vector2(_currentData.Position.x / 100f * ContainerImage.rectTransform.sizeDelta.x, _currentData.Position.y / 100f * ContainerImage.rectTransform.sizeDelta.y);
		DecalCursor.transform.localScale = new Vector3(_currentData.Flip.x ? (-1f) : 1f, _currentData.Flip.y ? (-1f) : 1f, 1f) * _currentData.Scale / _qualityScale;
		DecalCursor.transform.localEulerAngles = new Vector3(0f, 0f, _currentData.Rotation);
		OnScaleChanged();
		OnRotationChanged();
		CheckForBounds();
		UpdateWidgetRotation();
		UpdateWidgetScaling();
		UpdateWidgetPositions();
		if (!_lastFrameData.Equals(_currentData))
		{
			if (!_lastFrameData.Flip.Equals(_currentData.Flip))
			{
				Settings.Get<Audio>().CharacterCreator.AudioFlipDecal.Play();
			}
			UpdateData();
			_lastFrameData = _currentData.Copy();
		}
	}

	public void OnScaleChanged()
	{
		float num = (_currentData.Scale - 0.25f) / 1.25f;
		Settings.Get<Audio>().CharacterCreator.AudioDecalScale.Play(new AudioUserActionData
		{
			Float = num
		});
	}

	public void OnRotationChanged()
	{
		float num = (_currentData.Rotation + 180f) / 360f;
		Settings.Get<Audio>().CharacterCreator.AudioDecalRotate.Play(new AudioUserActionData
		{
			Float = num
		});
	}

	public void UpdateData(bool createUndoRedo = false)
	{
		float x = _diagramBounds.xMin + _diagramBounds.width * _currentData.Position.x / 100f;
		float y = _diagramBounds.yMin + _diagramBounds.height * _currentData.Position.y / 100f;
		this.ActionUserChangedData(new Vector2(x, y), _currentData.Scale, _currentData.Rotation, _currentData.Flip, new Vector2(_startingXPosition, _startingYPosition), _startingScale, _startingRotation, _startingFlip, createUndoRedo);
	}

	private void CheckForBounds()
	{
		InitContainerBounds();
		bool flag = false;
		Vector3[] array = new Vector3[4];
		DecalImage.rectTransform.GetWorldCorners(array);
		for (int i = 0; i < 4; i++)
		{
			if (array[i].x < _containerMinX || array[i].x > _containerMaxX || array[i].y < _containerMinY || array[i].y > _containerMaxY)
			{
				flag = true;
			}
		}
		OutOfBoundsLabel.SetActive(flag);
		DecalImage.color = (flag ? Color.red : Color.white);
	}

	private void InitContainerBounds()
	{
		_containerMinX = float.PositiveInfinity;
		_containerMinY = float.PositiveInfinity;
		_containerMaxX = float.NegativeInfinity;
		_containerMaxY = float.NegativeInfinity;
		Vector3[] array = new Vector3[4];
		ContainerImage.rectTransform.GetWorldCorners(array);
		for (int i = 0; i < 4; i++)
		{
			if (array[i].x < _containerMinX)
			{
				_containerMinX = array[i].x;
			}
			if (array[i].y < _containerMinY)
			{
				_containerMinY = array[i].y;
			}
			if (array[i].x > _containerMaxX)
			{
				_containerMaxX = array[i].x;
			}
			if (array[i].y > _containerMaxY)
			{
				_containerMaxY = array[i].y;
			}
		}
	}

	public void OnDecalCursorClicked()
	{
		Vector2 localPoint = Vector2.zero;
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(Container, Input.mousePosition, _uiCamera, out localPoint))
		{
			float num = Container.sizeDelta.x / 2f;
			float num2 = Container.sizeDelta.y / 2f;
			Vector2 vector = new Vector2(localPoint.x / num / 2f + 0.5f, localPoint.y / num2 / 2f + 0.5f);
			_decalOffset = vector - new Vector2(_currentData.Position.x / 100f, _currentData.Position.y / 100f);
			SetStartVariables();
			_isDragging = true;
		}
	}

	public void OnDecalCursorUp()
	{
		_isDragging = false;
		UpdateData(createUndoRedo: true);
	}

	public void OnDecalCursorDragged()
	{
		if (_isDragging)
		{
			Vector2 localPoint = Vector2.zero;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(Container, Input.mousePosition, _uiCamera, out localPoint))
			{
				float num = Container.sizeDelta.x / 2f;
				float num2 = Container.sizeDelta.y / 2f;
				Vector2 vector = new Vector2(localPoint.x / num / 2f + 0.5f, localPoint.y / num2 / 2f + 0.5f);
				_currentData.Position.x = Mathf.Clamp01(vector.x - _decalOffset.x) * 100f;
				_currentData.Position.y = Mathf.Clamp01(vector.y - _decalOffset.y) * 100f;
				UpdateData();
				Settings.Get<Audio>().CharacterCreator.AudioDecalDrag.Play(new AudioUserActionData
				{
					Vector2 = vector
				});
			}
		}
	}

	private Vector2 GetDecalScreenPosition()
	{
		return RectTransformUtility.WorldToScreenPoint(_uiCamera, DecalCursor.transform.position);
	}

	private void UpdateWidgetRotation()
	{
		if (_isRotating)
		{
			if (Input.GetMouseButtonUp(0))
			{
				_isRotating = false;
			}
			Vector2 to = new Vector2(Input.mousePosition.x, Input.mousePosition.y) - GetDecalScreenPosition();
			float num = Vector2.SignedAngle(_startingRotationVector, to);
			DecalCursor.localEulerAngles = new Vector3(0f, 0f, num + _startingRotation);
			_currentData.Rotation = Mathf.RoundToInt(DecalCursor.localEulerAngles.z);
			if (_currentData.Rotation > 180f)
			{
				_currentData.Rotation -= 360f;
			}
			UpdateData();
		}
	}

	public void EndRotate()
	{
		UpdateData(createUndoRedo: true);
	}

	private void UpdateWidgetScaling()
	{
		if (_isScaling)
		{
			if (Input.GetMouseButtonUp(0))
			{
				_isScaling = false;
			}
			Vector2 a = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
			Vector2 decalScreenPosition = GetDecalScreenPosition();
			if (!(new Vector2(Mathf.Sign(a.x - decalScreenPosition.x), Mathf.Sign(a.y - decalScreenPosition.y)) != _scaleDirection))
			{
				float num = (Vector2.Distance(a, decalScreenPosition) - _startingScalingDistance) / 100f;
				_currentData.Scale = _startingScale + num;
				_currentData.Scale = (float)Mathf.RoundToInt(Mathf.Clamp(_currentData.Scale, _scaleLimits.x, _scaleLimits.y) * 100f) / 100f;
				DecalCursor.transform.localScale = Vector3.one * _currentData.Scale / _qualityScale;
				UpdateData();
			}
		}
	}

	public void EndScale()
	{
		UpdateData(createUndoRedo: true);
	}

	private void UpdateWidgetPositions()
	{
		float decalHandlesDelta = _settings.DecalHandlesDelta;
		Vector3[] array = new Vector3[4];
		DecalCursor.GetWorldCorners(array);
		Vector3 vector = array[0];
		Vector3 vector2 = array[1];
		Vector3 vector3 = array[2];
		RotateAnchor.gameObject.SetActive(DecalCursor.sizeDelta.x > decalHandlesDelta && DecalCursor.sizeDelta.y > decalHandlesDelta);
		RotateAnchor.position = (vector3 + vector2) / 2f + (vector2 - vector).normalized * decalHandlesDelta * 2f;
		for (int i = 0; i < 4; i++)
		{
			ResizeAnchors[i].gameObject.SetActive(DecalCursor.sizeDelta.x > decalHandlesDelta && DecalCursor.sizeDelta.y > decalHandlesDelta);
			ResizeAnchors[i].position = array[i];
		}
	}

	public void StartRotating()
	{
		if (!_isRotating)
		{
			SetStartVariables();
			_isRotating = true;
			Vector2 vector = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
			_startingRotationVector = vector - GetDecalScreenPosition();
		}
	}

	public void StartScaling()
	{
		if (!_isScaling)
		{
			SetStartVariables();
			_isScaling = true;
			Vector2 a = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
			Vector2 decalScreenPosition = GetDecalScreenPosition();
			_scaleDirection = new Vector2(Mathf.Sign(a.x - decalScreenPosition.x), Mathf.Sign(a.y - decalScreenPosition.y));
			_startingScalingDistance = Vector2.Distance(a, decalScreenPosition);
		}
	}

	public override void Back()
	{
		Cancel();
	}

	public override void Hide()
	{
		_currentData = null;
		_lastFrameData = null;
		Inspector.ResetInspector();
		base.Hide();
	}

	public void SetData(Vector2 position, float rotation, float scale, bool2 flip)
	{
		_currentData.Position.x = 100f * (position.x - _diagramBounds.xMin) / _diagramBounds.width;
		_currentData.Position.y = 100f * (position.y - _diagramBounds.yMin) / _diagramBounds.height;
		_currentData.Rotation = rotation;
		_currentData.Scale = scale;
		_currentData.Flip = flip;
	}

	public void SetStartVariables()
	{
		_startingRotation = _currentData.Rotation;
		_startingXPosition = _diagramBounds.xMin + _diagramBounds.width * _currentData.Position.x / 100f;
		_startingYPosition = _diagramBounds.yMin + _diagramBounds.height * _currentData.Position.y / 100f;
		_startingScale = _currentData.Scale;
	}

	public void Cancel()
	{
		Settings.Get<Audio>().CharacterCreator.AudioDecalCancel.Play();
		UndoRedoManager.Instance.ClearStackAfterID(base.PlayerOwner.Player.PlayerIndex, _previousActionCursor);
		_currentData.Position.x = 100f * (_previousData.Position.x - _diagramBounds.xMin) / _diagramBounds.width;
		_currentData.Position.y = 100f * (_previousData.Position.y - _diagramBounds.yMin) / _diagramBounds.height;
		_currentData.Scale = _previousData.RealScale;
		_currentData.Rotation = _previousData.Rotation;
		_currentData.Flip = _previousData.Flip;
		UpdateData();
		Hide();
	}

	public void Confirm()
	{
		Settings.Get<Audio>().CharacterCreator.AudioDecalConfirm.Play();
		Hide();
	}
}
