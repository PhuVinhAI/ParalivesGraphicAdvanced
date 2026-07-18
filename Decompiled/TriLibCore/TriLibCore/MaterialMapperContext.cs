using System;
using TriLibCore.General;
using TriLibCore.Interfaces;
using TriLibCore.Mappers;
using UnityEngine;

namespace TriLibCore;

public class MaterialMapperContext : IAssetLoaderContext, IAwaitable
{
	public IMaterial Material;

	public VirtualMaterial VirtualMaterial;

	public Material UnityMaterial;

	public Material AlphaMaterial;

	public MaterialMapper MaterialMapper;

	public int Index;

	public AssetLoaderContext Context { get; set; }

	public bool Completed { get; set; }

	public void AddPostProcessingAction<T>(Action<T> action, T context) where T : IAssetLoaderContext
	{
		ContextualizedAction<T> contextualizedAction = new ContextualizedAction<T>(action, context);
		context.Context.AddActionToQueue(contextualizedAction);
	}
}
