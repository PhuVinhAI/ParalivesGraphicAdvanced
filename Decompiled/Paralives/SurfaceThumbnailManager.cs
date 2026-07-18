using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class SurfaceThumbnailManager : RequestManagerBase<SurfaceThumbnailRequest>
{
	[Header("References")]
	public Camera ThumbnailCamera;

	public Light DirectionalLight;

	public GameObject Floor;

	public GameObject WallLeft;

	public GameObject WallRight;

	public GameObject Ceiling;

	public MeshRenderer MeshRendererFloor;

	public MeshRenderer MeshRendererWallLeft;

	public MeshRenderer MeshRendererWallRight;

	public MeshRenderer MeshRendererCeiling;

	private Material _defaultWallMaterial;

	private Material _defaultFloorMaterial;

	public static SurfaceThumbnailManager Instance { get; private set; }

	private void Start()
	{
		Instance = this;
		Surfaces surfaces = Settings.Get<Surfaces>();
		ulong defaultWallSurface = surfaces.DefaultWallSurface;
		Color[] colors = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(surfaces.GetSurfaceByGUID(defaultWallSurface).DefaultSwatchGroup).GetColors();
		_defaultWallMaterial = MaterialBuilder.Init().WithSurfaces(new List<ulong> { defaultWallSurface, defaultWallSurface, defaultWallSurface, defaultWallSurface }).WithColorZoneDefinition(ZoneDefinition.ColorZoneMapNew)
			.WithColors(colors)
			.IsWall()
			.WithLightingMethod(surfaces.DefaultLightingMethod)
			.WithTilingScaling(new Vector2(5f, 2f))
			.BuildNew();
		defaultWallSurface = surfaces.DefaultFloorSurface;
		Color color = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(surfaces.GetSurfaceByGUID(defaultWallSurface).DefaultSwatchGroup).GetColors()[0];
		_defaultFloorMaterial = MaterialBuilder.Init().WithSurfaces(new List<ulong> { defaultWallSurface, defaultWallSurface, defaultWallSurface, defaultWallSurface }).WithColorZoneDefinition(ZoneDefinition.ColorZoneMapNew)
			.WithColors(new Color[4] { color, color, color, color })
			.WithLightingMethod(surfaces.DefaultLightingMethod)
			.WithTilingScaling(new Vector2(10f, 10f))
			.BuildNew();
	}

	public SurfaceThumbnailRequest CreateRequest(ulong surfaceGUID, SurfaceThumbnailRequest.ThumbnailCreated onThumbnailCreated = null, Color[] colors = null, bool writeFile = true, bool isFromVariantSurface = false)
	{
		SurfaceThumbnailRequest surfaceThumbnailRequest = CreateRequest(surfaceGUID, removePending: true);
		surfaceThumbnailRequest.SurfaceGUID = surfaceGUID;
		surfaceThumbnailRequest.Colors = colors;
		surfaceThumbnailRequest.OnThumbnailCreated += onThumbnailCreated;
		surfaceThumbnailRequest.WriteThumbnailFile = writeFile;
		Surfaces surfaces = Settings.Get<Surfaces>();
		Surface surfaceByGUID = surfaces.GetSurfaceByGUID(surfaceGUID);
		if (surfaces.IsSurfaceFloor(surfaceByGUID) || isFromVariantSurface)
		{
			surfaceThumbnailRequest.ThumbnailType = SurfaceThumbnailType.Floor;
		}
		else if (surfaces.IsSurfaceWall(surfaceByGUID))
		{
			surfaceThumbnailRequest.ThumbnailType = SurfaceThumbnailType.Wall;
		}
		else if (surfaces.IsSurfaceCeiling(surfaceByGUID))
		{
			surfaceThumbnailRequest.ThumbnailType = SurfaceThumbnailType.Ceiling;
		}
		else if (surfaces.IsSurfaceRoof(surfaceByGUID))
		{
			surfaceThumbnailRequest.ThumbnailType = SurfaceThumbnailType.Roof;
		}
		else
		{
			surfaceThumbnailRequest.ThumbnailType = SurfaceThumbnailType.None;
		}
		return surfaceThumbnailRequest;
	}

	public SurfaceThumbnailRequest CreateGenericRequest(ulong surfaceGUID, Color color, SurfaceThumbnailRequest.ThumbnailCreated onThumbnailCreated = null)
	{
		SurfaceThumbnailRequest surfaceThumbnailRequest = CreateRequest(surfaceGUID, removePending: true);
		surfaceThumbnailRequest.SurfaceGUID = surfaceGUID;
		surfaceThumbnailRequest.Colors = new Color[4] { color, color, color, color };
		surfaceThumbnailRequest.OnThumbnailCreated += onThumbnailCreated;
		surfaceThumbnailRequest.WriteThumbnailFile = false;
		surfaceThumbnailRequest.ThumbnailType = SurfaceThumbnailType.Surface;
		return surfaceThumbnailRequest;
	}

	protected override void UpdateRequest(SurfaceThumbnailRequest request)
	{
		if (request.IsCancelled)
		{
			request.CurrentPhase = SurfaceThumbnailCreationPhase.Finalize;
		}
		else if (request.CurrentPhase == SurfaceThumbnailCreationPhase.Setup)
		{
			Floor.SetActive(value: true);
			WallLeft.SetActive(value: true);
			WallRight.SetActive(value: true);
			Ceiling.SetActive(value: true);
			BuildModeThumbnails buildModeThumbnails = Settings.Get<BuildModeThumbnails>();
			ulong surfaceGUID = request.SurfaceGUID;
			ThumbnailCamera.orthographic = true;
			SurfaceThumbnailSettings surfaceThumbnailSettings = null;
			switch (request.ThumbnailType)
			{
			case SurfaceThumbnailType.Floor:
			case SurfaceThumbnailType.Roof:
				surfaceThumbnailSettings = buildModeThumbnails.FloorThumbnailSettings;
				break;
			case SurfaceThumbnailType.Wall:
			case SurfaceThumbnailType.Surface:
				surfaceThumbnailSettings = buildModeThumbnails.WallThumbnailSettings;
				break;
			case SurfaceThumbnailType.Ceiling:
				surfaceThumbnailSettings = buildModeThumbnails.CeilingThumbnailSettings;
				break;
			}
			if (surfaceThumbnailSettings != null)
			{
				DirectionalLight.transform.localEulerAngles = surfaceThumbnailSettings.DirectionalLightAngle;
				DirectionalLight.color = buildModeThumbnails.DirectionalLightColor;
				DirectionalLight.intensity = surfaceThumbnailSettings.DirectionalLightIntensity;
				ThumbnailCamera.orthographicSize = surfaceThumbnailSettings.OrthographicSize;
				ThumbnailCamera.transform.localPosition = surfaceThumbnailSettings.CameraPosition;
				ThumbnailCamera.transform.LookAt(surfaceThumbnailSettings.LookAt);
				ThumbnailCamera.transform.localEulerAngles = surfaceThumbnailSettings.CameraAngle;
			}
			Surface surfaceByGUID = Settings.Get<Surfaces>().GetSurfaceByGUID(surfaceGUID);
			ZoneDefinition zoneDefinition = ZoneDefinition.OneZoneNew;
			if (surfaceByGUID.ColorZoneMap != 0L)
			{
				zoneDefinition = ZoneDefinition.ColorZoneMapNew;
			}
			MaterialBuilder materialBuilder = MaterialBuilder.Init().WithColorZoneDefinition(zoneDefinition).WithSurfaces(new List<ulong> { surfaceGUID, surfaceGUID, surfaceGUID, surfaceGUID });
			if (request.Colors != null)
			{
				materialBuilder.WithColors(request.Colors);
			}
			else if (surfaceByGUID.DefaultSwatch != 0L)
			{
				materialBuilder.WithColors(SwatchManager.SwatchSettings.GetSwatchByGUID(surfaceByGUID.DefaultSwatch).GetColors());
			}
			else
			{
				materialBuilder.WithColors(SwatchManager.Instance.GetFirstDefaultSwatchForGroup(surfaceByGUID.DefaultSwatchGroup).GetColors());
			}
			BuildModeThumbnails buildModeThumbnails2 = Settings.Get<BuildModeThumbnails>();
			request.ThumbnailSize = new int2(buildModeThumbnails2.ThumbnailWidth, buildModeThumbnails2.ThumbnailHeight);
			switch (request.ThumbnailType)
			{
			case SurfaceThumbnailType.Floor:
			case SurfaceThumbnailType.Roof:
				materialBuilder.IsFloor();
				MeshRendererWallLeft.material = _defaultWallMaterial;
				MeshRendererWallRight.material = _defaultWallMaterial;
				materialBuilder.WithTilingScaling(new Vector2(10f, 10f));
				if (surfaceByGUID.ColorZoneMap != 0L)
				{
					materialBuilder.WithColorZoneMap(surfaceByGUID.ColorZoneMap, Vector2.Scale(surfaceByGUID.ColorZoneMapTiling, new Vector2(10f, 10f)));
				}
				MeshRendererFloor.material = materialBuilder.BuildNew();
				break;
			case SurfaceThumbnailType.Wall:
			{
				materialBuilder.IsWall();
				Vector2 vector = new Vector2(5f, 2f);
				if (surfaceByGUID.ColorZoneMap != 0L)
				{
					materialBuilder.WithColorZoneMap(surfaceByGUID.ColorZoneMap, Vector2.Scale(surfaceByGUID.ColorZoneMapTiling, vector));
				}
				materialBuilder.WithNineSlice(new Vector4(surfaceByGUID.LeftBorder, surfaceByGUID.RightBorder, surfaceByGUID.BottomBorder, surfaceByGUID.TopBorder));
				MeshRendererWallLeft.material = materialBuilder.WithWallSize(Vector2.one).WithTilingScaling(vector).TilesInCenter(!surfaceByGUID.WallYStretching)
					.BuildNew();
				MeshRendererFloor.material = _defaultFloorMaterial;
				break;
			}
			case SurfaceThumbnailType.Ceiling:
				MeshRendererWallLeft.material = _defaultWallMaterial;
				MeshRendererWallRight.material = _defaultWallMaterial;
				materialBuilder.WithTilingScaling(new Vector2(10f, 10f));
				MeshRendererCeiling.material = materialBuilder.BuildNew();
				break;
			case SurfaceThumbnailType.Surface:
			{
				materialBuilder.IsWall();
				Vector2 vector = new Vector2(5f, 2f);
				if (surfaceByGUID.ColorZoneMap != 0L)
				{
					materialBuilder.WithColorZoneMap(surfaceByGUID.ColorZoneMap, Vector2.Scale(surfaceByGUID.ColorZoneMapTiling, vector));
				}
				materialBuilder.WithNineSlice(new Vector4(surfaceByGUID.LeftBorder, surfaceByGUID.RightBorder, surfaceByGUID.BottomBorder, surfaceByGUID.TopBorder));
				MeshRendererWallLeft.material = materialBuilder.WithWallSize(Vector2.one).WithTilingScaling(vector).TilesInCenter(!surfaceByGUID.WallYStretching)
					.BuildNew();
				request.ThumbnailSize = new int2(buildModeThumbnails2.SurfaceThumbnailWidth, buildModeThumbnails2.SurfaceThumbnailHeight);
				ThumbnailCamera.orthographicSize = 0.25f;
				break;
			}
			}
			request.CurrentPhase = SurfaceThumbnailCreationPhase.CaptureThumbnailScreenshot;
		}
		else if (request.CurrentPhase == SurfaceThumbnailCreationPhase.CaptureThumbnailScreenshot)
		{
			if (!request.IsCancelled)
			{
				LightManager.Instance.ToggleSkybox(isOn: false);
				PostProcessingManager.Instance.AddFilter(Settings.Get<PostProcessingPresets>().ThumbnailPostProcessing, isOnlyFilter: true);
				DirectionalLight.enabled = true;
				CaptureSurfaceThumbnail(request);
				PostProcessingManager.Instance.AddFilter(Settings.Get<Accessibility>().DefaultPostProcessingPreset, isOnlyFilter: true);
				DirectionalLight.enabled = false;
				LightManager.Instance.ToggleSkybox(isOn: true);
				request.CurrentPhase = SurfaceThumbnailCreationPhase.Finalize;
				Floor.SetActive(value: false);
				WallLeft.SetActive(value: false);
				WallRight.SetActive(value: false);
				Ceiling.SetActive(value: false);
			}
		}
		else
		{
			_ = request.CurrentPhase;
			_ = 2;
		}
	}

	private void CaptureSurfaceThumbnail(SurfaceThumbnailRequest request)
	{
		RenderTexture renderTexture = new RenderTexture(request.ThumbnailSize.x, request.ThumbnailSize.y, 24);
		ThumbnailCamera.targetTexture = renderTexture;
		ThumbnailCamera.Render();
		Texture2D texture2D = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.ARGB32, mipChain: false);
		RenderTexture.active = renderTexture;
		texture2D.ReadPixels(new Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0);
		texture2D.Apply();
		Object.Destroy(renderTexture);
		request.ThumbnailTexture = texture2D;
		if (request.WriteThumbnailFile)
		{
			ThumbnailManager.Instance.SavePNG(request.ThumbnailTexture, ThumbnailManager.GetFilePath(request.SurfaceGUID), "_GeneratedThumbnails/Surfaces/");
		}
		request.OnThumbnailCreatedCallback();
	}

	protected override bool IsCompleted(SurfaceThumbnailRequest request)
	{
		return request.CurrentPhase == SurfaceThumbnailCreationPhase.Finalize;
	}
}
