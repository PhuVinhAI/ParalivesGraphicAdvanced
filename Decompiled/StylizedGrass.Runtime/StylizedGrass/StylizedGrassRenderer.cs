using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace StylizedGrass;

[ExecuteInEditMode]
[AddComponentMenu("Stylized Grass/Stylized Grass Renderer")]
public class StylizedGrassRenderer : MonoBehaviour
{
	public static StylizedGrassRenderer Instance;

	public ScriptableRendererData bendRenderer;

	public const int TexelsPerMeter = 16;

	public bool debug;

	[Tooltip("When not in play-mode, the renderer will follow the scene-view camera position.")]
	public bool followSceneCamera;

	[Tooltip("Controls how large the render area is. Small is better, since a large area thins out the rendering resolution")]
	[Range(8f, 512f)]
	public float renderExtends = 32f;

	[Tooltip("The renderer will follow this Transform's position. Ideally set to the player's transform.")]
	public Transform followTarget;

	public RenderTexture vectorRT;

	public Camera renderCam;

	[Tooltip("When enabled, the bend strength decreases smoothly at the edges of the render area. If disabled, benders crossing the edge will cause streaking lines of flat grass.\n\nBest enabled when using a small render area and a first-person perspective. For top-down games, using a large render area beyond the camera field of view also works.")]
	public bool maskEdges;

	public int resolution = 1024;

	private int m_resolution;

	private Vector4 uv;

	[Tooltip("When a color map is assigned, this will be set as the active color map.\n\nHaving the Color Map Renderer component present would not longer be required.")]
	public GrassColorMap colorMap;

	[Tooltip("When enabled the grass Ambient and Gust strength values are multiplied by the WindZone's Main value")]
	public bool listenToWindZone;

	public WindZone windZone;

	public static SortedDictionary<int, List<GrassBender>> GrassBenders = new SortedDictionary<int, List<GrassBender>>();

	private static List<GrassBender> BenderLayer;

	public static int benderCount;

	public Transform actualFollowTarget;

	public Vector3 targetPosition;

	public Bounds bounds;

	public static string VECTOR_MAP_PARAM = "_BendMap";

	public static string VECTOR_UV_PARAM = "_BendMapUV";

	public static string WIND_MAP_PARAM = "_WindMap";

	private static Color neutralVector = new Color(0.5f, 0f, 0.5f, 0f);

	public static void RegisterBender(GrassBender gb)
	{
		if (GrassBenders.ContainsKey(gb.sortingLayer))
		{
			GrassBenders.TryGetValue(gb.sortingLayer, out BenderLayer);
			if (!BenderLayer.Contains(gb))
			{
				BenderLayer.Add(gb);
				GrassBenders[gb.sortingLayer] = BenderLayer;
				benderCount++;
			}
		}
		else
		{
			BenderLayer = new List<GrassBender>();
			BenderLayer.Add(gb);
			GrassBenders.Add(gb.sortingLayer, BenderLayer);
			benderCount++;
		}
	}

	public static void UnRegisterBender(GrassBender gb)
	{
		if (GrassBenders.ContainsKey(gb.sortingLayer))
		{
			GrassBenders.TryGetValue(gb.sortingLayer, out BenderLayer);
			BenderLayer.Remove(gb);
			benderCount--;
			if (GrassBenders[gb.sortingLayer].Count == 0)
			{
				GrassBenders.Remove(gb.sortingLayer);
			}
		}
	}

	public void OnEnable()
	{
		Instance = this;
		Init();
		if ((bool)colorMap)
		{
			colorMap.SetActive();
		}
		else if (!GrassColorMapRenderer.Instance)
		{
			GrassColorMap.DisableGlobally();
		}
	}

	public void OnDisable()
	{
		Instance = null;
		uv.w = 0f;
		Shader.SetGlobalVector("_BendMapUV", uv);
		if ((bool)renderCam)
		{
			Object.DestroyImmediate(renderCam.gameObject);
			Object.DestroyImmediate(vectorRT);
			renderCam = null;
		}
		Shader.SetGlobalVector("_GlobalWindParams", new Vector4(0f, 0f, 0f, 0f));
	}

	public static void SetPosition(Vector3 position)
	{
		if (!Instance)
		{
			Debug.LogWarning("[Stylized Grass Renderer] Tried to set  follow target, but no instance is present");
		}
		else if ((bool)Instance.followTarget)
		{
			Debug.LogWarning("[Stylized Grass Renderer] Tried to set position, but it is following " + Instance.followTarget.name, Instance.followTarget);
		}
		else
		{
			Instance.transform.position = position;
		}
	}

	public static void SetFollowTarget(Transform transform)
	{
		if (!Instance)
		{
			Debug.LogWarning("[Stylized Grass Renderer] Tried to set follow target, but no instance is present");
		}
		else
		{
			Instance.followTarget = transform;
		}
	}

	public static void SetWindZone(WindZone windZone)
	{
		if (!Instance)
		{
			Debug.LogWarning("Tried to set Stylized Grass Renderer wind zone, but no instance is present");
		}
		else
		{
			Instance.windZone = windZone;
		}
	}

	private void Init()
	{
		m_resolution = resolution;
		CreateVectorMap();
		if (!followTarget)
		{
			GameObject gameObject = GameObject.FindGameObjectWithTag("MainCamera");
			if ((bool)gameObject)
			{
				actualFollowTarget = gameObject.transform;
			}
		}
	}

