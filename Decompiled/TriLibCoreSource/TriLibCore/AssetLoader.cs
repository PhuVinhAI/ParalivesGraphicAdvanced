using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using TriLibCore.Extensions;
using TriLibCore.General;
using TriLibCore.Interfaces;
using TriLibCore.Mappers;
using TriLibCore.Textures;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore;

public static class AssetLoader
{
	private const string TriLibMappersNamespace = "TriLibCore.Mappers";

	public static AssetLoaderContext LoadModelFromFile(string path, Action<AssetLoaderContext> onLoad = null, Action<AssetLoaderContext> onMaterialsLoad = null, Action<AssetLoaderContext, float> onProgress = null, Action<IContextualizedError> onError = null, GameObject wrapperGameObject = null, AssetLoaderOptions assetLoaderOptions = null, object customContextData = null, bool haltTask = false, Action<AssetLoaderContext> onPreLoad = null)
	{
		AssetLoaderContext obj = new AssetLoaderContext
		{
			Options = (assetLoaderOptions ?? CreateDefaultLoaderOptions()),
			Filename = path,
			BasePath = FileUtils.GetFileDirectory(path),
			WrapperGameObject = wrapperGameObject,
			OnMaterialsLoad = onMaterialsLoad,
			OnLoad = onLoad,
			OnProgress = onProgress,
			HandleError = HandleError,
			OnError = onError,
			OnPreLoad = onPreLoad,
			CustomData = customContextData,
			Async = true
		};
		LoadModelInternal(obj);
		return obj;
	}

	public static AssetLoaderContext LoadModelFromStream(Stream stream, string filename = null, string fileExtension = null, Action<AssetLoaderContext> onLoad = null, Action<AssetLoaderContext> onMaterialsLoad = null, Action<AssetLoaderContext, float> onProgress = null, Action<IContextualizedError> onError = null, GameObject wrapperGameObject = null, AssetLoaderOptions assetLoaderOptions = null, object customContextData = null, bool haltTask = false, Action<AssetLoaderContext> onPreLoad = null)
	{
		AssetLoaderContext obj = new AssetLoaderContext
		{
			Options = (assetLoaderOptions ?? CreateDefaultLoaderOptions()),
			Stream = stream,
			Filename = filename,
			FileExtension = (fileExtension ?? FileUtils.GetFileExtension(filename, includeDot: false)),
			BasePath = FileUtils.GetFileDirectory(filename),
			WrapperGameObject = wrapperGameObject,
			OnMaterialsLoad = onMaterialsLoad,
			OnLoad = onLoad,
			OnProgress = onProgress,
			HandleError = HandleError,
			OnError = onError,
			OnPreLoad = onPreLoad,
			CustomData = customContextData,
			Async = true
		};
		LoadModelInternal(obj);
		return obj;
	}

	public static AssetLoaderContext LoadModelFromFileNoThread(string path, Action<IContextualizedError> onError = null, GameObject wrapperGameObject = null, AssetLoaderOptions assetLoaderOptions = null, object customContextData = null)
	{
		AssetLoaderContext obj = new AssetLoaderContext
		{
			Options = (assetLoaderOptions ?? CreateDefaultLoaderOptions()),
			Filename = path,
			BasePath = FileUtils.GetFileDirectory(path),
			CustomData = customContextData,
			HandleError = HandleError,
			OnError = onError,
			WrapperGameObject = wrapperGameObject,
			Async = false
		};
		LoadModelInternal(obj);
		return obj;
	}

	public static AssetLoaderContext LoadModelFromStreamNoThread(Stream stream, string filename = null, string fileExtension = null, Action<IContextualizedError> onError = null, GameObject wrapperGameObject = null, AssetLoaderOptions assetLoaderOptions = null, object customContextData = null)
	{
		AssetLoaderContext obj = new AssetLoaderContext
		{
			Options = (assetLoaderOptions ?? CreateDefaultLoaderOptions()),
			Stream = stream,
			Filename = filename,
			FileExtension = (fileExtension ?? FileUtils.GetFileExtension(filename, includeDot: false)),
			BasePath = FileUtils.GetFileDirectory(filename),
			CustomData = customContextData,
			HandleError = HandleError,
			OnError = onError,
			WrapperGameObject = wrapperGameObject,
			Async = false
		};
		LoadModelInternal(obj);
		return obj;
	}

	private static void LoadModelInternal(AssetLoaderContext assetLoaderContext, bool haltTask = false)
	{
		SetMaterialMapperCallbacks();
		ValidateAssetLoaderOptions(assetLoaderContext.Options);
		if (assetLoaderContext.Options.ForceGCCollectionWhileLoading)
		{
			GCHelper.GetInstance()?.RegisterLoading();
		}
		string name = null;
		ThreadUtils.RequestNewThreadFor(assetLoaderContext, ref assetLoaderContext.CancellationToken, LoadModel, ProcessRootModel, HandleError, assetLoaderContext.Options.Timeout, name, !haltTask, assetLoaderContext.OnPreLoad);
	}

