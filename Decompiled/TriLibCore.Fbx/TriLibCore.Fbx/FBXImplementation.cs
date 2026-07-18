using TriLibCore.General;

namespace TriLibCore.Fbx;

public class FBXImplementation : FBXObject
{
	public string ShaderLanguage;

	public int ShaderLanguageVersion;

	public string RenderAPI;

	public string RootBindingName;

	public FBXBindingTable BindingTable;

	public FBXImplementation(FBXDocument document, string name, long objectId, string objectClass)
		: base(document, name, objectId, objectClass)
	{
		base.ObjectType = FBXObjectType.Implementation;
		if (objectId > -1)
		{
			LoadDefinition();
		}
	}

	public string GetGenericPropertyName(FBXMaterial material, GenericMaterialProperty genericMaterialProperty)
	{
		if (BindingTable != null)
		{
			switch (genericMaterialProperty)
			{
			case GenericMaterialProperty.DiffuseColor:
			{
				if (BindingTable.Entries.TryGetValue("baseColor", out var value3))
				{
					return value3;
				}
				break;
			}
			case GenericMaterialProperty.DiffuseMap:
			{
				if (BindingTable.Entries.TryGetValue("baseColor", out var value7) && material.GetTextureValue(value7 + "Tex") != null)
				{
					return value7 + "Tex";
				}
				break;
			}
			case GenericMaterialProperty.SpecularColor:
			{
				if (BindingTable.Entries.TryGetValue("specularColor", out var value9))
				{
					return value9;
				}
				break;
			}
			case GenericMaterialProperty.SpecularMap:
			{
				if (BindingTable.Entries.TryGetValue("specularColor", out var value10) && material.GetTextureValue(value10 + "Tex") != null)
				{
					return value10 + "Tex";
				}
				break;
			}
			case GenericMaterialProperty.DisplacementMap:
			{
				if (BindingTable.Entries.TryGetValue("transmission", out var value5) && material.GetTextureValue(value5 + "Tex") != null)
				{
					return value5 + "Tex";
				}
				break;
			}
			case GenericMaterialProperty.EmissionColor:
			{
				if (BindingTable.Entries.TryGetValue("emissionColor", out var value2))
				{
					return value2;
				}
				break;
			}
			case GenericMaterialProperty.EmissionMap:
			{
				if (BindingTable.Entries.TryGetValue("emissionColor", out var value8) && material.GetTextureValue(value8 + "Tex") != null)
				{
					return value8 + "Tex";
				}
				break;
			}
			case GenericMaterialProperty.Metallic:
			{
				if (BindingTable.Entries.TryGetValue("metalness", out var value6))
				{
					return value6;
				}
				break;
			}
			case GenericMaterialProperty.Glossiness:
			{
				if (BindingTable.Entries.TryGetValue("specularRoughness", out var value4))
				{
					return value4;
				}
				break;
			}
			case GenericMaterialProperty.MetallicMap:
			{
				if (BindingTable.Entries.TryGetValue("metalness", out var value) && material.GetTextureValue(value + "Tex") != null)
				{
					return value + "Tex";
				}
				break;
			}
			}
		}
		return null;
	}
}
