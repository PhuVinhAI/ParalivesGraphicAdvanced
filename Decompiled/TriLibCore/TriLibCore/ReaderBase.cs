using System;
using System.Collections.Generic;
using System.IO;
using TriLibCore.Extensions;
using TriLibCore.General;
using TriLibCore.Interfaces;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore;

public abstract class ReaderBase
{
	protected struct ProfileContext : IAssetLoaderContext
	{
		public long UsedMemory;

		public double ElapsedTime;

		public AssetLoaderContext Context { get; set; }

		public ProfileContext(double elapsedTime, long usedMemory, AssetLoaderContext assetLoaderContext)
		{
			ElapsedTime = elapsedTime;
			UsedMemory = usedMemory;
			Context = assetLoaderContext;
		}
	}

	public enum PostLoadingSteps
	{
		PostProcessAnimationClips,
		ProcessTextures,
		PostProcessRenderers,
		FinishedProcessing
	}

	public static Action<string, string, TimeSpan, long> ProfileStepCallback;

	private const int MaxModelsWithTheSameName = 1024;

	private string[] _loadingStepEnumNames;

	private string _filename;

	private Action<AssetLoaderContext, float> _onProgress;

	private int _nameCounter;

	private int _materialCounter;

	private int _textureCounter;

	private int _geometryGroupCounter;

	private int _animationCounter;

	private readonly List<IModel> _modelsWithTheSameName = new List<IModel>(1024);

	public abstract string Name { get; }

	private string[] LoadingStepEnumNames
	{
		get
		{
			if (_loadingStepEnumNames == null)
			{
				_loadingStepEnumNames = Enum.GetNames(LoadingStepEnumType);
			}
			return _loadingStepEnumNames;
		}
	}

	public virtual int LoadingStepsCount => LoadingStepEnumNames.Length;

	protected abstract Type LoadingStepEnumType { get; }

	public AssetLoaderContext AssetLoaderContext { get; private set; }

	public virtual IRootModel ReadStream(Stream stream, AssetLoaderContext assetLoaderContext, string filename = null, Action<AssetLoaderContext, float> onProgress = null)
	{
		AssetLoaderContext = assetLoaderContext;
		AssetLoaderContext.Reader = this;
		_filename = filename;
		_onProgress = onProgress;
		UpdateLoadingPercentage(0f, 0, 1f);
		return null;
	}

	public virtual Stream ReadExternalFile(string path)
	{
		Stream stream = null;
		string finalPath = null;
		if (AssetLoaderContext.Options.ExternalDataMapper != null)
		{
			stream = AssetLoaderContext.Options.ExternalDataMapper.Map(AssetLoaderContext, path, out finalPath);
		}
		if (stream == null)
		{
			finalPath = FileUtils.FindFile(AssetLoaderContext.BasePath, path);
			if (finalPath != null)
			{
				stream = new FileStream(finalPath, FileMode.Open, FileAccess.Read, FileShare.Read);
			}
		}
		if (finalPath != null)
		{
			if (AssetLoaderContext.LoadedExternalData.ContainsKey(path))
			{
				if (AssetLoaderContext.Options.ShowLoadingWarnings)
				{
					Debug.Log("External file already loaded, tried to load it twice: " + path);
				}
			}
			else
			{
				AssetLoaderContext.LoadedExternalData.Add(path, finalPath);
			}
		}
		if (stream == null && AssetLoaderContext.Options.ShowLoadingWarnings)
		{
			Debug.Log("Could not find external file: " + path);
		}
		UpdateLoadingPercentage(0f, 0, 1f);
		return stream;
	}

	protected abstract IRootModel CreateRootModel();