	private void Update()
	{
		actualFollowTarget = followTarget ?? base.transform;
		if ((bool)renderCam)
		{
			UpdateCamera();
		}
		else
		{
			renderCam = CreateCamera();
		}
		if ((bool)vectorRT && !maskEdges)
		{
			Shader.SetGlobalTexture(VECTOR_MAP_PARAM, vectorRT);
		}
		if (listenToWindZone)
		{
			if ((bool)windZone)
			{
				Shader.SetGlobalVector("_GlobalWindParams", new Vector4(windZone.windMain, 0f, 0f, 1f));
			}
		}
		else
		{
			Shader.SetGlobalVector("_GlobalWindParams", new Vector4(0f, 0f, 0f, 0f));
		}
		Shader.SetGlobalVector(VECTOR_UV_PARAM, uv);
		Shader.SetGlobalVector("_BendRenderParams", new Vector4(base.transform.position.y, renderExtends, 0f, 0f));
	}

	private Camera CreateCamera()
	{
		Camera camera = new GameObject().AddComponent<Camera>();
		camera.gameObject.name = "GrassBendCamera " + GetInstanceID();
		camera.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
		camera.gameObject.hideFlags = HideFlags.HideAndDontSave;
		if ((bool)actualFollowTarget)
		{
			camera.gameObject.transform.position = new Vector3(actualFollowTarget.transform.position.x, actualFollowTarget.transform.position.y + renderExtends, actualFollowTarget.transform.position.z);
		}
		camera.orthographic = true;
		camera.depth = -100f;
		camera.allowHDR = false;
		camera.allowMSAA = false;
		camera.clearFlags = CameraClearFlags.Color;
		camera.cullingMask = 0;
		camera.backgroundColor = neutralVector;
		camera.useOcclusionCulling = false;
		camera.allowHDR = true;
		camera.allowMSAA = false;
		camera.forceIntoRenderTexture = true;
		UniversalAdditionalCameraData universalAdditionalCameraData = camera.gameObject.AddComponent<UniversalAdditionalCameraData>();
		universalAdditionalCameraData.renderShadows = false;
		universalAdditionalCameraData.renderPostProcessing = false;
		universalAdditionalCameraData.antialiasing = AntialiasingMode.None;
		universalAdditionalCameraData.requiresColorOption = CameraOverrideOption.Off;
		universalAdditionalCameraData.requiresDepthOption = CameraOverrideOption.Off;
		universalAdditionalCameraData.requiresColorTexture = false;
		universalAdditionalCameraData.requiresDepthTexture = false;
		if ((bool)UniversalRenderPipeline.asset)
		{
			PipelineUtilities.AssignRendererToCamera(universalAdditionalCameraData, bendRenderer);
		}
		else
		{
			Debug.LogError("[StylizedGrassRenderer] No Universal Render Pipeline is currently active.");
		}
		return camera;
	}

	public static int CalculateResolution(float size)
	{
		return Mathf.Clamp(Mathf.NextPowerOfTwo(Mathf.RoundToInt(size * 16f)), 256, 2048);
	}

	private void CreateVectorMap()
	{
		if (vectorRT != null)
		{
			if ((bool)renderCam)
			{
				renderCam.targetTexture = null;
			}
			Object.DestroyImmediate(vectorRT);
		}
		vectorRT = new RenderTexture(new RenderTextureDescriptor
		{
			width = resolution,
			height = resolution,
			depthBufferBits = 0,
			graphicsFormat = GraphicsFormat.R16G16B16A16_SFloat,
			enableRandomWrite = false,
			autoGenerateMips = false,
			useMipMap = false,
			volumeDepth = 1,
			msaaSamples = 1,
			dimension = TextureDimension.Tex2D,
			sRGB = false,
			vrUsage = VRTextureUsage.None,
			bindMS = false,
			memoryless = RenderTextureMemoryless.None,
			shadowSamplingMode = ShadowSamplingMode.None
		})
		{
			useMipMap = false,
			filterMode = FilterMode.Bilinear,
			wrapMode = TextureWrapMode.Clamp,
			anisoLevel = 0,
			name = "BendMap" + GetInstanceID(),
			isPowerOfTwo = true,
			hideFlags = HideFlags.DontSave
		};
	}

	private void UpdateCamera()
	{
		if ((bool)renderCam)
		{
			renderCam.targetTexture = vectorRT;
			renderCam.orthographicSize = renderExtends;
			renderCam.farClipPlane = renderExtends * 2f;
			if ((bool)actualFollowTarget)
			{
				targetPosition = SnapToGrid(actualFollowTarget.transform.position, renderExtends * 2f / (float)resolution);
				targetPosition.y += renderExtends;
				renderCam.transform.position = targetPosition;
			}
			else
			{
				targetPosition = base.transform.position;
				targetPosition.y += renderExtends;
				renderCam.transform.position = targetPosition;
			}
			bounds = new Bounds(new Vector3(renderCam.transform.position.x, renderCam.transform.position.y - renderExtends, renderCam.transform.position.z), Vector3.one * renderExtends * 2f);
			if (m_resolution != resolution)
			{
				CreateVectorMap();
			}
			m_resolution = resolution;
			uv.x = 1f - renderCam.transform.position.x - 1f + renderExtends;
			uv.y = 1f - renderCam.transform.position.z - 1f + renderExtends;
			uv.z = renderExtends * 2f;
			uv.w = 1f;
		}
	}

	private static Vector3 SnapToGrid(Vector3 pos, float cellSize)
	{
		return new Vector3(SnapToGrid(pos.x, cellSize), SnapToGrid(pos.y, cellSize), SnapToGrid(pos.z, cellSize));
	}

	private static float SnapToGrid(float pos, float cellSize)
	{
		return (float)Mathf.FloorToInt(pos / cellSize) * cellSize + cellSize * 0.5f;
	}
}
