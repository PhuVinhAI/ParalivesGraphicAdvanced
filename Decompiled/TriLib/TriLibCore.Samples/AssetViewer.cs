using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using HDRLoader;
using TriLibCore.Extensions;
using TriLibCore.SFB;
using TriLibCore.Utils;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TriLibCore.Samples;

public class AssetViewer : AssetViewerBase
{
	private const float MaxCameraDistanceRatio = 3f;

	protected const float CameraDistanceRatio = 2f;

	protected const float MinCameraDistance = 0.01f;

	protected const float SkyboxScale = 100f;

	[SerializeField]
	protected GameObject Skybox;

	[SerializeField]
	protected CanvasScaler CanvasScaler;

	[SerializeField]
	private Dropdown _camerasDropdown;

	[SerializeField]
	private Toggle _loadCamerasToggle;

	[SerializeField]
	private Toggle _loadLightsToggle;

	[SerializeField]
	private Renderer _skyboxRenderer;

	[SerializeField]
	private Light _light;

	[SerializeField]
	private Material _skyboxMaterialPreset;

	[SerializeField]
	private ReflectionProbe _reflectionProbe;

	[SerializeField]
	private Slider _skyboxExposureSlider;

	[SerializeField]
	private Text _loadingTimeText;

	[SerializeField]
	private Camera _mainCamera;

	protected float CameraDistance = 1f;

	protected Vector3 CameraPivot;

	protected float InputMultiplier = 1f;

	private Material _skyboxMaterial;

	private Texture2D _skyboxTexture;

	private List<AnimationClip> _animations;

	private Animation _animation;

	private IList<Camera> _cameras;

	private Stopwatch _stopwatch;

	private long _initialMemory;

	private Vector2 _lightAngle = new Vector2(0f, -45f);

	private AnimationState CurrentAnimationState
	{
		get
		{
			if (_animation != null)
			{
				return _animation[PlaybackAnimation.options[PlaybackAnimation.value].text];
			}
			return null;
		}
	}

	private bool AnimationIsPlaying
	{
		get
		{
			if (_animation != null)
			{
				return _animation.isPlaying;
			}
			return false;
		}
	}

	public void LoadModelFromFile()
	{
		AssetLoaderOptions.ImportCameras = _loadCamerasToggle.isOn;
		AssetLoaderOptions.ImportLights = _loadLightsToggle.isOn;
		LoadModelFromFile(null, null);
	}

	public new void LoadModelFromURLWithDialogValues()
	{
		AssetLoaderOptions.ImportCameras = _loadCamerasToggle.isOn;
		AssetLoaderOptions.ImportLights = _loadLightsToggle.isOn;
		base.LoadModelFromURLWithDialogValues();
	}

	public void LoadSkyboxFromFile()
	{
		SetLoading(value: false);
		string title = "Select a skybox image";
		ExtensionFilter[] extensions = new ExtensionFilter[1]
		{
			new ExtensionFilter("Radiance HDR Image (hdr)", "hdr")
		};
		StandaloneFileBrowser.OpenFilePanelAsync(title, null, extensions, multiselect: true, OnSkyboxStreamSelected);
	}

	public void ClearSkybox()
	{
		if (_skyboxMaterial == null)
		{
			_skyboxMaterial = Object.Instantiate(_skyboxMaterialPreset);
		}
		_skyboxMaterial.mainTexture = null;
		_skyboxExposureSlider.value = 1f;
		OnSkyboxExposureChanged(1f);
	}

	public void ResetModelScale()
	{
		if (base.RootGameObject != null)
		{
			base.RootGameObject.transform.localScale = Vector3.one;
		}
	}

	public override void PlayAnimation()
	{
		if (!(_animation == null))
		{
			_animation.Play(PlaybackAnimation.options[PlaybackAnimation.value].text, PlayMode.StopAll);
		}
	}

	public override void StopAnimation()
	{
		if (!(_animation == null))
		{
			PlaybackSlider.value = 0f;
			_animation.Stop();
			SampleAnimationAt(0f);
		}
	}

	public override void PlaybackAnimationChanged(int index)
	{
		StopAnimation();
	}

	public void CameraChanged(int index)
	{
		for (int i = 0; i < _cameras.Count; i++)
		{
			_cameras[i].enabled = false;
		}
		if (index == 0)
		{
			_mainCamera.enabled = true;
		}
		else
		{
			_cameras[index - 1].enabled = true;
		}
	}