	protected void PostProcessModel(ref IRootModel model)
	{
		if (_filename != null)
		{
			model.Name = FileUtils.GetFilenameWithoutExtension(_filename);
		}
		if (!AssetLoaderContext.Options.DisableObjectsRenaming)
		{
			Dictionary<string, ulong> dictionary = new Dictionary<string, ulong>();
			if (model.AllMaterials != null)
			{
				dictionary.Clear();
				for (int i = 0; i < model.AllMaterials.Count; i++)
				{
					IMaterial material = model.AllMaterials[i];
					FixName(material, "UnnamedMaterial");
					CollectObjectNames(material, model.AllMaterials, dictionary);
				}
				for (int j = 0; j < model.AllMaterials.Count; j++)
				{
					EnsureUniqueNames(model.AllMaterials[j], model.AllMaterials, dictionary);
				}
			}
			if (model.AllTextures != null)
			{
				dictionary.Clear();
				for (int k = 0; k < model.AllTextures.Count; k++)
				{
					ITexture texture = model.AllTextures[k];
					FixName(texture, "UnnamedTexture");
					CollectObjectNames(texture, model.AllTextures, dictionary);
				}
				for (int l = 0; l < model.AllTextures.Count; l++)
				{
					EnsureUniqueNames(model.AllTextures[l], model.AllTextures, dictionary);
				}
			}
			if (model.AllAnimations != null)
			{
				dictionary.Clear();
				for (int m = 0; m < model.AllAnimations.Count; m++)
				{
					IAnimation animation = model.AllAnimations[m];
					FixName(animation, "UnnamedAnimation");
					CollectObjectNames(animation, model.AllAnimations, dictionary);
				}
				for (int n = 0; n < model.AllAnimations.Count; n++)
				{
					EnsureUniqueNames(model.AllAnimations[n], model.AllAnimations, dictionary);
				}
			}
			if (model.AllModels != null)
			{
				dictionary.Clear();
				for (int num = 0; num < model.AllModels.Count; num++)
				{
					IModel model2 = model.AllModels[num];
					FixName(model2, "UnnamedModel");
					CollectObjectNames(model2, model.AllModels, dictionary);
				}
				for (int num2 = 0; num2 < model.AllModels.Count; num2++)
				{
					EnsureUniqueNames(model.AllModels[num2], model.AllModels, dictionary);
				}
			}
		}
		if (AssetLoaderContext.Options.SortHierarchyByName)
		{
			model.SortByName();
		}
		IList<IGeometryGroup> allGeometryGroups = model.AllGeometryGroups;
		if (allGeometryGroups != null)
		{
			for (int num3 = 0; num3 < allGeometryGroups.Count; num3++)
			{
				IGeometryGroup geometryGroup = allGeometryGroups[num3];
				if (string.IsNullOrEmpty(geometryGroup.Name))
				{
					int num4 = ++_geometryGroupCounter;
					geometryGroup.Name = num4.ToString();
				}
			}
		}
		IList<IAnimation> allAnimations = model.AllAnimations;
		if (allAnimations != null)
		{
			for (int num5 = 0; num5 < allAnimations.Count; num5++)
			{
				IAnimation animation2 = allAnimations[num5];
				if (string.IsNullOrEmpty(animation2.Name))
				{
					int num4 = ++_animationCounter;
					animation2.Name = num4.ToString();
				}
			}
		}
		IList<IMaterial> allMaterials = model.AllMaterials;
		if (allMaterials != null)
		{
			for (int num6 = 0; num6 < allMaterials.Count; num6++)
			{
				IMaterial material2 = allMaterials[num6];
				if (string.IsNullOrEmpty(material2.Name))
				{
					int num4 = ++_materialCounter;
					material2.Name = num4.ToString();
				}
			}
		}
		IList<ITexture> allTextures = model.AllTextures;
		if (allTextures != null)
		{
			for (int num7 = 0; num7 < allTextures.Count; num7++)
			{
				ITexture texture2 = allTextures[num7];
				if (string.IsNullOrEmpty(texture2.Name))
				{
					int num4 = ++_textureCounter;
					texture2.Name = num4.ToString();
				}
			}
		}
		_nameCounter = 0;
		PostProcessSubModel(model);
		if (AssetLoaderContext.Options.PivotPosition != PivotPosition.Default)
		{
			model.MovePivot(AssetLoaderContext.Options.PivotPosition);
		}
		model = HandleSingleChild(model);
	}

