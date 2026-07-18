using System;
using TriLibCore.General;
using UnityEngine;

namespace TriLibCore.Interfaces;

public interface IMaterial : IObject
{
	MaterialShadingSetup MaterialShadingSetup { get; }

	int Index { get; set; }

	[Obsolete("Autodesk Interactive materials are deprecated.")]
	bool IsAutodeskInteractive { get; }

	bool Processing { get; set; }

	bool Processed { get; set; }

	bool UsesAlpha { get; }

	float GetFloatValue(string propertyName);

	float GetGenericFloatValue(GenericMaterialProperty materialProperty);

	int GetIntValue(string propertyName);

	int GetGenericIntValue(GenericMaterialProperty materialProperty);

	string GetStringValue(string propertyName);

	string GetGenericStringValue(GenericMaterialProperty materialProperty);

	Vector3 GetVector3Value(string propertyName);

	Vector3 GetGenericVector3Value(GenericMaterialProperty materialProperty);

	Vector4 GetVector4Value(string propertyName);

	Vector4 GetGenericVector4Value(GenericMaterialProperty materialProperty);

	Color GetColorValue(string propertyName);

	Color GetGenericColorValue(GenericMaterialProperty materialProperty);

	ITexture GetTextureValue(string propertyName);

	ITexture GetGenericTextureValue(GenericMaterialProperty materialProperty);

	void AddProperty(string propertyName, object propertyValue, bool isTexture);

	string GetGenericPropertyName(GenericMaterialProperty genericMaterialProperty);

	Color GetGenericColorValueMultiplied(GenericMaterialProperty genericMaterialProperty, MaterialMapperContext materialMapperContext = null);

	float GetGenericFloatValueMultiplied(GenericMaterialProperty genericMaterialProperty, MaterialMapperContext materialMapperContext = null);

	bool HasProperty(string propertyName);

	bool PostProcessTexture(TextureLoadingContext textureLoadingContext);

	bool ApplyOffsetAndScale(TextureLoadingContext textureLoadingContext);
}