	private static void SetMaterialMapperCallbacks()
	{
		MaterialMapper.CreateTextureCallback = TextureLoaders.CreateTexture;
		MaterialMapper.LoadTextureCallback = TextureLoaders.LoadTexture;
		MaterialMapper.PostProcessTextureCallback = TextureLoaders.PostProcessTexture;
	}

	private static void ValidateAssetLoaderOptions(AssetLoaderOptions assetLoaderOptions)
	{
	}

	public static AssetLoaderOptions CreateDefaultLoaderOptions(bool generateAssets = false)
	{
		AssetLoaderOptions assetLoaderOptions = ScriptableObject.CreateInstance<AssetLoaderOptions>();
		ByBonesRootBoneMapper byBonesRootBoneMapper = ScriptableObject.CreateInstance<ByBonesRootBoneMapper>();
		byBonesRootBoneMapper.name = "ByBonesRootBoneMapper";
		assetLoaderOptions.RootBoneMapper = byBonesRootBoneMapper;
		List<MaterialMapper> list = new List<MaterialMapper>();
		for (int i = 0; i < MaterialMapper.RegisteredMappers.Count; i++)
		{
			string text = MaterialMapper.RegisteredMappers[i];
			string text2 = MaterialMapper.RegisteredMapperNamespaces[i];
			if (text == null)
			{
				continue;
			}
			MaterialMapper materialMapper;
			try
			{
				materialMapper = CreateScriptableObjectSafe(text, text2) as MaterialMapper;
			}
			catch
			{
				materialMapper = null;
			}
			if (materialMapper != null)
			{
				materialMapper.name = text;
				if (materialMapper.IsCompatible(null))
				{
					list.Add(materialMapper);
				}
				else
				{
					UnityEngine.Object.Destroy(materialMapper);
				}
			}
		}
		if (list.Count != 0)
		{
			assetLoaderOptions.MaterialMappers = list.ToArray();
		}
		return assetLoaderOptions;
	}

	private static ScriptableObject CreateScriptableObjectSafe(string typeName, string @namespace)
	{
		if (!(Type.GetType(@namespace + "." + typeName) != null))
		{
			return null;
		}
		return ScriptableObject.CreateInstance(typeName);
	}

	private static void ProcessModel(AssetLoaderContext assetLoaderContext)
	{
		if (assetLoaderContext.RootModel != null)
		{
			ParseModel(assetLoaderContext, (assetLoaderContext.WrapperGameObject != null) ? assetLoaderContext.WrapperGameObject.transform : null, assetLoaderContext.RootModel, assetLoaderContext.RootModel, isRootGameObject: true);
			if (assetLoaderContext.RootGameObject.transform.localScale.sqrMagnitude == 0f)
			{
				assetLoaderContext.RootGameObject.transform.localScale = Vector3.one;
			}
			if (assetLoaderContext.Options.AnimationType != AnimationType.None || assetLoaderContext.Options.ImportBlendShapes)
			{
				SetupModelBones(assetLoaderContext, assetLoaderContext.RootModel);
				SetupModelLod(assetLoaderContext, assetLoaderContext.RootModel);
				BuildGameObjectsPaths(assetLoaderContext);
				SetupRig(assetLoaderContext);
			}
			assetLoaderContext.RootGameObject.isStatic = assetLoaderContext.Options.Static;
		}
		assetLoaderContext.OnLoad?.Invoke(assetLoaderContext);
	}

	private static void SetupModelLod(AssetLoaderContext assetLoaderContext, IModel model)
	{
		if (model.Children == null || model.Children.Count <= 0)
		{
			return;
		}
		Dictionary<int, List<Renderer>> dictionary = new Dictionary<int, List<Renderer>>(model.Children.Count);
		int num = int.MaxValue;
		int num2 = 0;
		for (int i = 0; i < model.Children.Count; i++)
		{
			IModel model2 = model.Children[i];
			Match match = Regex.Match(model2.Name, "_LOD(?<number>[0-9]+)|LOD_(?<number>[0-9]+)");
			if (match.Success)
			{
				int num3 = Convert.ToInt32(match.Groups["number"].Value);
				num = Mathf.Min(num3, num);
				num2 = Mathf.Max(num3, num2);
				if (!dictionary.TryGetValue(num3, out var value))
				{
					value = new List<Renderer>();
					dictionary.Add(num3, value);
				}
				value.AddRange(assetLoaderContext.GameObjects[model2].GetComponentsInChildren<Renderer>());
			}
		}
		if (dictionary.Count > 1)
		{
			GameObject gameObject = assetLoaderContext.GameObjects[model];
			List<LOD> list = new List<LOD>(dictionary.Count + 1);
			LODGroup lODGroup = gameObject.AddComponent<LODGroup>();
			float num4 = assetLoaderContext.Options.LODScreenRelativeTransitionHeightBase;
			for (int j = num; j <= num2; j++)
			{
				if (dictionary.TryGetValue(j, out var value2))
				{
					list.Add(new LOD(num4, value2.ToArray()));
					num4 *= 0.5f;
				}
			}
			lODGroup.SetLODs(list.ToArray());
		}
		for (int k = 0; k < model.Children.Count; k++)
		{
			IModel model3 = model.Children[k];
			SetupModelLod(assetLoaderContext, model3);
		}
	}