	private static void FixName(IObject @object, string defaultName)
	{
		if (string.IsNullOrWhiteSpace(@object.Name))
		{
			@object.Name = defaultName;
		}
	}

	private static void CollectObjectNames<T>(IObject sourceObject, IList<T> objects, Dictionary<string, ulong> names) where T : IObject
	{
		int num = sourceObject.Name.Length - 1;
		while (num >= 0 && char.IsDigit(sourceObject.Name[num]))
		{
			num--;
		}
		ulong result;
		string key;
		if (num < sourceObject.Name.Length - 1)
		{
			if (!ulong.TryParse(sourceObject.Name.Substring(num + 1), out result))
			{
				result = ulong.MaxValue;
			}
			key = sourceObject.Name.Substring(0, num + 1);
		}
		else
		{
			result = 0uL;
			key = sourceObject.Name;
		}
		if (names.TryGetValue(key, out var value))
		{
			ulong value2 = Math.Max(result, value);
			names[key] = value2;
		}
		else
		{
			names.Add(key, result);
		}
	}

	private static void EnsureUniqueNames<T>(IObject sourceObject, IList<T> objects, Dictionary<string, ulong> names) where T : IObject
	{
		int num = sourceObject.Name.Length - 1;
		while (num >= 0 && char.IsDigit(sourceObject.Name[num]))
		{
			num--;
		}
		string text = ((num < sourceObject.Name.Length - 1) ? sourceObject.Name.Substring(0, num + 1) : sourceObject.Name);
		foreach (T @object in objects)
		{
			if (sourceObject != (object)@object && @object.Name == sourceObject.Name)
			{
				if (names[text] >= ulong.MaxValue)
				{
					sourceObject.Name = $"{text}{Guid.NewGuid()}";
				}
				else
				{
					sourceObject.Name = $"{text}{++names[text]}";
				}
				break;
			}
		}
	}

	private void PostProcessSubModel(IModel model)
	{
		if (string.IsNullOrEmpty(model.Name))
		{
			int num = ++_nameCounter;
			model.Name = num.ToString();
		}
		IGeometryGroup geometryGroup = model.GeometryGroup;
		if (geometryGroup != null)
		{
			IList<int> materialIndices = model.MaterialIndices;
			if (materialIndices == null)
			{
				materialIndices = new int[geometryGroup.GeometriesData.Count];
				for (int i = 0; i < materialIndices.Count; i++)
				{
					materialIndices[i] = -1;
				}
				model.MaterialIndices = materialIndices;
			}
		}
		if (model.Children != null)
		{
			for (int j = 0; j < model.Children.Count; j++)
			{
				IModel model2 = model.Children[j];
				PostProcessSubModel(model2);
			}
		}
	}

	public void UpdateLoadingPercentage(float value, int step = 0, float maxValue = 0f)
	{
		AssetLoaderContext.CancellationToken.ThrowIfCancellationRequested();
		if (_onProgress != null)
		{
			if (maxValue > 0f)
			{
				value /= maxValue;
			}
			int num = LoadingStepsCount + 3 + 1;
			float num2 = value / (float)num;
			float num3 = 1f / (float)num;
			float loadingProgress = (float)step * num3 + num2;
			AssetLoaderContext.LoadingProgress = loadingProgress;
			Dispatcher.InvokeAsync(NotifyProgress, AssetLoaderContext);
		}
		if (AssetLoaderContext.Options.EnableProfiler && step != AssetLoaderContext.PreviousLoadingStep)
		{
			ProcessUtils.GetProcessData(out var elapsedTime, out var usedMemory);
			if (step > 0)
			{
				Dispatcher.InvokeAsync(ProfileStep, new ProfileContext(elapsedTime, usedMemory, AssetLoaderContext));
			}
			AssetLoaderContext.LoadingStep = step;
			AssetLoaderContext.PreviousLoadingStep = step;
		}
	}

