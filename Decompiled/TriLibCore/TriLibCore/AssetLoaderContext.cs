using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using TriLibCore.General;
using TriLibCore.Interfaces;
using TriLibCore.Mappers;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore;

public class AssetLoaderContext : IAssetLoaderContext, IAwaitable
{
	public AssetLoaderOptions Options;

	public ReaderBase Reader;

	public string Filename;

	public string FileExtension;

	public Stream Stream;

	public string BasePath;

	public GameObject RootGameObject;

	public IRootModel RootModel;

	public readonly Dictionary<IModel, GameObject> GameObjects = new Dictionary<IModel, GameObject>();

	public readonly Dictionary<GameObject, IModel> Models = new Dictionary<GameObject, IModel>();

	public readonly Dictionary<GameObject, string> GameObjectPaths = new Dictionary<GameObject, string>();

	public readonly ConcurrentDictionary<IMaterial, List<MaterialRendererContext>> MaterialRenderers = new ConcurrentDictionary<IMaterial, List<MaterialRendererContext>>();

	public readonly ConcurrentDictionary<IMaterial, Material> LoadedMaterials = new ConcurrentDictionary<IMaterial, Material>();

	public readonly ConcurrentDictionary<IMaterial, Material> GeneratedMaterials = new ConcurrentDictionary<IMaterial, Material>();

	public readonly ConcurrentDictionary<ITexture, TextureLoadingContext> LoadedTextures = new ConcurrentDictionary<ITexture, TextureLoadingContext>();

	public readonly ConcurrentDictionary<ITexture, TextureDataContext> CreatedTextures = new ConcurrentDictionary<ITexture, TextureDataContext>();

	public readonly ConcurrentDictionary<CompoundTextureKey, TextureLoadingContext> TexturesWithContext = new ConcurrentDictionary<CompoundTextureKey, TextureLoadingContext>();

	public readonly ConcurrentDictionary<CompoundMaterialKey, TextureLoadingContext> MaterialTextures = new ConcurrentDictionary<CompoundMaterialKey, TextureLoadingContext>();

	public readonly ConcurrentDictionary<string, string> LoadedExternalData = new ConcurrentDictionary<string, string>();

	public readonly HashSet<Texture> UsedTextures = new HashSet<Texture>();

	public readonly List<UnityEngine.Object> Allocations = new List<UnityEngine.Object>();

	public bool Async = true;

	public Action<AssetLoaderContext> OnLoad;

	public Action<AssetLoaderContext> OnMaterialsLoad;

	public Action<AssetLoaderContext, float> OnProgress;

	public Action<IContextualizedError> OnError;

	public Action<IContextualizedError> HandleError;

	public object CustomData;

	public List<Task> Tasks = new List<Task>();

	public Task Task;

	public GameObject WrapperGameObject;

	public CancellationToken CancellationToken;

	public float LoadingProgress;

	public CancellationTokenSource CancellationTokenSource;

	public Action<AssetLoaderContext> OnPreLoad;

	internal int LoadingStep;

	internal int PreviousLoadingStep = -1;

	private List<IContextualizedAction> _actions;

	AssetLoaderContext IAssetLoaderContext.Context => this;

	public bool Completed { get; set; }

	public bool TryGetMaterialTexture(IMaterial material, TextureType textureType, out Texture loadedTexture)
	{
		if (MaterialTextures.TryGetValue(new CompoundMaterialKey(material, textureType), out var value))
		{
			loadedTexture = value.UnityTexture;
			return true;
		}
		loadedTexture = null;
		return false;
	}

	public bool TryGetTexture(ref TextureLoadingContext textureLoadingContext)
	{
		bool result;
		TextureDataContext value2;
		if (textureLoadingContext.Texture != null && TexturesWithContext.TryGetValue(new CompoundTextureKey(textureLoadingContext.Texture, textureLoadingContext.TextureType), out var value))
		{
			textureLoadingContext.Components = value.Components;
			textureLoadingContext.TextureProcessed = value.TextureProcessed;
			textureLoadingContext.TextureDataContext = value.TextureDataContext;
			textureLoadingContext.UnityTexture = value.UnityTexture;
			result = true;
		}
		else if (MaterialTextures.TryGetValue(new CompoundMaterialKey(textureLoadingContext.MaterialMapperContext.Material, textureLoadingContext.TextureType), out value))
		{
			textureLoadingContext = value;
			result = true;
		}
		else if (textureLoadingContext.Texture != null && CreatedTextures.TryGetValue(textureLoadingContext.Texture, out value2))
		{
			textureLoadingContext.Components = value2.Components;
			textureLoadingContext.UnityTexture = value2.OriginalUnityTexture;
			textureLoadingContext.TextureDataContext = value2;
			result = true;
		}
		else
		{
			result = false;
			if (textureLoadingContext.Texture != null && textureLoadingContext.Context.Options.LoadMaterialsProgressively)
			{
				Dispatcher.InvokeAsyncAndWait(MaterialMapper.CreateTextureCallback, textureLoadingContext);
				if (textureLoadingContext.TextureDataContext.TextureCreated)
				{
					if (!LoadedTextures.ContainsKey(textureLoadingContext.Texture))
					{
						LoadedTextures.Add(textureLoadingContext.Texture, textureLoadingContext);
					}
					AddCreatedTexture(textureLoadingContext.TextureDataContext);
					result = true;
				}
			}
		}
		AddTextureContext(textureLoadingContext);
		AddMaterialTexture(textureLoadingContext);
		return result;
	}

	public void AddCreatedTexture(TextureDataContext textureDataContext)
	{
		if (textureDataContext.TextureCreated && !CreatedTextures.ContainsKey(textureDataContext.Texture))
		{
			CreatedTextures.Add(textureDataContext.Texture, textureDataContext);
		}
	}

	public void AddMaterialTexture(TextureLoadingContext textureLoadingContext)
	{
		CompoundMaterialKey compoundMaterialKey = new CompoundMaterialKey(textureLoadingContext.MaterialMapperContext.Material, textureLoadingContext.TextureType);
		if (!MaterialTextures.ContainsKey(compoundMaterialKey))
		{
			MaterialTextures.Add(compoundMaterialKey, textureLoadingContext);
		}
	}

	public void AddTextureContext(TextureLoadingContext textureLoadingContext)
	{
		CompoundTextureKey compoundTextureKey = new CompoundTextureKey(textureLoadingContext.Texture, textureLoadingContext.TextureType);
		if (!TexturesWithContext.ContainsKey(compoundTextureKey))
		{
			TexturesWithContext.Add(compoundTextureKey, textureLoadingContext);
		}
	}

	public void AddUsedTexture(Texture texture)
	{
		UsedTextures.Add(texture);
	}

	public void DiscardUnusedTextures()
	{
		for (int num = Allocations.Count - 1; num >= 0; num--)
		{
			if (Allocations[num] is Texture texture && !UsedTextures.Contains(texture))
			{
				Allocations.Remove(texture);
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(texture);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(texture);
				}
			}
		}
	}

	public void AddActionToQueue(IContextualizedAction contextualizedAction)
	{
		if (_actions == null)
		{
			_actions = new List<IContextualizedAction>();
		}
		_actions.Add(contextualizedAction);
	}

	public void ExecuteActionsQueue()
	{
		if (_actions != null)
		{
			Dispatcher.ExecuteQueue(_actions, this);
			_actions = null;
		}
	}
}
