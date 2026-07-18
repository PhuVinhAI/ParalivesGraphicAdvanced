using Setting;
using UnityEngine;

public class UISelectedSwatchButton : UISelectedElement
{
	public delegate void UISelectedSwatchEdited(Swatch newSwatch, int playerIndex);

	public delegate void UISelectedSwatchPreviewed(Swatch previewedSwatch, int playerIndex);

	public delegate void UISelectedSwatchGroupChanged(ulong groupGUID, int playerIndex);

	public delegate void UISelectedSwatchThumbnailChanged(SwatchThumbnailType swatchThumbnailType, int playerIndex);

	public delegate void UISelectedColorZoneNameChanged(ulong newName, int index, int playerIndex);

	public delegate void UISelectedDefaultSwatchChanged(ulong swathGUID, int playerIndex);

	public SwatchColorZoneCount ColorZoneCount;

	public UISwatchThumbnail Thumbnail;

	public SwatchThumbnailType ThumbnailType;

	public ulong SwatchGroupGUID;

	public Swatch CurrentSwatch;

	private int _playerIndex;

	private ulong _currentSwatchGUID;

	private ulong _defaultSwatchGUID;

	private ulong[] _colorZoneNames;

	private Color[] _currentColors;

	private ulong[] _currentSurfaceOverrides;

	private ulong[] _defaultSurfaces;

	private string _nameForNewSwathGroup;

	private UISwatchSelection _uiSwatchSelection;

	public event UISelectedSwatchEdited OnUISelectedSwatchEdited;

	public event UISelectedSwatchPreviewed OnUIPreviewSwatch;

	public event UISelectedSwatchGroupChanged OnUISelectedSwatchGroupChanged;

	public event UISelectedSwatchThumbnailChanged OnUISelectedSwatchThumbnailChanged;

	public event UISelectedColorZoneNameChanged OnUISelectedColorZoneNameChanged;

	public event UISelectedDefaultSwatchChanged OnUISelectedDefaultSwatchChanged;

	public UISelectedSwatchButton(UISelectedSwatchEdited swatchEditDelegate, UISelectedSwatchPreviewed swatchPreviewDelegate, Swatch currentSwatch, int playerIndex, SwatchColorZoneCount colorZoneCount, SwatchThumbnailType thumbnailType, ulong swatchGroup, Color[] colors, ulong[] surfaceOverrides, ulong defaultSwatch, ulong[] defaultSurfaces, string nameForNewSwathGroup, ulong[] colorZoneNames, UISelectedDefaultSwatchChanged defaultSwatchChangeDelegate, UISelectedColorZoneNameChanged colorZoneNameChangeDelegate, UISelectedSwatchGroupChanged swatchGroupChangeDelegate, UISelectedSwatchThumbnailChanged swatchThumbnailChangeDelegate)
	{
		CurrentSwatch = currentSwatch;
		ThumbnailType = thumbnailType;
		ColorZoneCount = colorZoneCount;
		_playerIndex = playerIndex;
		_currentSwatchGUID = currentSwatch.GUID;
		_defaultSwatchGUID = defaultSwatch;
		SwatchGroupGUID = swatchGroup;
		_currentColors = colors;
		_currentSurfaceOverrides = surfaceOverrides;
		_defaultSurfaces = defaultSurfaces;
		_colorZoneNames = colorZoneNames;
		_nameForNewSwathGroup = nameForNewSwathGroup;
		this.OnUISelectedDefaultSwatchChanged = defaultSwatchChangeDelegate;
		this.OnUISelectedColorZoneNameChanged = colorZoneNameChangeDelegate;
		this.OnUISelectedSwatchGroupChanged = swatchGroupChangeDelegate;
		this.OnUISelectedSwatchThumbnailChanged = swatchThumbnailChangeDelegate;
		OnUISelectedSwatchEdited += swatchEditDelegate;
		OnUIPreviewSwatch += swatchPreviewDelegate;
	}

	public override bool HasDelegate()
	{
		return this.OnUISelectedSwatchEdited != null;
	}

	public override void ElementInteraction(int playerIndex)
	{
		Settings.Get<Audio>().BuildMode.AudioSelectItem.Play();
		_uiSwatchSelection = UI.Get<UISwatchSelection>(playerIndex);
		_uiSwatchSelection.Show(SwatchGroupGUID, _currentSwatchGUID, ColorZoneCount, ThumbnailType, _currentColors, _currentSurfaceOverrides, _defaultSwatchGUID, _defaultSurfaces, Thumbnail.GetComponent<RectTransform>(), OnSwatchChanged, null, -1f, null, supportsPatterns: false, null, 0uL, allowAdd: true, allowEdit: true, nameForNewSwathGroup: _nameForNewSwathGroup, colorZoneNames: _colorZoneNames, userChangedSwatchGroupCallback: OnSwatchGroupChanged, userChangeColorZoneName: OnColorZoneNameChanged, userChangedSwatchThumbnailType: OnSwatchThumbnailTypeChanged);
		_uiSwatchSelection.SwatchList.SetSwatchPreview(OnSwatchPreview);
	}

	private void OnSwatchChanged(Swatch newSwatch)
	{
		bool flag = ModManager.Instance.ModBeingEdited != 0;
		if (Input.GetKey(KeyCode.LeftAlt) && flag)
		{
			this.OnUISelectedDefaultSwatchChanged?.Invoke(newSwatch.GUID, _playerIndex);
			_defaultSwatchGUID = newSwatch.GUID;
			return;
		}
		_currentSwatchGUID = newSwatch.GUID;
		_currentColors = newSwatch.GetColors();
		Thumbnail.UpdateThumbnailColors(newSwatch.GetColors(), 0uL);
		this.OnUISelectedSwatchEdited?.Invoke(newSwatch, _playerIndex);
	}

	private void OnSwatchPreview(Swatch previewedSwatch, bool fromHover, bool fromDisable)
	{
		this.OnUIPreviewSwatch?.Invoke(previewedSwatch, _playerIndex);
	}

	private void OnColorZoneNameChanged(ulong newName, int index)
	{
		this.OnUISelectedColorZoneNameChanged?.Invoke(newName, index, _playerIndex);
	}

	private void OnSwatchGroupChanged(ulong groupGUID)
	{
		SwatchGroupGUID = groupGUID;
		this.OnUISelectedSwatchGroupChanged?.Invoke(groupGUID, _playerIndex);
		Thumbnail.UpdateThumbnailColors(_currentColors, 0uL);
	}

	private void OnSwatchThumbnailTypeChanged(SwatchThumbnailType swatchThumbnailType)
	{
		ThumbnailType = swatchThumbnailType;
		Thumbnail.ShowThumbnail(swatchThumbnailType, SwatchGroupGUID);
		this.OnUISelectedSwatchThumbnailChanged?.Invoke(swatchThumbnailType, _playerIndex);
	}
}
