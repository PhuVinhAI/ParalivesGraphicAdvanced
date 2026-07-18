using Setting;
using UnityEngine;

public class SkinLayerPlane : MonoBehaviour
{
	public MeshRenderer MeshRenderer;

	private Material _material;

	private ShaderType _currentShaderType;

	public void Init(SkinLayer skinLayer)
	{
		if (_material != null)
		{
			Object.Destroy(_material);
		}
		_currentShaderType = skinLayer.ShaderType;
		_material = MaterialBuilder.Init().WithShaderType(_currentShaderType).WithColors(skinLayer.Colors)
			.WithColorZoneDefinition((_currentShaderType == ShaderType.NonRecolorable || skinLayer.Colors.Length > 1) ? ZoneDefinition.ColorZoneMapOld : ZoneDefinition.None)
			.WithLightingMethod(ShaderLightingMethod.Unlit)
			.IsTransparent()
			.WithPatternTexture(skinLayer.PatternTexture, skinLayer.PatternTiling)
			.BuildNew();
		MeshRenderer.material = _material;
		base.transform.localPosition = new Vector3(skinLayer.Position.x, skinLayer.Position.y, skinLayer.ZOrder);
		base.transform.localScale = new Vector3(skinLayer.Scale.x, skinLayer.Scale.y, 1f);
		base.transform.localEulerAngles = new Vector3(0f, 0f, skinLayer.Rotation);
		_material.mainTexture = ((skinLayer.DebugTexture == null) ? skinLayer.Texture : skinLayer.DebugTexture);
		if (_currentShaderType == ShaderType.Skin)
		{
			Color color = skinLayer.Colors[0];
			Color color2 = ((skinLayer.Colors.Length > 1) ? skinLayer.Colors[1] : color);
			Color value = ((skinLayer.Colors.Length > 2) ? skinLayer.Colors[2] : color2);
			Color value2 = ((skinLayer.Colors.Length > 3) ? skinLayer.Colors[3] : color);
			_material.SetColor("_HighlightColor", color2);
			_material.SetColor("_ShadowColor", value);
			_material.SetColor("_BlushColor", value2);
		}
		if (skinLayer.MaskTexture != 0L)
		{
			_material.SetTexture("_MaskTexture", AssetManager.Instance.GetTexture(skinLayer.MaskTexture));
		}
		else
		{
			_material.SetTexture("_MaskTexture", null);
		}
		if (skinLayer.PatternTexture != 0L)
		{
			Patterns patterns = Settings.Get<Patterns>();
			_material.SetTexture("_PatternMask", AssetManager.Instance.GetTexture(skinLayer.PatternTexture));
			_material.SetVector("_PatternTiling", skinLayer.PatternTiling);
			if (skinLayer.MaskTexture == 0L)
			{
				_material.SetTexture("_MaskTexture", AssetManager.Instance.GetTexture(patterns.GetPatternByGUID(patterns.DefaultPattern).TextureGUID));
			}
		}
		else
		{
			_material.SetTexture("_PatternMask", null);
		}
		_material.SetFloat("_OverrideAlpha", skinLayer.Opacity);
		if (skinLayer.Colors.Length != 0)
		{
			_material.SetColor("_Color", skinLayer.Colors[0]);
		}
		if (skinLayer.Colors.Length > 1)
		{
			_material.SetColor("_Color2", skinLayer.Colors[1]);
		}
		if (skinLayer.Colors.Length > 2)
		{
			_material.SetColor("_Color3", skinLayer.Colors[2]);
		}
		if (skinLayer.Colors.Length > 3)
		{
			_material.SetColor("_Color4", skinLayer.Colors[3]);
		}
	}

	private void OnDestroy()
	{
		if (_material != null)
		{
			Object.Destroy(_material);
		}
	}
}