	private static void BuildGameObjectsPaths(AssetLoaderContext assetLoaderContext)
	{
		foreach (GameObject value in assetLoaderContext.GameObjects.Values)
		{
			assetLoaderContext.GameObjectPaths.Add(value, value.transform.BuildPath(assetLoaderContext.RootGameObject.transform));
		}
	}

	private static void SetupRig(AssetLoaderContext assetLoaderContext)
	{
		IList<IAnimation> allAnimations = assetLoaderContext.RootModel.AllAnimations;
		AnimationClip[] animationClips = null;
		if (assetLoaderContext.Options.AnimationType != AnimationType.Humanoid && (allAnimations == null || allAnimations.Count <= 0))
		{
			return;
		}
		switch (assetLoaderContext.Options.AnimationType)
		{
		case AnimationType.Legacy:
		{
			SetupAnimationComponents(assetLoaderContext, allAnimations, out animationClips, out var _, out var unityAnimation2);
			if (assetLoaderContext.Options.AutomaticallyPlayLegacyAnimations && animationClips.Length != 0)
			{
				unityAnimation2.Play(animationClips[0].name);
			}
			break;
		}
		case AnimationType.Generic:
		{
			SetupAnimationComponents(assetLoaderContext, allAnimations, out animationClips, out var animator3, out var _);
			if (assetLoaderContext.Options.AvatarDefinition == AvatarDefinitionType.CopyFromOtherAvatar)
			{
				animator3.avatar = assetLoaderContext.Options.Avatar;
			}
			else
			{
				SetupGenericAvatar(assetLoaderContext, animator3);
			}
			break;
		}
		case AnimationType.Humanoid:
		{
			SetupAnimationComponents(assetLoaderContext, allAnimations, out animationClips, out var animator, out var _);
			if (assetLoaderContext.Options.AvatarDefinition == AvatarDefinitionType.CopyFromOtherAvatar)
			{
				animator.avatar = assetLoaderContext.Options.Avatar;
			}
			else if (assetLoaderContext.Options.HumanoidAvatarMapper != null)
			{
				SetupHumanoidAvatar(assetLoaderContext, animator);
			}
			break;
		}
		}
		if (animationClips == null)
		{
			return;
		}
		if (assetLoaderContext.Options.AnimationClipMappers != null)
		{
			for (int i = 0; i < assetLoaderContext.Options.AnimationClipMappers.Length; i++)
			{
				AnimationClipMapper animationClipMapper = assetLoaderContext.Options.AnimationClipMappers[i];
				if (!(animationClipMapper == null))
				{
					animationClips = animationClipMapper.MapArray(assetLoaderContext, animationClips);
				}
			}
		}
		foreach (AnimationClip item in animationClips)
		{
			assetLoaderContext.Allocations.Add(item);
		}
	}

	private static void SetupAnimationComponents(AssetLoaderContext assetLoaderContext, IList<IAnimation> animations, out AnimationClip[] animationClips, out Animator animator, out Animation unityAnimation)
	{
		if ((assetLoaderContext.Options.AnimationType == AnimationType.Legacy && assetLoaderContext.Options.EnforceAnimatorWithLegacyAnimations) || assetLoaderContext.Options.AnimationType != AnimationType.Legacy)
		{
			animator = assetLoaderContext.RootGameObject.AddComponent<Animator>();
		}
		else
		{
			animator = null;
		}
		unityAnimation = assetLoaderContext.RootGameObject.AddComponent<Animation>();
		if (animations != null)
		{
			animationClips = new AnimationClip[animations.Count];
			for (int i = 0; i < animations.Count; i++)
			{
				IAnimation animation = animations[i];
				AnimationClip animationClip = ParseAnimation(assetLoaderContext, animation);
				unityAnimation.AddClip(animationClip, animationClip.name);
				unityAnimation.clip = animationClip;
				unityAnimation.wrapMode = assetLoaderContext.Options.AnimationWrapMode;
				animationClips[i] = animationClip;
				assetLoaderContext.Reader.UpdateLoadingPercentage(i, assetLoaderContext.Reader.LoadingStepsCount, animations.Count);
			}
		}
		else
		{
			animationClips = null;
		}
	}

	private static SkeletonBone CreateSkeletonBone(Transform boneTransform)
	{
		return new SkeletonBone
		{
			name = boneTransform.name,
			position = boneTransform.localPosition,
			rotation = boneTransform.localRotation,
			scale = boneTransform.localScale
		};
	}

