using System;
using TriLibCore.Utils;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace TriLibCore.Samples;

public class AssetViewerBase : AbstractInputSystem
{
	[SerializeField]
	private RectTransform _loadingBar;

	[SerializeField]
	private GameObject _helpWrapper;

	[SerializeField]
	private GameObject _loadingWrapper;

	[SerializeField]
	private GameObject _modelUrlDialog;

	[SerializeField]
	private InputField _modelUrl;

	[SerializeField]
	protected Slider PlaybackSlider;

	[SerializeField]
	protected Text PlaybackTime;

	[SerializeField]
	protected Dropdown PlaybackAnimation;

	[SerializeField]
	protected Selectable Play;

	[SerializeField]
	protected Selectable Stop;

	protected AssetLoaderOptions AssetLoaderOptions;

	public Vector2 CameraAngle;

	protected const float InputMultiplierRatio = 0.1f;

	protected const float MaxPitch = 80f;

	public static AssetViewerBase Instance { get; private set; }

	public GameObject RootGameObject { get; protected set; }

	protected void UpdateCamera()
	{
		CameraAngle.x = Mathf.Repeat(CameraAngle.x + GetAxis("Mouse X"), 360f);
		CameraAngle.y = Mathf.Clamp(CameraAngle.y + GetAxis("Mouse Y"), -80f, 80f);
	}

	public void ShowHelp()
	{
		_helpWrapper.SetActive(value: true);
	}

	public void HideHelp()
	{
		_helpWrapper.SetActive(value: false);
	}

	public void ShowModelUrlDialog()
	{
		_modelUrlDialog.SetActive(value: true);
		_modelUrl.Select();
		_modelUrl.ActivateInputField();
	}

	public void HideModelUrlDialog()
	{
		_modelUrlDialog.SetActive(value: false);
		_modelUrl.text = null;
	}

	protected void LoadModelFromFile(GameObject wrapperGameObject = null, Action<AssetLoaderContext> onMaterialsLoad = null)
	{
		SetLoading(value: false);
		AssetLoaderFilePicker.Create().LoadModelFromFilePickerAsync("Select a File", OnLoad, onMaterialsLoad ?? new Action<AssetLoaderContext>(OnMaterialsLoad), OnProgress, OnBeginLoadModel, OnError, wrapperGameObject ?? base.gameObject, AssetLoaderOptions);
	}

	protected void LoadModelFromURL(UnityWebRequest request, string fileExtension, GameObject wrapperGameObject = null, object customData = null, Action<AssetLoaderContext> onMaterialsLoad = null)
	{
		HideModelUrlDialog();
		SetLoading(value: true);
		OnBeginLoadModel(hasFiles: true);
		fileExtension = fileExtension.ToLowerInvariant();
		bool flag = fileExtension == "zip" || fileExtension == ".zip";
		AssetDownloader.LoadModelFromUri(request, OnLoad, onMaterialsLoad ?? new Action<AssetLoaderContext>(OnMaterialsLoad), OnProgress, OnError, wrapperGameObject, AssetLoaderOptions, customData, flag ? null : fileExtension, flag);
	}

	protected void LoadModelFromURLWithDialogValues()
	{
		if (!string.IsNullOrWhiteSpace(_modelUrl.text))
		{
			UnityWebRequest unityWebRequest = AssetDownloader.CreateWebRequest(_modelUrl.text.Trim());
			string fileExtension = FileUtils.GetFileExtension(unityWebRequest.uri.Segments[unityWebRequest.uri.Segments.Length - 1], includeDot: false);
			LoadModelFromURL(unityWebRequest, fileExtension);
		}
	}

	protected virtual void OnBeginLoadModel(bool hasFiles)
	{
		if (hasFiles)
		{
			if (RootGameObject != null)
			{
				UnityEngine.Object.Destroy(RootGameObject);
			}
			SetLoading(value: true);
		}
	}

	protected void SetLoading(bool value)
	{
		Selectable[] array = UnityEngine.Object.FindObjectsOfType<Selectable>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].interactable = !value;
		}
		_loadingBar.gameObject.SetActive(value);
	}

	protected virtual void Start()
	{
		Dispatcher.CheckInstance();
		PasteManager.CheckInstance();
		Instance = this;
	}

	protected virtual void OnProgress(AssetLoaderContext assetLoaderContext, float value)
	{
		_loadingBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (float)Screen.width * value);
	}

	protected virtual void OnError(IContextualizedError contextualizedError)
	{
		Debug.LogError(contextualizedError);
		RootGameObject = null;
		SetLoading(value: false);
	}

	protected virtual void OnLoad(AssetLoaderContext assetLoaderContext)
	{
	}

	protected virtual void OnMaterialsLoad(AssetLoaderContext assetLoaderContext)
	{
		SetLoading(value: false);
	}

	public virtual void PlayAnimation()
	{
	}

	public virtual void StopAnimation()
	{
	}

	public virtual void PlaybackAnimationChanged(int index)
	{
	}

	public virtual void PlaybackSliderChanged(float value)
	{
	}
}
