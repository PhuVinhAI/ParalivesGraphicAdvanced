using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public class SuperRaycast
{
	public enum DataToReturn
	{
		Texcoord0,
		Texcoord1,
		VertexColor,
		RENDERER_ID
	}

	private struct R_Data
	{
		public int layer;

		public Vector3 from;

		public Vector3 to;

		public Material[] materials;
	}

	public static bool USE_BUMPMAP = true;

	public static bool USE_HEIGHTMAP = false;

	public static float HEIGHTMAP_SCALE = 0.1f;

	private static Material _superRaycastMaterial;

	private static Material mat;

	private static RenderTexture renderTexture;

	private static RenderTexture renderTexture2;

	private static Texture2D texture2D;

	private static GameObject cameraObject;

	private static Camera camera;

	private static Color32 color;

	private static List<Material> matPool;

	private static List<Color32> colors;

	private static bool cached = false;

	private static int sp_BumpMap = 0;

	private static int sp_BumpScale = 0;

	private static int sp_UseBumpMap = 0;

	private static int sp_Return = 0;

	private static int sp_Color = 0;

	private static int sp_MainTex = 0;

	private static int sp_MainTex_ST = 0;

	private static int sp_Position = 0;

	private static int sp_Scale = 0;

	private static int sp_UseHeightMap = 0;

	private static int sp_ParallaxMap = 0;

	private static readonly float pullBack = 0.01f;

	private static Material superRaycastMaterial
	{
		get
		{
			if (!(_superRaycastMaterial != null))
			{
				return _superRaycastMaterial = new Material(Resources.Load<Material>("Super Raycast"));
			}
			return _superRaycastMaterial;
		}
	}

	private static void CacheShaderIDs()
	{
		if (cached)
		{
			return;
		}
		cached = true;
		BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.NonPublic;
		FieldInfo[] fields = typeof(SuperRaycast).GetFields(bindingAttr);
		for (int i = 0; i < fields.Length; i++)
		{
			string name = fields[i].Name;
			if (name.StartsWith("sp"))
			{
				int num = Shader.PropertyToID(name.Replace("sp", ""));
				fields[i].SetValue(null, num);
			}
		}
	}

	private static void SetupCamera(Ray ray)
	{
		if (camera == null || cameraObject == null)
		{
			cameraObject = GameObject.Find("SuperRaycast Camera");
			if (cameraObject == null)
			{
				cameraObject = new GameObject("SuperRaycast Camera");
				cameraObject.hideFlags = HideFlags.HideAndDontSave;
				camera = cameraObject.AddComponent<Camera>();
				camera.useOcclusionCulling = false;
				camera.clearFlags = CameraClearFlags.Color;
				camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
				camera.cullingMask = int.MinValue;
				camera.fieldOfView = 1f;
				camera.orthographic = true;
				camera.orthographicSize = 0.0001f;
				camera.nearClipPlane = 0f;
				camera.farClipPlane = 1000f;
				camera.allowMSAA = false;
			}
			else
			{
				camera = cameraObject.GetComponent<Camera>();
			}
		}
		else
		{
			camera = cameraObject.GetComponent<Camera>();
		}
		camera.enabled = true;
		camera.transform.position = ray.origin - ray.direction * pullBack;
		camera.transform.forward = ray.direction;
	}

	private static void CopyMaterialData(Material from, Material to)
	{
		if (from.HasProperty(sp_MainTex))
		{
			to.mainTexture = from.mainTexture;
			to.SetVector(sp_MainTex_ST, from.GetVector(sp_MainTex_ST));
		}
		else
		{
			to.mainTexture = null;
			to.SetVector(sp_MainTex_ST, new Vector4(1f, 1f, 0f, 0f));
		}
		if (USE_BUMPMAP && from.HasProperty(sp_BumpMap))
		{
			Texture texture = from.GetTexture(sp_BumpMap);
			if (texture != null)
			{
				to.SetTexture(sp_BumpMap, texture);
				to.SetInt(sp_UseBumpMap, 1);
				if (from.HasProperty(sp_BumpScale))
				{
					to.SetFloat(sp_BumpScale, from.GetFloat(sp_BumpScale));
				}
				else
				{
					to.SetFloat(sp_BumpScale, 1f);
				}
			}
			else
			{
				to.SetInt(sp_UseBumpMap, 0);
			}
		}
		else
		{
			to.SetInt(sp_UseBumpMap, 0);
		}
		if (USE_HEIGHTMAP && from.HasProperty(sp_ParallaxMap))
		{
			Texture texture2 = from.GetTexture(sp_ParallaxMap);
			if (texture2 != null)
			{
				to.SetTexture(sp_ParallaxMap, texture2);
				to.SetInt(sp_UseHeightMap, 1);
			}
			else
			{
				to.SetInt(sp_UseHeightMap, 0);
			}
		}
		else
		{
			to.SetInt(sp_UseHeightMap, 0);
		}
	}

	private static RenderTexture GetRenderTexture()
	{
		if (renderTexture == null)
		{
			renderTexture = new RenderTexture(2, 2, 24, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
			renderTexture.enableRandomWrite = true;
			renderTexture.Create();
			renderTexture.filterMode = FilterMode.Point;
			renderTexture.wrapMode = TextureWrapMode.Clamp;
		}
		return renderTexture;
	}

	private static Texture2D GetTexture()
	{
		if (texture2D == null)
		{
			texture2D = new Texture2D(2, 2, TextureFormat.ARGB32, mipChain: false);
			texture2D.filterMode = FilterMode.Point;
			texture2D.wrapMode = TextureWrapMode.Clamp;
		}
		return texture2D;
	}

	private static Color[] ReadTexture_OPENGL()
	{
		Graphics.SetRenderTarget(GetRenderTexture());
		Texture2D texture = GetTexture();
		texture.ReadPixels(new Rect(0f, 0f, 2f, 2f), 0, 0);
		texture.Apply();
		Graphics.SetRenderTarget(null);
		return texture.GetPixels();
	}

	private static Color32[] ReadTexture()
	{
		Graphics.SetRenderTarget(GetRenderTexture());
		if (renderTexture2 == null)
		{
			renderTexture2 = new RenderTexture(2, 2, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
			renderTexture2.filterMode = FilterMode.Point;
			renderTexture2.wrapMode = TextureWrapMode.Clamp;
		}
		Graphics.Blit(null, renderTexture2);
		Graphics.SetRenderTarget(renderTexture2);
		Texture2D texture = GetTexture();
		texture.ReadPixels(new Rect(0f, 0f, 2f, 2f), 0, 0);
		texture.Apply();
		Graphics.SetRenderTarget(null);
		return texture.GetPixels32();
	}

	private static Color C32toC(Color32 c)
	{
		return new Color((float)(int)c.r / 255f, (float)(int)c.g / 255f, (float)(int)c.b / 255f, (float)(int)c.a / 255f);
	}

	internal static bool ReadWasHit(Vector3 from, Vector3 to, out RaycastHitRenderer hit)
	{
		Color32[] array = ReadTexture();
		Color[] array2 = new Color[4]
		{
			C32toC(array[0]),
			C32toC(array[1]),
			C32toC(array[2]),
			C32toC(array[3])
		};
		hit = default(RaycastHitRenderer);
		hit.from = from;
		hit.to = to;
		Color color = array2[0];
		hit.normal = new Vector3(color.r * 2f - 1f, color.g * 2f - 1f, color.b * 2f - 1f);
		hit.time = DecodeFloatRGBA(array2[1]);
		hit.point = Vector3.Lerp(from, to, hit.time - pullBack);
		color = array2[2];
		hit.uv = new Vector2(color.r, color.g);
		if (USE_HEIGHTMAP)
		{
			hit.height = color.b * 2f - 1f;
			hit.point += hit.normal * hit.height * HEIGHTMAP_SCALE;
		}
		else
		{
			hit.height = 0f;
		}
		hit.data = array2[3];
		return hit.hit = color.a != 0f;
	}

	private static float DecodeFloatRGBA(Color enc)
	{
		return Vector4.Dot(b: new Vector4(1f, 0.003921569f, 1.53787E-05f, 6.2273724E-09f), a: enc);
	}

	internal static void DrawRenderer(Vector3 from, Vector3 to, Renderer r, DataToReturn dataToReturn = DataToReturn.Texcoord1, Texture texture = null)
	{
		SetupCamera(new Ray(from, to - from));
		CacheShaderIDs();
		int layer = r.gameObject.layer;
		Material[] sharedMaterials = r.sharedMaterials;
		Material material = superRaycastMaterial;
		if (r.sharedMaterial != null)
		{
			CopyMaterialData(r.sharedMaterial, material);
		}
		material.SetInt(sp_Return, (int)dataToReturn);
		material.SetVector(sp_Position, from);
		material.SetFloat(sp_Scale, Vector3.Distance(from, to));
		Material[] array = new Material[sharedMaterials.Length];
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			array[i] = material;
		}
		r.sharedMaterials = array;
		camera.targetTexture = GetRenderTexture();
		r.gameObject.layer = 31;
		camera.Render();
		r.gameObject.layer = layer;
		r.sharedMaterials = sharedMaterials;
		camera.targetTexture = null;
		camera.enabled = false;
	}

	private static Vector3 GetBoundsP1(Bounds bounds, Ray ray)
	{
		if (bounds.Contains(ray.origin))
		{
			return ray.origin;
		}
		if (bounds.IntersectRay(ray, out var distance))
		{
			return ray.origin + ray.direction * distance;
		}
		return Vector3.zero;
	}

	private static Vector3 GetBoundsP2(Bounds bounds, Ray ray, Vector3 firstPoint)
	{
		Ray ray2 = new Ray(firstPoint + ray.direction * 100f, -ray.direction);
		bounds.IntersectRay(ray2, out var distance);
		return ray2.origin + ray2.direction * distance;
	}

	private static Color32 GetRHColor()
	{
		Color32 result = color;
		color.r += 20;
		if (color.r >= 240)
		{
			color.r = 0;
			color.g += 20;
			if (color.g >= 240)
			{
				color.g = 0;
				color.b += 20;
				if (color.b >= 240)
				{
					color.b = 0;
					color.a += 20;
				}
			}
		}
		return result;
	}

	private static Material GetMatFromPool(int index)
	{
		Material material = null;
		if (matPool == null || matPool.Count == index)
		{
			if (matPool == null)
			{
				color = new Color32(0, 0, 0, 20);
				matPool = new List<Material>();
				colors = new List<Color32>();
			}
			colors.Add(GetRHColor());
			material = UnityEngine.Object.Instantiate(superRaycastMaterial);
			matPool.Add(material);
			return material;
		}
		material = matPool[index];
		material.SetInt(sp_Return, 3);
		material.SetColor(sp_Color, colors[index]);
		return material;
	}

	public static bool Raycast(Ray ray, out RaycastHitRenderer hitInfo, float maxDistance = float.MaxValue)
	{
		Renderer[] renderers = GetRenderers();
		if (renderers.Length != 0)
		{
			return Raycast(ray, renderers, out hitInfo, maxDistance);
		}
		hitInfo = default(RaycastHitRenderer);
		return false;
	}

	public static bool Raycast(Ray ray, out RaycastHitRenderer hitInfo, float maxDistance, LayerMask layer)
	{
		Renderer[] renderers = GetRenderers(layer);
		if (renderers.Length != 0)
		{
			return Raycast(ray, renderers, out hitInfo, maxDistance);
		}
		hitInfo = default(RaycastHitRenderer);
		return false;
	}

	public static bool Raycast(Ray ray, GameObject gameObject, out RaycastHitRenderer hitInfo)
	{
		Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>();
		return Raycast(ray, componentsInChildren, out hitInfo);
	}

	public static bool Raycast(Ray ray, Renderer[] renderers, out RaycastHitRenderer hitInfo, float maxDistance = float.MaxValue)
	{
		if (renderers == null || renderers.Length == 0)
		{
			hitInfo = default(RaycastHitRenderer);
			return false;
		}
		renderers = GetIntersecting(ray, renderers, maxDistance);
		if (renderers.Length == 0)
		{
			hitInfo = default(RaycastHitRenderer);
			return false;
		}
		if (renderers.Length == 1)
		{
			if (Raycast(ray, renderers[0], out hitInfo))
			{
				return Vector3.Distance(ray.origin, hitInfo.point) <= maxDistance;
			}
			return false;
		}
		if (renderers.Length > 10000)
		{
			Debug.Log("There are more than 10,000 renderers. Only the first 10,000 will be used.");
		}
		int num = Mathf.Min(renderers.Length, 10000);
		Vector3 origin = ray.origin;
		Vector3 to = ray.origin + ray.direction * maxDistance;
		SetupCamera(ray);
		CacheShaderIDs();
		R_Data[] array = new R_Data[num];
		camera.targetTexture = GetRenderTexture();
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < num; i++)
		{
			Renderer renderer = renderers[i];
			if (renderer == null)
			{
				continue;
			}
			Vector3 boundsP = GetBoundsP1(renderer.bounds, ray);
			Vector3 boundsP2 = GetBoundsP2(renderer.bounds, ray, boundsP);
			array[i] = new R_Data
			{
				layer = renderer.gameObject.layer,
				materials = renderer.sharedMaterials,
				from = boundsP,
				to = boundsP2
			};
			num2++;
			Material matFromPool = GetMatFromPool(num3++);
			if (renderer.sharedMaterial != null)
			{
				CopyMaterialData(renderer.sharedMaterial, matFromPool);
				R_Data r_Data = array[i];
				float value = Vector3.Distance(r_Data.from, r_Data.to);
				matFromPool.SetVector(sp_Position, r_Data.from);
				matFromPool.SetFloat(sp_Scale, value);
			}
			if (renderer.sharedMaterials.Length == 1)
			{
				renderer.sharedMaterial = matFromPool;
			}
			else
			{
				Material[] array2 = new Material[renderer.sharedMaterials.Length];
				for (int j = 0; j < renderer.sharedMaterials.Length; j++)
				{
					array2[j] = matFromPool;
				}
				renderer.sharedMaterials = array2;
			}
			renderer.gameObject.layer = 31;
		}
		camera.Render();
		camera.targetTexture = null;
		camera.enabled = false;
		ReadWasHit(origin, to, out hitInfo);
		Color32 data = hitInfo.data;
		hitInfo.renderer = null;
		data = new Color32((byte)(20 * (int)Math.Floor((double)(int)data.r / 20.0)), (byte)(20 * (int)Math.Floor((double)(int)data.g / 20.0)), (byte)(20 * (int)Math.Floor((double)(int)data.b / 20.0)), (byte)(20 * (int)Math.Floor((double)(int)data.a / 20.0)));
		for (int k = 0; k < num; k++)
		{
			Renderer renderer2 = renderers[k];
			if (!(renderer2 == null))
			{
				R_Data r_Data2 = array[k];
				if (CompareColors(colors[k], data))
				{
					hitInfo.renderer = renderer2;
					hitInfo.point = Vector3.Lerp(r_Data2.from, r_Data2.to, hitInfo.time);
				}
				renderer2.gameObject.layer = r_Data2.layer;
				renderer2.sharedMaterials = r_Data2.materials;
			}
		}
		float num4 = Vector3.Distance(ray.origin, hitInfo.point);
		if (hitInfo.renderer != null)
		{
			return num4 <= maxDistance;
		}
		return false;
	}

	private static bool CompareColors(Color32 c1, Color32 c2)
	{
		if (c1.r == c2.r && c1.g == c2.g && c1.b == c2.b)
		{
			return c1.a == c2.a;
		}
		return false;
	}

	public static Renderer[] GetIntersecting(Ray ray, Renderer[] renderers, float maxDistance = float.MaxValue)
	{
		if (renderers == null || renderers.Length == 0)
		{
			return renderers;
		}
		List<Renderer> list = new List<Renderer>();
		for (int i = 0; i < renderers.Length; i++)
		{
			if (!(renderers[i] == null))
			{
				float distance = 0f;
				if (renderers[i].bounds.IntersectRay(ray, out distance) && distance <= maxDistance)
				{
					list.Add(renderers[i]);
				}
			}
		}
		return list.ToArray();
	}

	public static Renderer[] GetRenderers()
	{
		return UnityEngine.Object.FindObjectsOfType<Renderer>();
	}

	public static Renderer[] GetRenderers(LayerMask layer)
	{
		return (from x in UnityEngine.Object.FindObjectsOfType<Renderer>()
			where (int)layer == ((int)layer | (1 << x.gameObject.layer))
			select x).ToArray();
	}

	public static bool Raycast(Ray ray, Renderer renderer, out RaycastHitRenderer hitInfo, DataToReturn dataToReturn = DataToReturn.Texcoord1, Texture texture = null)
	{
		if (renderer == null)
		{
			hitInfo = default(RaycastHitRenderer);
			return false;
		}
		Vector3 boundsP = GetBoundsP1(renderer.bounds, ray);
		if (boundsP != Vector3.zero)
		{
			Vector3 boundsP2 = GetBoundsP2(renderer.bounds, ray, boundsP);
			return LineTest(renderer, boundsP, boundsP2, out hitInfo, dataToReturn, texture);
		}
		hitInfo = default(RaycastHitRenderer);
		return false;
	}

	public static bool LineTest(Renderer renderer, Vector3 from, Vector3 to, out RaycastHitRenderer hitInfo, DataToReturn dataToReturn = DataToReturn.Texcoord1, Texture texture = null)
	{
		if (renderer == null)
		{
			hitInfo = default(RaycastHitRenderer);
			return false;
		}
		DrawRenderer(from, to, renderer, dataToReturn, texture);
		bool result = ReadWasHit(from, to, out hitInfo);
		hitInfo.renderer = renderer;
		return result;
	}

	public static void CleanUp()
	{
		if (mat != null)
		{
			UnityEngine.Object.DestroyImmediate(mat);
		}
		if (renderTexture != null)
		{
			UnityEngine.Object.DestroyImmediate(renderTexture);
		}
		if (renderTexture2 != null)
		{
			UnityEngine.Object.DestroyImmediate(renderTexture2);
		}
		if (texture2D != null)
		{
			UnityEngine.Object.DestroyImmediate(texture2D);
		}
		if (cameraObject != null)
		{
			UnityEngine.Object.DestroyImmediate(cameraObject);
		}
		mat = null;
		renderTexture = null;
		renderTexture2 = null;
		texture2D = null;
		cameraObject = null;
		if (matPool != null)
		{
			foreach (Material item in matPool)
			{
				UnityEngine.Object.DestroyImmediate(item);
			}
			matPool = null;
		}
		if (colors != null)
		{
			colors.Clear();
			colors = null;
		}
	}
}