	private static HumanBone CreateHumanBone(BoneMapping boneMapping, string boneName)
	{
		return new HumanBone
		{
			boneName = boneName,
			humanName = GetHumanBodyName(boneMapping.HumanBone),
			limit = 
			{
				useDefaultValues = boneMapping.HumanLimit.useDefaultValues,
				axisLength = boneMapping.HumanLimit.axisLength,
				center = boneMapping.HumanLimit.center,
				max = boneMapping.HumanLimit.max,
				min = boneMapping.HumanLimit.min
			}
		};
	}

	private static string GetHumanBodyName(HumanBodyBones humanBodyBones)
	{
		return HumanTrait.BoneName[(int)humanBodyBones];
	}

	private static void SetupGenericAvatar(AssetLoaderContext assetLoaderContext, Animator animator)
	{
		Transform parent = assetLoaderContext.RootGameObject.transform.parent;
		assetLoaderContext.RootGameObject.transform.SetParent(null, worldPositionStays: true);
		List<Transform> bones = new List<Transform>();
		assetLoaderContext.RootModel.GetBones(assetLoaderContext, bones);
		Transform transform = assetLoaderContext.Options.RootBoneMapper.Map(assetLoaderContext, bones);
		Avatar avatar = AvatarBuilder.BuildGenericAvatar(assetLoaderContext.RootGameObject, (transform != null) ? transform.name : "");
		avatar.name = assetLoaderContext.RootGameObject.name + "Avatar";
		animator.avatar = avatar;
		assetLoaderContext.RootGameObject.transform.SetParent(parent, worldPositionStays: true);
	}

	private static void SetupHumanoidAvatar(AssetLoaderContext assetLoaderContext, Animator animator)
	{
		bool flag = false;
		Dictionary<BoneMapping, Transform> dictionary = assetLoaderContext.Options.HumanoidAvatarMapper.Map(assetLoaderContext);
		if (dictionary.Count > 0)
		{
			Transform parent = assetLoaderContext.RootGameObject.transform.parent;
			Vector3 position = assetLoaderContext.RootGameObject.transform.position;
			assetLoaderContext.RootGameObject.transform.SetParent(null, worldPositionStays: false);
			assetLoaderContext.Options.HumanoidAvatarMapper.PostSetup(assetLoaderContext, dictionary);
			Transform transform = null;
			HumanBone[] array = new HumanBone[dictionary.Count];
			int num = 0;
			foreach (KeyValuePair<BoneMapping, Transform> item in dictionary)
			{
				if (item.Key.HumanBone == HumanBodyBones.Hips)
				{
					transform = item.Value;
				}
				array[num++] = CreateHumanBone(item.Key, item.Value.name);
			}
			if (transform != null)
			{
				Quaternion rotation = transform.rotation;
				Dictionary<Transform, SkeletonBone> dictionary2 = new Dictionary<Transform, SkeletonBone>();
				List<Transform> list = new List<Transform>();
				Transform parent2 = transform.parent;
				while (parent2 != null)
				{
					list.Add(parent2);
					parent2 = parent2.parent;
				}
				for (int num2 = list.Count - 1; num2 >= 0; num2--)
				{
					Transform transform2 = list[num2];
					if (!dictionary2.ContainsKey(transform2))
					{
						transform2.up = Vector3.up;
						transform2.forward = Vector3.forward;
						dictionary2.Add(transform2, CreateSkeletonBone(transform2));
					}
				}
				Quaternion quaternion = rotation * Quaternion.Inverse(transform.rotation);
				transform.rotation = quaternion * transform.rotation;
				Bounds bounds = assetLoaderContext.RootGameObject.CalculatePreciseBounds();
				float y = bounds.min.y;
				if (y < 0f)
				{
					Vector3 position2 = transform.position;
					position2.y -= y;
					transform.position = position2;
				}
				Vector3 vector = Vector3.zero - bounds.center;
				vector.y = 0f;
				if (vector.sqrMagnitude > 0.01f)
				{
					Vector3 position3 = transform.position;
					position3 += vector;
					transform.position = position3;
				}
				foreach (KeyValuePair<IModel, GameObject> gameObject in assetLoaderContext.GameObjects)
				{
					if (gameObject.Key.IsBone && !dictionary2.ContainsKey(gameObject.Value.transform))
					{
						dictionary2.Add(gameObject.Value.transform, CreateSkeletonBone(gameObject.Value.transform));
					}
				}
				TriLibCore.General.HumanDescription humanDescription = assetLoaderContext.Options.HumanDescription ?? new TriLibCore.General.HumanDescription();
				UnityEngine.HumanDescription humanDescription2 = new UnityEngine.HumanDescription
				{
					armStretch = humanDescription.armStretch,
					feetSpacing = humanDescription.feetSpacing,
					hasTranslationDoF = humanDescription.hasTranslationDof,
					legStretch = humanDescription.legStretch,
					lowerArmTwist = humanDescription.lowerArmTwist,
					lowerLegTwist = humanDescription.lowerLegTwist,
					upperArmTwist = humanDescription.upperArmTwist,
					upperLegTwist = humanDescription.upperLegTwist,
					skeleton = dictionary2.Values.ToArray(),
					human = array
				};
				Avatar avatar = AvatarBuilder.BuildHumanAvatar(assetLoaderContext.RootGameObject, humanDescription2);
				avatar.name = assetLoaderContext.RootGameObject.name + "Avatar";
				animator.avatar = avatar;
			}
			assetLoaderContext.RootGameObject.transform.SetParent(parent, worldPositionStays: false);
			assetLoaderContext.RootGameObject.transform.position = position;
			flag = animator.avatar.isValid || !assetLoaderContext.Options.ShowLoadingWarnings;
		}
		if (!flag)
		{
			Debug.LogWarning("Could not create an Avatar for the model \"" + ((assetLoaderContext.Filename == null) ? "Unknown" : FileUtils.GetShortFilename(assetLoaderContext.Filename)) + "\"");
		}
	}

