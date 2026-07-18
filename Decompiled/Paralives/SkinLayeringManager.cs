using System.Collections.Generic;
using UnityEngine;

public class SkinLayeringManager : MonoBehaviour
{
	public Camera RenderCamera;

	public SkinLayerPlane SkinPlaneModel;

	public RenderTexture RenderTexture;

	private int _totalRenderCount;

	private List<SkinData> _skinToRender = new List<SkinData>();

	private List<SkinRenderResult> _skinRenderResults = new List<SkinRenderResult>();

	private List<SkinLayerPlane> _pooledSkinLayerPlane = new List<SkinLayerPlane>();

	public static SkinLayeringManager Instance { get; set; }

	private void Awake()
	{
		Instance = this;
	}

	public int RequestSkinRender(SkinLayer[] skinLayers)
	{
		int num = ++_totalRenderCount;
		_skinToRender.Add(new SkinData
		{
			RenderID = num,
			Layers = skinLayers
		});
		return num;
	}

	public Texture GetSkinRenderResult(int id)
	{
		for (int i = 0; i < _skinRenderResults.Count; i++)
		{
			SkinRenderResult skinRenderResult = _skinRenderResults[i];
			if (skinRenderResult.ID == id)
			{
				_skinRenderResults.RemoveAt(i);
				return skinRenderResult.Texture;
			}
		}
		return null;
	}

	public bool IsSkinRenderReady(int id)
	{
		for (int i = 0; i < _skinRenderResults.Count; i++)
		{
			if (_skinRenderResults[i].ID == id)
			{
				return true;
			}
		}
		return false;
	}

	private void Update()
	{
		if (_skinToRender.Count > 0)
		{
			SkinData skinData = _skinToRender[0];
			_skinToRender.RemoveAt(0);
			RenderSkin(skinData);
		}
	}

	private void RenderSkin(SkinData skinData)
	{
		int stopwatchIndex = StopwatchManager.Start(StopwatchSubject.CharacterSkinLayeringRequest);
		for (int i = 0; i < skinData.Layers.Length; i++)
		{
			if (i >= _pooledSkinLayerPlane.Count)
			{
				SkinLayerPlane item = Object.Instantiate(SkinPlaneModel, SkinPlaneModel.transform.parent);
				_pooledSkinLayerPlane.Add(item);
			}
			SkinLayerPlane skinLayerPlane = _pooledSkinLayerPlane[i];
			skinLayerPlane.gameObject.SetActive(value: true);
			skinLayerPlane.Init(skinData.Layers[i]);
		}
		for (int j = skinData.Layers.Length; j < _pooledSkinLayerPlane.Count; j++)
		{
			_pooledSkinLayerPlane[j].gameObject.SetActive(value: false);
		}
		RenderCamera.Render();
		Texture2D texture2D = new Texture2D(RenderTexture.width, RenderTexture.height, TextureFormat.RGBA64, RenderTexture.mipmapCount, linear: true);
		Graphics.CopyTexture(RenderTexture, texture2D);
		SkinRenderResult item2 = new SkinRenderResult
		{
			ID = skinData.RenderID,
			Texture = texture2D
		};
		_skinRenderResults.Add(item2);
		StopwatchManager.Stop(stopwatchIndex);
	}
}