	protected virtual string GetCurrentStepName()
	{
		int num = AssetLoaderContext.LoadingStep - LoadingStepsCount;
		if (num >= 0)
		{
			Type typeFromHandle = typeof(PostLoadingSteps);
			return Enum.GetName(typeFromHandle, Enum.ToObject(typeFromHandle, num));
		}
		if (AssetLoaderContext.LoadingStep < 0 && AssetLoaderContext.LoadingStep >= LoadingStepEnumNames.Length)
		{
			return "Unknown";
		}
		return LoadingStepEnumNames[AssetLoaderContext.LoadingStep];
	}

	protected virtual void ProfileStep(ProfileContext profileContext)
	{
		TimeSpan arg = TimeSpan.FromMilliseconds(profileContext.ElapsedTime);
		if (ProfileStepCallback != null)
		{
			ProfileStepCallback(Name, GetCurrentStepName(), arg, profileContext.UsedMemory);
			return;
		}
		Debug.LogWarning($"<color=#0000FF>Reader: {Name} | Step: {GetCurrentStepName()} | Elapsed: {arg.Minutes:00}:{arg.Seconds:00}:{arg.Milliseconds:000} | Total Memory: {ProcessUtils.SizeSuffix(profileContext.UsedMemory)}</color>");
	}

	private void NotifyProgress(AssetLoaderContext assetLoaderContext)
	{
		_onProgress(assetLoaderContext, assetLoaderContext.LoadingProgress);
	}

	private IRootModel HandleSingleChild(IRootModel rootModel)
	{
		if (AssetLoaderContext.Options.MergeSingleChild && rootModel.Children != null && rootModel.Children.Count == 1)
		{
			IModel model = rootModel.Children[0];
			IRootModel rootModel2 = CreateRootModel();
			rootModel2.Name = rootModel.Name;
			rootModel2.AllTextures = rootModel.AllTextures;
			rootModel2.AllAnimations = rootModel.AllAnimations;
			if (rootModel.AllAnimations != null)
			{
				for (int i = 0; i < rootModel.AllAnimations.Count; i++)
				{
					IAnimation animation = rootModel.AllAnimations[i];
					if (animation.AnimationCurveBindings == null)
					{
						continue;
					}
					for (int j = 0; j < animation.AnimationCurveBindings.Count; j++)
					{
						IAnimationCurveBinding animationCurveBinding = animation.AnimationCurveBindings[j];
						if (animationCurveBinding.Model == model)
						{
							animationCurveBinding.Model = rootModel2;
						}
					}
				}
			}
			rootModel2.AllGeometryGroups = rootModel.AllGeometryGroups;
			rootModel2.AllMaterials = rootModel.AllMaterials;
			rootModel2.AllCameras = rootModel.AllCameras;
			rootModel2.AllLights = rootModel.AllLights;
			rootModel2.AllModels = new List<IModel>(rootModel.AllModels);
			rootModel2.AllModels.Remove(rootModel);
			rootModel2.UserProperties = rootModel.UserProperties;
			if (model.Children != null)
			{
				for (int num = model.Children.Count - 1; num >= 0; num--)
				{
					model.Children[num].Parent = rootModel2;
				}
			}
			rootModel2.Children = model.Children;
			rootModel2.BindPoses = model.BindPoses;
			rootModel2.Bones = model.Bones;
			rootModel2.GeometryGroup = model.GeometryGroup;
			rootModel2.IsBone = model.IsBone;
			rootModel2.LocalPosition = Vector3.zero;
			rootModel2.LocalRotation = model.LocalRotation;
			rootModel2.LocalScale = model.LocalScale;
			rootModel2.MaterialIndices = model.MaterialIndices;
			rootModel2.Used = model.Used;
			rootModel2.Visibility = model.Visibility;
			return rootModel2;
		}
		return rootModel;
	}
}