	private static void ParseModel(AssetLoaderContext assetLoaderContext, Transform parentTransform, IRootModel rootModel, IModel model, bool isRootGameObject)
	{
		GameObject gameObject = new GameObject(model.Name);
		assetLoaderContext.GameObjects.Add(model, gameObject);
		assetLoaderContext.Models.Add(gameObject, model);
		gameObject.transform.parent = parentTransform;
		gameObject.transform.localPosition = model.LocalPosition;
		gameObject.transform.localRotation = model.LocalRotation;
		gameObject.transform.localScale = model.LocalScale;
		if (model.GeometryGroup != null)
		{
			ParseGeometry(assetLoaderContext, gameObject, rootModel, model);
		}
		if (assetLoaderContext.Options.ImportCameras && model is ICamera camera)
		{
			Camera camera2 = gameObject.AddComponent<Camera>();
			camera2.aspect = camera.AspectRatio;
			camera2.orthographic = camera.Ortographic;
			camera2.orthographicSize = camera.OrtographicSize;
			camera2.fieldOfView = camera.FieldOfView;
			camera2.nearClipPlane = camera.NearClipPlane;
			camera2.farClipPlane = camera.FarClipPlane;
			camera2.focalLength = camera.FocalLength;
			camera2.sensorSize = camera.SensorSize;
			camera2.lensShift = camera.LensShift;
			camera2.gateFit = camera.GateFitMode;
		}
		if (assetLoaderContext.Options.ImportLights && model is ILight light)
		{
			Light light2 = gameObject.AddComponent<Light>();
			light2.color = light.Color;
			light2.innerSpotAngle = light.InnerSpotAngle;
			light2.spotAngle = light.OuterSpotAngle;
			light2.intensity = light.Intensity;
			light2.range = light.Range;
			light2.type = light.LightType;
		}
		if (model.Children != null && model.Children.Count > 0)
		{
			for (int i = 0; i < model.Children.Count; i++)
			{
				IModel model2 = model.Children[i];
				ParseModel(assetLoaderContext, gameObject.transform, rootModel, model2, isRootGameObject: false);
			}
		}
		if (assetLoaderContext.Options.UserPropertiesMapper != null && model.UserProperties != null)
		{
			foreach (KeyValuePair<string, object> userProperty in model.UserProperties)
			{
				assetLoaderContext.Options.UserPropertiesMapper.OnProcessUserData(assetLoaderContext, gameObject, userProperty.Key, userProperty.Value);
			}
		}
		if (isRootGameObject)
		{
			assetLoaderContext.RootGameObject = gameObject;
		}
	}

	private static void SetupModelBones(AssetLoaderContext assetLoaderContext, IModel model)
	{
		SkinnedMeshRenderer component = assetLoaderContext.GameObjects[model].GetComponent<SkinnedMeshRenderer>();
		if (component != null)
		{
			IList<IModel> bones = model.Bones;
			if (bones != null && bones.Count > 0)
			{
				int num = 0;
				Transform[] bones2 = component.bones;
				for (int i = 0; i < bones.Count; i++)
				{
					IModel key = bones[i];
					bones2[num++] = assetLoaderContext.GameObjects[key].transform;
				}
				component.bones = bones2;
				component.rootBone = assetLoaderContext.Options.RootBoneMapper.Map(assetLoaderContext, bones2);
			}
		}
		if (model.Children != null && model.Children.Count > 0)
		{
			for (int j = 0; j < model.Children.Count; j++)
			{
				IModel model2 = model.Children[j];
				SetupModelBones(assetLoaderContext, model2);
			}
		}
	}

