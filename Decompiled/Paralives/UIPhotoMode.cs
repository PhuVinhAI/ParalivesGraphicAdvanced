using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class UIPhotoMode : UIWindow
{
	public delegate void PhotoModeExitCallback();

	public static bool TakingPicture;

	public UIInspector Inspector;

	public Image FrameContainer;

	public RectTransform MainContainer;

	public Sprite[] Frames;

	public GameObject StickerModel;

	public TextMeshProUGUI TextModel;

	public TMP_FontAsset[] Fonts;

	private UIPhotoModeData _currentData;

	private ulong _previousAnimation;

	private int _undoRedoPosition;

	private Texture2D _lastPicture;

	private List<Image> _stickers = new List<Image>();

	private List<TextMeshProUGUI> _texts = new List<TextMeshProUGUI>();

	private ulong _previouslySelectedCharacter;

	public bool PhotoModeActive { get; set; }

	public float OverrideTime { get; set; } = -1f;

	public ulong CurrentCharacterGUID { get; set; }

	public static string PhotoModeSaveDirectory => Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\\ParalivesPhotoMode\\";

	public void Init()
	{
		if (!PhotoModeActive)
		{
			PhotoModeActive = true;
			_previouslySelectedCharacter = base.PlayerOwner.Player.GetSelectedCharacterGUID();
			_currentData = new UIPhotoModeData();
			_undoRedoPosition = base.PlayerOwner.Player.UndoRedo.ActionCursor;
			PostProcessingManager.Instance.AddFilter(Settings.Get<Accessibility>().DefaultPostProcessingPreset, isOnlyFilter: true);
			_currentData.Filter = Settings.Get<Accessibility>().DefaultPostProcessingPreset;
		}
	}

	private void OpenPremadesWindow()
	{
		List<ulong> list = new List<ulong>();
		foreach (KeyValuePair<ulong, CharacterVisual> photoModeDuplicatedCharacterVisual in CharacterManager.Instance.PhotoModeDuplicatedCharacterVisuals)
		{
			list.Add(photoModeDuplicatedCharacterVisual.Key);
		}
		UI.Get<UIPremadeCharacterSelection>().Show(OnCharacterSelected, showPremades: true, showNonPremades: true, list);
	}

	private void OnCharacterSelected(ulong guid)
	{
		AssetCharacter assetCharacter = AssetManager.Instance.GetAsset(guid).Copy() as AssetCharacter;
		assetCharacter.IsThumbnailDummy = false;
		assetCharacter.PremadeType = PremadeType.No;
		assetCharacter.Visual = assetCharacter.Visual.Copy();
		CharacterManager.Instance.FakePhotoCharacters.Add(assetCharacter);
		CharacterVisual characterVisual = UnityEngine.Object.Instantiate(CharacterManager.Instance.CharacterPrefab);
		characterVisual.CharacterGUID = assetCharacter.GUID;
		characterVisual.IsFakePhotoModeModel = true;
		CharacterManager.Instance.PhotoModeDuplicatedCharacterVisuals.Add(assetCharacter.GUID, characterVisual);
		CharacterManager.Instance.PhotoModeTemporaryAddedCharacterVisuals.Add(characterVisual.CharacterGUID, characterVisual);
		CharacterManager.Instance.SelectCharacter(assetCharacter.GUID, base.PlayerOwnerIndex);
	}

	private void Update()
	{
		if (!PhotoModeActive || _currentData == null)
		{
			return;
		}
		Inspector.CreateOrUpdateComponentVisualFromObject(_currentData);
		if (CharacterManager.Instance.PhotoModeDuplicatedCharacterVisuals.ContainsKey(CurrentCharacterGUID))
		{
			CharacterVisual characterVisual = CharacterManager.Instance.PhotoModeDuplicatedCharacterVisuals[CurrentCharacterGUID];
			CharacterAnimator characterAnimator = characterVisual.CharacterAnimator;
			if (_currentData.Animation != _previousAnimation)
			{
				_currentData.CurrentAnimancerState = characterAnimator.PlayAnimation(_currentData.Animation, null, 0f);
				_previousAnimation = _currentData.Animation;
			}
			if (characterAnimator != null)
			{
				_currentData.CurrentAnimancerState.NormalizedTime = _currentData.AnimationTime;
			}
			if (characterVisual.CensoredRectangleVisual != null)
			{
				characterVisual.CensoredRectangleVisual.CurrentPhotoModeBoneGroup = _currentData.CharacterCensoring;
				characterVisual.CensoredRectangleVisual.CurrentPhotoModeRendering = _currentData.CensoringEffect;
			}
		}
		OverrideTime = _currentData.TimeOfDay;
		PostProcessingManager.Instance.AddFilter(_currentData.Filter, isOnlyFilter: true);
		PostProcessingManager.Instance.SetFilterWeight(_currentData.Filter, _currentData.FilterIntensity);
		UpdateFrames();
		if (_currentData.DepthOfField)
		{
			ParaDepthOfField depthOfFieldData = new ParaDepthOfField
			{
				Mode = DepthOfFieldMode.Bokeh,
				FocusDistance = _currentData.FocusDistance,
				FocalLength = (int)_currentData.FocalLength,
				Aperture = _currentData.Aperture,
				BladeCount = 5,
				BladeCurvature = 1f,
				BladeRotation = 0
			};
			PostProcessingManager.Instance.AddMainDepthOfFiledFilter(depthOfFieldData);
		}
		else
		{
			PostProcessingManager.Instance.RemoveMainDepthOfFieldFilter();
		}
	}

	private void UpdateFrames()
	{
	}

	public override void Back()
	{
		ExitPhotoMode(null);
	}

	public void ExitPhotoMode(PhotoModeExitCallback callback)
	{
		UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(base.PlayerOwnerIndex);
		if (uITransitionFade.IsVisible)
		{
			return;
		}
		uITransitionFade.ActionFadedIn = delegate
		{
			PhotoModeActive = false;
			for (int num = base.PlayerOwner.Player.UndoRedo.ActionCursor; num > _undoRedoPosition; num--)
			{
				SystemManager.Instance.RegisterMessage(new MessageForceUndo());
			}
			if (callback == null)
			{
				SystemManager.Instance.RegisterMessage(new MessageSetPlayerBuildMode
				{
					PlayerIndex = base.PlayerOwnerIndex
				});
				base.PlayerOwner.Player.State = GameStates.BuildMode;
			}
			PostProcessingManager.Instance.AddFilter(Settings.Get<Accessibility>().DefaultPostProcessingPreset, isOnlyFilter: true);
			PostProcessingManager.Instance.RemoveMainDepthOfFieldFilter();
			if (_previouslySelectedCharacter != 0L)
			{
				CharacterManager.Instance.SelectCharacter(_previouslySelectedCharacter, base.PlayerOwnerIndex);
			}
			_undoRedoPosition = 0;
			_currentData = null;
			_previousAnimation = 0uL;
			_previouslySelectedCharacter = 0uL;
			Inspector.ResetInspector();
			PlayerManager.Instance.GetHybridPlayer(base.PlayerOwnerIndex).HybridCamera.FreeCamera.ConvertRatio(toPhotoMode: false);
			OverrideTime = -1f;
			CurrentCharacterGUID = 0uL;
			foreach (AssetCharacter character in CharacterManager.Instance.Characters)
			{
				character.Visual.Data.InPhotoMode = false;
				character.Visual.Data.IsTextureDirty = true;
			}
			foreach (KeyValuePair<ulong, CharacterVisual> photoModeDuplicatedCharacterVisual in CharacterManager.Instance.PhotoModeDuplicatedCharacterVisuals)
			{
				UnityEngine.Object.Destroy(photoModeDuplicatedCharacterVisual.Value.gameObject);
			}
			CharacterManager.Instance.FakePhotoCharacters.Clear();
			CharacterManager.Instance.PhotoModeTemporaryAddedCharacterVisuals.Clear();
			CharacterManager.Instance.PhotoModeDuplicatedCharacterVisuals.Clear();
			callback?.Invoke();
		};
		uITransitionFade.Show();
	}

	public Renderer[] GetRenderers()
	{
		Renderer[] array = new Renderer[CharacterManager.Instance.PhotoModeDuplicatedCharacterVisuals.Count];
		int num = 0;
		foreach (KeyValuePair<ulong, CharacterVisual> photoModeDuplicatedCharacterVisual in CharacterManager.Instance.PhotoModeDuplicatedCharacterVisuals)
		{
			array[num] = photoModeDuplicatedCharacterVisual.Value.Renderer;
			num++;
		}
		return array;
	}

	public void TakePhoto()
	{
		if (!TakingPicture)
		{
			StartCoroutine(TakePhotoCoroutine());
			UI.Get<UIFloatingText>().ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileScreenshotTaken, TranslationManager.Get("UIPrompt_ScreenshotSaved"));
		}
	}

	private IEnumerator TakePhotoCoroutine()
	{
		TakingPicture = true;
		WidgetManager.Instance.ChangeWidgetVisibility(base.PlayerOwnerIndex, show: false);
		base.PlayerOwner.UIManager.GetComponent<CanvasGroup>().alpha = 1E-05f;
		yield return new WaitForEndOfFrame();
		if (!Directory.Exists(PhotoModeSaveDirectory))
		{
			Directory.CreateDirectory(PhotoModeSaveDirectory);
		}
		string path = PhotoModeSaveDirectory + DateTime.Now.ToString("yyyyMMddHHmmssf") + ".png";
		Rect source = new Rect(0f, 0f, Screen.width, Screen.height);
		Texture2D texture2D = new Texture2D((int)source.width, (int)source.height);
		texture2D.ReadPixels(source, 0, 0);
		texture2D.Apply();
		byte[] bytes = texture2D.EncodeToPNG();
		File.WriteAllBytes(path, bytes);
		_lastPicture = texture2D;
		base.PlayerOwner.UIManager.GetComponent<CanvasGroup>().alpha = 1f;
		WidgetManager.Instance.ChangeWidgetVisibility(base.PlayerOwnerIndex, show: true);
		TakingPicture = false;
	}

	public void InitializeAnimatorFields()
	{
		CharacterVisual characterVisual = CharacterManager.Instance.PhotoModeDuplicatedCharacterVisuals[CurrentCharacterGUID];
		CharacterAnimator characterAnimator = characterVisual.CharacterAnimator;
		if (characterAnimator != null)
		{
			_currentData.Animation = characterAnimator.CurrentlyPlayingAnimationGUID;
			if (_currentData.CurrentAnimancerState != null)
			{
				int num = Mathf.RoundToInt(_currentData.CurrentAnimancerState.NormalizedTime * 100f) % 100;
				_currentData.AnimationTime = (float)num / 100f;
			}
		}
		if (characterVisual.CensoredRectangleVisual != null)
		{
			_currentData.CharacterCensoring = characterVisual.CensoredRectangleVisual.CurrentPhotoModeBoneGroup;
			_currentData.CensoringEffect = characterVisual.CensoredRectangleVisual.CurrentPhotoModeRendering;
		}
	}

	public void OnAnimationSelected(UIContextMenuItemData[] selectedItems)
	{
		UIContextMenuItemData uIContextMenuItemData = selectedItems[0];
		CharacterAnimator characterAnimator = CharacterManager.Instance.PhotoModeDuplicatedCharacterVisuals[CurrentCharacterGUID].CharacterAnimator;
		_currentData.CurrentAnimancerState = characterAnimator.PlayAnimation(uIContextMenuItemData.ItemGUID, null, 0f);
		_currentData.AnimationTime = 0f;
		_currentData.Animation = uIContextMenuItemData.ItemGUID;
	}

	public void SetTimeOfDay(float time)
	{
		_currentData.TimeOfDay = time;
	}

	public bool HasCharacterVisualLoaded(ulong GUID)
	{
		return CharacterManager.Instance.PhotoModeDuplicatedCharacterVisuals.ContainsKey(GUID);
	}

	public void AddVisual(ulong GUID, CharacterVisual visual)
	{
		CharacterManager.Instance.PhotoModeDuplicatedCharacterVisuals.Add(GUID, visual);
	}
}