	public override void PlaybackSliderChanged(float value)
	{
		if (!AnimationIsPlaying && CurrentAnimationState != null)
		{
			SampleAnimationAt(value);
		}
	}

	private void SampleAnimationAt(float value)
	{
		if (!(_animation == null) && !(base.RootGameObject == null))
		{
			AnimationClip clip = _animation.GetClip(PlaybackAnimation.options[PlaybackAnimation.value].text);
			clip.SampleAnimation(base.RootGameObject, clip.length * value);
		}
	}

	private void OnSkyboxStreamSelected(IList<ItemWithStream> files)
	{
		if (files != null && files.Count > 0 && files[0].HasData)
		{
			Dispatcher.InvokeAsyncUnchecked(LoadSkybox, files[0].OpenStream());
		}
		else
		{
			Dispatcher.InvokeAsync(ClearSkybox);
		}
	}

	private IEnumerator DoLoadSkybox(Stream stream)
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		if (_skyboxTexture != null)
		{
			Object.Destroy(_skyboxTexture);
		}
		ClearSkybox();
		_skyboxTexture = global::HDRLoader.HDRLoader.Load(stream, out var _, out var exposure);
		_skyboxMaterial.mainTexture = _skyboxTexture;
		_skyboxExposureSlider.value = 1f;
		OnSkyboxExposureChanged(exposure);
		stream.Close();
		SetLoading(value: false);
	}

	private void LoadSkybox(Stream stream)
	{
		SetLoading(value: true);
		StartCoroutine(DoLoadSkybox(stream));
	}

	public void OnSkyboxExposureChanged(float exposure)
	{
		_skyboxMaterial.SetFloat("_Exposure", exposure);
		_skyboxRenderer.material = _skyboxMaterial;
		RenderSettings.skybox = _skyboxMaterial;
		DynamicGI.UpdateEnvironment();
		_reflectionProbe.RenderProbe();
	}

	protected override void Start()
	{
		base.Start();
		if (SystemInfo.deviceType == DeviceType.Handheld)
		{
			CanvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		}
		AssetLoaderOptions = AssetLoader.CreateDefaultLoaderOptions();
		AssetLoaderOptions.Timeout = 180;
		AssetLoaderOptions.ShowLoadingWarnings = true;
		ClearSkybox();
	}

	private void Update()
	{
		ProcessInput();
		UpdateHUD();
	}

	protected virtual void ProcessInput()
	{
		if (_mainCamera.enabled)
		{
			ProcessInputInternal(_mainCamera.transform);
		}
	}

	private void ProcessInputInternal(Transform cameraTransform)
	{
		if (EventSystem.current.IsPointerOverGameObject())
		{
			return;
		}
		if (GetMouseButton(0))
		{
			if (GetKey(KeyCode.LeftAlt) || GetKey(KeyCode.RightAlt))
			{
				_lightAngle.x = Mathf.Repeat(_lightAngle.x + GetAxis("Mouse X"), 360f);
				_lightAngle.y = Mathf.Clamp(_lightAngle.y + GetAxis("Mouse Y"), -80f, 80f);
			}
			else
			{
				UpdateCamera();
			}
		}
		if (GetMouseButton(2))
		{
			CameraPivot -= cameraTransform.up * GetAxis("Mouse Y") * InputMultiplier + cameraTransform.right * GetAxis("Mouse X") * InputMultiplier;
		}
		CameraDistance = Mathf.Min(CameraDistance - GetMouseScrollDelta().y * InputMultiplier, InputMultiplier * 10f * 3f);
		if (CameraDistance < 0f)
		{
			CameraPivot += cameraTransform.forward * (0f - CameraDistance);
			CameraDistance = 0f;
		}
		Skybox.transform.position = CameraPivot;
		cameraTransform.position = CameraPivot + Quaternion.AngleAxis(CameraAngle.x, Vector3.up) * Quaternion.AngleAxis(CameraAngle.y, Vector3.right) * new Vector3(0f, 0f, Mathf.Max(0.01f, CameraDistance));
		cameraTransform.LookAt(CameraPivot);
		_light.transform.position = CameraPivot + Quaternion.AngleAxis(_lightAngle.x, Vector3.up) * Quaternion.AngleAxis(_lightAngle.y, Vector3.right) * Vector3.forward;
		_light.transform.LookAt(CameraPivot);
	}

	private void UpdateHUD()
	{
		AnimationState currentAnimationState = CurrentAnimationState;
		float num = ((currentAnimationState == null) ? 0f : (PlaybackSlider.value * currentAnimationState.length % currentAnimationState.length));
		float num2 = num % 60f;
		float num3 = num * 100f % 100f;
		PlaybackTime.text = $"{num2:00}:{num3:00}";
		float num4 = ((currentAnimationState == null) ? 0f : (currentAnimationState.normalizedTime % 1f));
		if (AnimationIsPlaying)
		{
			PlaybackSlider.value = (float.IsNaN(num4) ? 0f : num4);
		}
		bool animationIsPlaying = AnimationIsPlaying;
		if (_animation != null)
		{
			Play.gameObject.SetActive(!animationIsPlaying);
			Stop.gameObject.SetActive(animationIsPlaying);
		}
		else
		{
			Play.gameObject.SetActive(value: true);
			Stop.gameObject.SetActive(value: false);
			PlaybackSlider.value = 0f;
		}
	}

	protected override void OnBeginLoadModel(bool hasFiles)
	{
		base.OnBeginLoadModel(hasFiles);
		if (hasFiles)
		{
			_animations = null;
			_loadingTimeText.text = null;
			_stopwatch = new Stopwatch();
			_stopwatch.Start();
		}
	}

	protected override void OnLoad(AssetLoaderContext assetLoaderContext)
	{
		base.OnLoad(assetLoaderContext);
		ResetModelScale();
		_camerasDropdown.options.Clear();
		PlaybackAnimation.options.Clear();
		_cameras = null;
		_animation = null;
		_mainCamera.enabled = true;
		if (assetLoaderContext.RootGameObject != null)
		{
			if (assetLoaderContext.Options.ImportCameras)
			{
				_cameras = assetLoaderContext.RootGameObject.GetComponentsInChildren<Camera>();
				if (_cameras.Count > 0)
				{
					_camerasDropdown.gameObject.SetActive(value: true);
					_camerasDropdown.options.Add(new Dropdown.OptionData("User Camera"));
					for (int i = 0; i < _cameras.Count; i++)
					{
						Camera camera = _cameras[i];
						camera.enabled = false;
						_camerasDropdown.options.Add(new Dropdown.OptionData(camera.name));
					}
					_camerasDropdown.captionText.text = _cameras[0].name;
				}
				else
				{
					_cameras = null;
				}
			}
			_animation = assetLoaderContext.RootGameObject.GetComponent<Animation>();
			if (_animation != null)
			{
				_animations = _animation.GetAllAnimationClips();
				if (_animations.Count > 0)
				{
					PlaybackAnimation.interactable = true;
					for (int j = 0; j < _animations.Count; j++)
					{
						AnimationClip animationClip = _animations[j];
						PlaybackAnimation.options.Add(new Dropdown.OptionData(animationClip.name));
					}
					PlaybackAnimation.captionText.text = _animations[0].name;
				}
				else
				{
					_animation = null;
				}
			}
			_camerasDropdown.value = 0;
			PlaybackAnimation.value = 0;
			StopAnimation();
			base.RootGameObject = assetLoaderContext.RootGameObject;
		}
		if (_cameras == null)
		{
			_camerasDropdown.gameObject.SetActive(value: false);
		}
		if (_animation == null)
		{
			PlaybackAnimation.interactable = false;
			PlaybackAnimation.captionText.text = "No Animations";
		}
		ModelTransformChanged();
	}

	protected virtual void ModelTransformChanged()
	{
		if (base.RootGameObject != null && _mainCamera.enabled)
		{
			Bounds bounds = base.RootGameObject.CalculateBounds();
			_mainCamera.FitToBounds(bounds, 2f);
			CameraDistance = _mainCamera.transform.position.magnitude;
			CameraPivot = bounds.center;
			Skybox.transform.localScale = bounds.size.magnitude * 100f * Vector3.one;
			InputMultiplier = bounds.size.magnitude * 0.1f;
			CameraAngle = Vector2.zero;
		}
	}

	protected override void OnError(IContextualizedError contextualizedError)
	{
		base.OnError(contextualizedError);
		StopAnimation();
		_stopwatch?.Stop();
	}

	protected override void OnMaterialsLoad(AssetLoaderContext assetLoaderContext)
	{
		base.OnMaterialsLoad(assetLoaderContext);
		_stopwatch.Stop();
		string text = $"Loaded in: {_stopwatch.Elapsed.Minutes:00}:{_stopwatch.Elapsed.Seconds:00}";
		_loadingTimeText.text = text;
		UnityEngine.Debug.Log(text);
		ModelTransformChanged();
	}
}
