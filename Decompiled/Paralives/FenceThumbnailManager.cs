using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FenceThumbnailManager : RequestManagerBase<FenceThumbnailRequest>
{
	public Camera ThumbnailCamera;

	public Light DirectionalLight;

	public GameObject Fence;

	public GameObject PostA;

	public GameObject PostB;

	public MeshFilter FenceMeshFilter;

	public MeshFilter PostAMeshFilter;

	public MeshFilter PostBMeshFilter;

	public MeshRenderer FenceMeshRenderer;

	public MeshRenderer PostAMeshRenderer;

	public MeshRenderer PostBMeshRenderer;

	public static FenceThumbnailManager Instance { get; private set; }

	private void Start()
	{
		Instance = this;
	}

	public FenceThumbnailRequest CreateRequest(ulong fenceGUID, Color[] colors, FenceThumbnailRequest.ThumbnailCreated onThumbnailCreated = null, bool writeFile = true)
	{
		FenceThumbnailRequest fenceThumbnailRequest = CreateRequest(fenceGUID, removePending: true);
		fenceThumbnailRequest.FenceGUID = fenceGUID;
		fenceThumbnailRequest.Colors = colors;
		fenceThumbnailRequest.OnThumbnailCreated += onThumbnailCreated;
		fenceThumbnailRequest.WriteThumbnailFile = writeFile;
		return fenceThumbnailRequest;
	}

	protected override void UpdateRequest(FenceThumbnailRequest request)
	{
		if (request.IsCancelled)
		{
			request.CurrentPhase = FenceThumbnailRequestPhase.Finalize;
		}
		else if (request.CurrentPhase == FenceThumbnailRequestPhase.Setup)
		{
			Fence.SetActive(value: true);
			PostA.SetActive(value: true);
			PostB.SetActive(value: true);
			Color[] colors = request.Colors;
			Fences fences = Settings.Get<Fences>();
			ulong fenceGUID = request.FenceGUID;
			FenceData fenceByGUID = fences.GetFenceByGUID(fenceGUID);
			if (fenceByGUID == null)
			{
				request.IsCancelled = true;
				return;
			}
			float num = fenceByGUID.ExtremityPadding;
			if (num * 2f >= 1f)
			{
				num = 0f;
			}
			PostAMeshFilter.sharedMesh = AssetManager.Instance.GetMesh(fenceByGUID.ExtremityMesh);
			PostBMeshFilter.sharedMesh = AssetManager.Instance.GetMesh(fenceByGUID.ExtremityMesh);
			FenceMeshFilter.sharedMesh = MeshResizeManager.ResizeMesh(AssetManager.Instance.GetAsset(fenceByGUID.MainMesh) as AssetMesh, new Vector3(1f - num * 2f, 1f, 1f), new bool3(x: true, y: false, z: false), new Vector3(0f, 0f - fenceByGUID.HeightOffset, 0.5f), FenceMeshFilter.sharedMesh);
			FenceMeshFilter.transform.position = PostBMeshFilter.transform.position + PostBMeshFilter.transform.right * num;
			Material material = MaterialBuilder.Init().WithSurfaces(new List<ulong>(fenceByGUID.Surfaces.ToUlongArray())).WithColorZoneDefinition(ZoneDefinition.VertexZones)
				.WithColors(colors)
				.BuildNew();
			PostAMeshRenderer.material = material;
			PostBMeshRenderer.material = material;
			FenceMeshRenderer.material = material;
			request.CurrentPhase = FenceThumbnailRequestPhase.CaptureThumbnailScreenshot;
		}
		else if (request.CurrentPhase == FenceThumbnailRequestPhase.CaptureThumbnailScreenshot)
		{
			if (!request.IsCancelled)
			{
				LightManager.Instance.ToggleSkybox(isOn: false);
				PostProcessingManager.Instance.AddFilter(Settings.Get<PostProcessingPresets>().ThumbnailPostProcessing, isOnlyFilter: true);
				DirectionalLight.enabled = true;
				CaptureFenceThumbnail(request);
				PostProcessingManager.Instance.AddFilter(Settings.Get<Accessibility>().DefaultPostProcessingPreset, isOnlyFilter: true);
				DirectionalLight.enabled = false;
				LightManager.Instance.ToggleSkybox(isOn: true);
				request.CurrentPhase = FenceThumbnailRequestPhase.Finalize;
				Fence.SetActive(value: false);
				PostA.SetActive(value: false);
				PostB.SetActive(value: false);
			}
		}
		else
		{
			_ = request.CurrentPhase;
			_ = 2;
		}
	}

	private void CaptureFenceThumbnail(FenceThumbnailRequest request)
	{
		BuildModeThumbnails buildModeThumbnails = Settings.Get<BuildModeThumbnails>();
		ItemThumbnailCameraSettings fenceThumbnailSettings = buildModeThumbnails.FenceThumbnailSettings;
		RenderTexture renderTexture = (RenderTexture.active = RenderTexture.GetTemporary(buildModeThumbnails.ThumbnailWidth, buildModeThumbnails.ThumbnailHeight, 24, RenderTextureFormat.ARGB32));
		ThumbnailCamera.targetTexture = renderTexture;
		UniversalAdditionalCameraData component = ThumbnailCamera.GetComponent<UniversalAdditionalCameraData>();
		DirectionalLight.transform.localEulerAngles = fenceThumbnailSettings.DirectionalLightAngle;
		DirectionalLight.color = buildModeThumbnails.DirectionalLightColor;
		DirectionalLight.intensity = fenceThumbnailSettings.DirectionalLightIntensity;
		ThumbnailCamera.transform.localPosition = fenceThumbnailSettings.CameraPosition;
		ThumbnailCamera.transform.localEulerAngles = fenceThumbnailSettings.CameraAngle;
		component.renderPostProcessing = false;
		ThumbnailCamera.Render();
		Texture2D texture2D = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.ARGB32, mipChain: false);
		texture2D.ReadPixels(new Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0);
		texture2D.Apply();
		component.renderPostProcessing = true;
		ThumbnailCamera.Render();
		Texture2D texture2D2 = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.ARGB32, mipChain: false);
		texture2D2.ReadPixels(new Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0);
		texture2D2.Apply();
		Color[] pixels = texture2D.GetPixels();
		Color[] pixels2 = texture2D2.GetPixels();
		for (int i = 0; i < pixels.Length; i++)
		{
			pixels2[i].a = pixels[i].a;
		}
		texture2D2.SetPixels(pixels2);
		texture2D2.Apply();
		RenderTexture.ReleaseTemporary(renderTexture);
		request.ThumbnailTexture = texture2D2;
		if (request.WriteThumbnailFile)
		{
			ThumbnailManager.Instance.SavePNG(request.ThumbnailTexture, ThumbnailManager.GetFilePath(request.FenceGUID), "_GeneratedThumbnails/Fences/");
		}
		request.OnThumbnailCreatedCallback();
	}

	protected override bool IsCompleted(FenceThumbnailRequest request)
	{
		return request.CurrentPhase == FenceThumbnailRequestPhase.Finalize;
	}
}
