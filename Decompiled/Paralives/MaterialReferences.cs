using System;
using System.Collections.Generic;
using UnityEngine;

public class MaterialReferences : MonoBehaviour
{
	[Serializable]
	public class MaterialDefinition
	{
		[HideInInspector]
		public string key;

		public ShaderDefiner ShaderDefiner;

		public ZoneDefinition ZoneDefinition;

		public bool IsFloor;

		public bool IsWall;

		public bool HasPattern;

		public MaterialDefinition(ShaderType shaderType = ShaderType.Simple, ZoneDefinition zoneDefinition = ZoneDefinition.None, ShaderLightingMethod shaderLightingMethod = ShaderLightingMethod.Lit, bool isRenderOnTop = false, bool isTransparent = false, bool isFloor = false, bool isWall = false, bool hasPattern = false)
		{
			ShaderDefiner = new ShaderDefiner();
			ShaderDefiner.ShaderType = shaderType;
			ZoneDefinition = zoneDefinition;
			ShaderDefiner.ShaderLightingMethod = shaderLightingMethod;
			ShaderDefiner.RenderOnTop = isRenderOnTop;
			ShaderDefiner.Transparent = isTransparent;
			IsFloor = isFloor;
			IsWall = isWall;
			HasPattern = hasPattern;
		}

		public override int GetHashCode()
		{
			int shaderType = (int)ShaderDefiner.ShaderType;
			int zoneDefinition = (int)ZoneDefinition;
			int shaderLightingMethod = (int)ShaderDefiner.ShaderLightingMethod;
			int num = (ShaderDefiner.RenderOnTop ? 1 : 0);
			int num2 = (ShaderDefiner.Transparent ? 1 : 0);
			int num3 = (IsFloor ? 1 : 0);
			int num4 = (HasPattern ? 1 : 0);
			int num5 = (IsWall ? 1 : 0);
			return 31 * (31 * (31 * (31 * (31 * (31 * (31 * shaderType + zoneDefinition) + shaderLightingMethod) + num) + num2) + num3) + num4) + num5;
		}

		public override bool Equals(object obj)
		{
			MaterialDefinition materialDefinition = obj as MaterialDefinition;
			return (byte)(1u & ((ShaderDefiner.ShaderType == materialDefinition.ShaderDefiner.ShaderType) ? 1u : 0u) & ((ZoneDefinition == materialDefinition.ZoneDefinition) ? 1u : 0u) & ((ShaderDefiner.ShaderLightingMethod == materialDefinition.ShaderDefiner.ShaderLightingMethod) ? 1u : 0u) & ((ShaderDefiner.RenderOnTop == materialDefinition.ShaderDefiner.RenderOnTop) ? 1u : 0u) & ((ShaderDefiner.Transparent == materialDefinition.ShaderDefiner.Transparent) ? 1u : 0u) & ((IsFloor == materialDefinition.IsFloor) ? 1u : 0u) & ((IsWall == materialDefinition.IsWall) ? 1u : 0u) & ((HasPattern == materialDefinition.HasPattern) ? 1u : 0u)) != 0;
		}
	}

	[Serializable]
	public class MaterialDictionaryDefinition : MaterialDefinition
	{
		public Material Material;
	}

	[Serializable]
	public class OutlineMaterial
	{
		public Material CharacterHover;

		public Material ItemHover;

		public Material ItemIllegal;

		public Material ItemSelected;

		public Material PlatformHover;

		public Material PlatformIllegal;

		public Material PlatformSelected;

		public Material ItemUsedToCreateAlignment;

		public Material WallUsedToCreateAlignment;
	}

	public MaterialDictionaryDefinition[] MaterialDictionaryDefinitions;

	public OutlineMaterial OutlineMaterials;

	public Dictionary<MaterialDefinition, Material> MaterialDictionary;

	public static MaterialReferences Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
		MaterialDictionary = new Dictionary<MaterialDefinition, Material>();
		MaterialDictionaryDefinition[] materialDictionaryDefinitions = MaterialDictionaryDefinitions;
		foreach (MaterialDictionaryDefinition materialDictionaryDefinition in materialDictionaryDefinitions)
		{
			if (MaterialDictionary.ContainsKey(materialDictionaryDefinition))
			{
				Debug.LogError("MaterialDictionnary duplicate detected: " + materialDictionaryDefinition.ShaderDefiner.ShaderType.ToString() + " " + materialDictionaryDefinition.ShaderDefiner.ShaderLightingMethod);
			}
			MaterialDictionary.Add(materialDictionaryDefinition, materialDictionaryDefinition.Material);
		}
	}

	private void OnValidate()
	{
		MaterialDictionaryDefinition[] materialDictionaryDefinitions = MaterialDictionaryDefinitions;
		foreach (MaterialDictionaryDefinition materialDictionaryDefinition in materialDictionaryDefinitions)
		{
			string text = materialDictionaryDefinition.ShaderDefiner.ShaderType.ToString() + " " + materialDictionaryDefinition.ShaderDefiner.ShaderLightingMethod;
			if (materialDictionaryDefinition.ZoneDefinition != ZoneDefinition.None)
			{
				text = text + " " + materialDictionaryDefinition.ZoneDefinition;
			}
			if (materialDictionaryDefinition.HasPattern)
			{
				text += " Patterned";
			}
			if (materialDictionaryDefinition.IsFloor)
			{
				text += " Floor";
			}
			if (materialDictionaryDefinition.ShaderDefiner.RenderOnTop)
			{
				text += " RenderedOnTop";
			}
			if (materialDictionaryDefinition.ShaderDefiner.Transparent)
			{
				text += " Transparent";
			}
			if (materialDictionaryDefinition.IsWall)
			{
				text += " Wall";
			}
			materialDictionaryDefinition.key = text;
		}
	}
}