	private static AnimationClip ParseAnimation(AssetLoaderContext assetLoaderContext, IAnimation animation)
	{
		AnimationClip animationClip = new AnimationClip
		{
			name = animation.Name,
			legacy = true,
			frameRate = animation.FrameRate
		};
		IList<IAnimationCurveBinding> animationCurveBindings = animation.AnimationCurveBindings;
		if (animationCurveBindings == null)
		{
			return animationClip;
		}
		_ = assetLoaderContext.RootModel;
		for (int i = 0; i < animationCurveBindings.Count; i++)
		{
			IAnimationCurveBinding animationCurveBinding = animationCurveBindings[i];
			IList<IAnimationCurve> animationCurves = animationCurveBinding.AnimationCurves;
			GameObject key = assetLoaderContext.GameObjects[animationCurveBinding.Model];
			for (int j = 0; j < animationCurves.Count; j++)
			{
				IAnimationCurve animationCurve = animationCurves[j];
				AnimationCurve animationCurve2 = animationCurve.AnimationCurve;
				string relativePath = assetLoaderContext.GameObjectPaths[key];
				string property = animationCurve.Property;
				Type animatedType = animationCurve.AnimatedType;
				animationClip.SetCurve(relativePath, animatedType, property, animationCurve2);
			}
		}
		if (assetLoaderContext.Options.EnsureQuaternionContinuity)
		{
			animationClip.EnsureQuaternionContinuity();
		}
		return animationClip;
	}

	private static void ParseGeometry(AssetLoaderContext assetLoaderContext, GameObject meshGameObject, IRootModel rootModel, IModel meshModel)
	{
		IGeometryGroup geometryGroup = meshModel.GeometryGroup;
		if (geometryGroup.GeometriesData == null)
		{
			return;
		}
		Mesh mesh = geometryGroup.GenerateMesh(assetLoaderContext, (assetLoaderContext.Options.AnimationType == AnimationType.None) ? null : meshModel.BindPoses);
		assetLoaderContext.Allocations.Add(mesh);
		if (assetLoaderContext.Options.ReadAndWriteEnabled)
		{
			mesh.MarkDynamic();
		}
		if (assetLoaderContext.Options.LipSyncMappers != null)
		{
			for (int i = 0; i < assetLoaderContext.Options.LipSyncMappers.Length; i++)
			{
				LipSyncMapper lipSyncMapper = assetLoaderContext.Options.LipSyncMappers[i];
				if (!(lipSyncMapper == null) && lipSyncMapper.Map(assetLoaderContext, geometryGroup, out var output))
				{
					meshGameObject.AddComponent<LipSyncMapping>().VisemeToBlendTargets = output;
					break;
				}
			}
		}
		if (assetLoaderContext.Options.GenerateColliders)
		{
			if (assetLoaderContext.RootModel.AllAnimations != null && assetLoaderContext.RootModel.AllAnimations.Count > 0 && assetLoaderContext.Options.ShowLoadingWarnings)
			{
				Debug.LogWarning("Adding a MeshCollider to an animated object.");
			}
			MeshCollider meshCollider = meshGameObject.AddComponent<MeshCollider>();
			meshCollider.sharedMesh = mesh;
			meshCollider.convex = assetLoaderContext.Options.ConvexColliders;
		}
		Renderer renderer = null;
		if (assetLoaderContext.Options.AnimationType != AnimationType.None || assetLoaderContext.Options.ImportBlendShapes)
		{
			IList<IModel> bones = meshModel.Bones;
			IList<IBlendShapeKey> blendShapeKeys = geometryGroup.BlendShapeKeys;
			if (((bones != null && bones.Count > 0) || (blendShapeKeys != null && blendShapeKeys.Count > 0)) && assetLoaderContext.Options.AnimationType != AnimationType.None)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = meshGameObject.AddComponent<SkinnedMeshRenderer>();
				skinnedMeshRenderer.sharedMesh = mesh;
				skinnedMeshRenderer.enabled = !assetLoaderContext.Options.ImportVisibility || meshModel.Visibility;
				if (bones != null && bones.Count > 0)
				{
					skinnedMeshRenderer.bones = new Transform[bones.Count];
				}
				renderer = skinnedMeshRenderer;
			}
		}
		if (renderer == null)
		{
			meshGameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
			MeshRenderer meshRenderer = meshGameObject.AddComponent<MeshRenderer>();
			meshRenderer.enabled = !assetLoaderContext.Options.ImportVisibility || meshModel.Visibility;
			renderer = meshRenderer;
		}
		Material material = null;
		if (assetLoaderContext.Options.MaterialMappers != null)
		{
			for (int j = 0; j < assetLoaderContext.Options.MaterialMappers.Length; j++)
			{
				MaterialMapper materialMapper = assetLoaderContext.Options.MaterialMappers[j];
				if (materialMapper != null && materialMapper.IsCompatible(null))
				{
					material = materialMapper.LoadingMaterial;
					break;
				}
			}
		}
		Material[] array = new Material[geometryGroup.GeometriesData.Count];
		if (material == null)
		{
			if (assetLoaderContext.Options.ShowLoadingWarnings)
			{
				Debug.LogWarning("Could not find a suitable loading Material.");
			}
		}
		else
		{
			for (int k = 0; k < array.Length; k++)
			{
				array[k] = material;
			}
		}
		renderer.sharedMaterials = array;
		IList<int> materialIndices = meshModel.MaterialIndices;
		foreach (KeyValuePair<int, IGeometry> geometriesDatum in geometryGroup.GeometriesData)
		{
			IGeometry value = geometriesDatum.Value;
			if (value == null)
			{
				continue;
			}
			int originalIndex = value.OriginalIndex;
			int num = materialIndices[originalIndex];
			if (num < 0 || num >= rootModel.AllMaterials.Count)
			{
				continue;
			}
			IMaterial material2 = rootModel.AllMaterials[num];
			if (material2 != null && originalIndex >= 0 && originalIndex < renderer.sharedMaterials.Length)
			{
				MaterialRendererContext item = new MaterialRendererContext
				{
					Context = assetLoaderContext,
					Renderer = renderer,
					GeometryIndex = value.Index,
					Material = material2
				};
				if (assetLoaderContext.MaterialRenderers.TryGetValue(material2, out var value2))
				{
					value2.Add(item);
					continue;
				}
				assetLoaderContext.MaterialRenderers.Add(material2, new List<MaterialRendererContext> { item });
			}
		}
	}

	private static void LoadModel(AssetLoaderContext assetLoaderContext)
	{
		if (assetLoaderContext.Stream == null && string.IsNullOrWhiteSpace(assetLoaderContext.Filename))
		{
			throw new Exception("TriLib is unable to load the given file.");
		}
		if (assetLoaderContext.Options.MaterialMappers != null)
		{
			Array.Sort(assetLoaderContext.Options.MaterialMappers, (MaterialMapper a, MaterialMapper b) => (a.CheckingOrder <= b.CheckingOrder) ? 1 : (-1));
		}
		else if (assetLoaderContext.Options.ShowLoadingWarnings)
		{
			Debug.LogWarning("Your AssetLoaderOptions instance has no MaterialMappers. TriLib can't process materials without them.");
		}
		string text = assetLoaderContext.FileExtension;
		if (text == null)
		{
			text = FileUtils.GetFileExtension(assetLoaderContext.Filename, includeDot: false);
		}
		else if (text[0] == '.' && text.Length > 1)
		{
			text = text.Substring(1);
		}
		if (assetLoaderContext.Stream == null)
		{
			FileStream stream = (FileStream)(assetLoaderContext.Stream = new FileStream(assetLoaderContext.Filename, FileMode.Open, FileAccess.Read, FileShare.Read));
			ReaderBase readerBase = Readers.FindReaderForExtension(text);
			if (readerBase != null)
			{
				assetLoaderContext.RootModel = readerBase.ReadStream(stream, assetLoaderContext, assetLoaderContext.Filename, assetLoaderContext.OnProgress);
			}
		}
		else
		{
			ReaderBase readerBase2 = Readers.FindReaderForExtension(text);
			if (readerBase2 == null)
			{
				throw new Exception("Could not find a suitable reader for the given model. Please fill the 'fileExtension' parameter when calling any model loading method.");
			}
			assetLoaderContext.RootModel = readerBase2.ReadStream(assetLoaderContext.Stream, assetLoaderContext, assetLoaderContext.Filename, assetLoaderContext.OnProgress);
		}
	}

	private static void ProcessRootModel(AssetLoaderContext assetLoaderContext)
	{
		ProcessModel(assetLoaderContext);
		ProcessTextures(assetLoaderContext);
		ProcessMaterials(assetLoaderContext);
	}

	private static void ProcessTextures(AssetLoaderContext assetLoaderContext)
	{
		if (((!assetLoaderContext.Async || assetLoaderContext.Options.LoadMaterialsProgressively) && assetLoaderContext.Async) || assetLoaderContext.RootModel?.AllTextures == null)
		{
			return;
		}
		for (int i = 0; i < assetLoaderContext.RootModel.AllTextures.Count; i++)
		{
			ITexture texture = assetLoaderContext.RootModel.AllTextures[i];
			TextureLoadingContext textureLoadingContext = new TextureLoadingContext
			{
				Context = assetLoaderContext,
				Texture = texture
			};
			TextureLoaders.CreateTexture(textureLoadingContext);
			assetLoaderContext.AddCreatedTexture(textureLoadingContext.TextureDataContext);
			if (!assetLoaderContext.LoadedTextures.ContainsKey(textureLoadingContext.Texture))
			{
				assetLoaderContext.LoadedTextures.Add(textureLoadingContext.Texture, textureLoadingContext);
			}
			assetLoaderContext.Reader.UpdateLoadingPercentage(i, assetLoaderContext.Reader.LoadingStepsCount + 1, assetLoaderContext.RootModel.AllTextures.Count);
		}
	}

	private static void ProcessMaterials(AssetLoaderContext assetLoaderContext)
	{
		if (assetLoaderContext.RootModel?.AllMaterials != null && assetLoaderContext.RootModel.AllMaterials.Count > 0)
		{
			if (assetLoaderContext.Options.MaterialMappers != null)
			{
				ThreadUtils.RequestNewThreadFor(assetLoaderContext, ref assetLoaderContext.CancellationToken, ProcessMaterialRenderers, FinishLoading, HandleError, assetLoaderContext.Options.Timeout);
			}
			else if (assetLoaderContext.Options.ShowLoadingWarnings)
			{
				Debug.LogWarning("Please specify a TriLib Material Mapper, otherwise Materials can't be created.");
			}
		}
		else
		{
			FinishLoading(assetLoaderContext);
		}
	}

	private static void FinishLoading(AssetLoaderContext assetLoaderContext)
	{
		if (assetLoaderContext.Options.AddAssetUnloader && (assetLoaderContext.RootGameObject != null || assetLoaderContext.WrapperGameObject != null))
		{
			AssetUnloader assetUnloader = (assetLoaderContext.RootGameObject ?? assetLoaderContext.WrapperGameObject).AddComponent<AssetUnloader>();
			assetUnloader.Id = AssetUnloader.GetNextId();
			assetUnloader.Allocations = assetLoaderContext.Allocations;
		}
		if (assetLoaderContext.Options.DiscardUnusedTextures)
		{
			assetLoaderContext.DiscardUnusedTextures();
		}
		assetLoaderContext.Reader.UpdateLoadingPercentage(1f, assetLoaderContext.Reader.LoadingStepsCount + 3);
		assetLoaderContext.OnMaterialsLoad?.Invoke(assetLoaderContext);
		Cleanup(assetLoaderContext);
	}

	private static void ProcessMaterialRenderers(AssetLoaderContext assetLoaderContext)
	{
		MaterialMapperContext[] array = new MaterialMapperContext[assetLoaderContext.RootModel.AllMaterials.Count];
		for (int i = 0; i < assetLoaderContext.RootModel.AllMaterials.Count; i++)
		{
			IMaterial material = assetLoaderContext.RootModel.AllMaterials[i];
			MaterialMapperContext materialMapperContext = (array[i] = new MaterialMapperContext
			{
				Context = assetLoaderContext,
				Material = material
			});
			for (int j = 0; j < assetLoaderContext.Options.MaterialMappers.Length; j++)
			{
				MaterialMapper materialMapper = assetLoaderContext.Options.MaterialMappers[j];
				if (materialMapper != null && materialMapper.IsCompatible(materialMapperContext))
				{
					materialMapperContext.MaterialMapper = materialMapper;
					materialMapper.Map(materialMapperContext);
					materialMapperContext.AddPostProcessingAction(ApplyMaterialToRenderers, materialMapperContext);
					break;
				}
			}
			if (assetLoaderContext.Async && assetLoaderContext.Options.LoadMaterialsProgressively)
			{
				assetLoaderContext.ExecuteActionsQueue();
			}
			assetLoaderContext.Reader.UpdateLoadingPercentage(i, assetLoaderContext.Reader.LoadingStepsCount + 2, assetLoaderContext.RootModel.AllMaterials.Count);
		}
		if (!assetLoaderContext.Async || (assetLoaderContext.Async && !assetLoaderContext.Options.LoadMaterialsProgressively))
		{
			assetLoaderContext.ExecuteActionsQueue();
		}
	}

	private static void ApplyMaterialToRenderers(MaterialMapperContext materialMapperContext)
	{
		if (materialMapperContext.Context.MaterialRenderers.TryGetValue(materialMapperContext.Material, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				MaterialRendererContext materialRendererContext = value[i];
				materialRendererContext.MaterialMapperContext = materialMapperContext;
				materialMapperContext.MaterialMapper.ApplyMaterialToRenderer(materialRendererContext);
			}
		}
	}

	private static void HandleError(IContextualizedError error)
	{
		Exception innerException = error.GetInnerException();
		if (error.GetContext() is IAssetLoaderContext { Context: var context })
		{
			if (context == null)
			{
				return;
			}
			Cleanup(context);
			if (context.Options.DestroyOnError && context.RootGameObject != null)
			{
				if (!Application.isPlaying)
				{
					UnityEngine.Object.DestroyImmediate(context.RootGameObject);
				}
				else
				{
					UnityEngine.Object.Destroy(context.RootGameObject);
				}
				context.RootGameObject = null;
			}
			if (context.OnError != null)
			{
				Dispatcher.InvokeAsync(context.OnError, error);
			}
		}
		else
		{
			ContextualizedError<object> context2 = new ContextualizedError<object>(innerException, null);
			Dispatcher.InvokeAsync(Rethrow, context2);
		}
	}

	private static void Cleanup(AssetLoaderContext assetLoaderContext)
	{
		if (assetLoaderContext.Stream != null && assetLoaderContext.Options.CloseStreamAutomatically)
		{
			assetLoaderContext.Stream.TryToDispose();
		}
		if (Application.isPlaying)
		{
			GCHelper.GetInstance().UnRegisterLoading(assetLoaderContext.Options.GCHelperCollectionInterval);
		}
	}

	private static void Rethrow<T>(ContextualizedError<T> contextualizedError)
	{
		throw contextualizedError;
	}
}
