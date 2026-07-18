using UnityEngine;
using UnityEngine.Rendering;

public class CharacterSelectionObject : MonoBehaviour
{
	public MeshRenderer Renderer;

	public MeshFilter Filter;

	private ulong _meshGUID;

	private ShaderType _shaderType;

	private ShaderLightingMethod _lightingMethod;

	private bool _renderOnTop;

	private bool _transparent;

	private ulong _textureGUID;

	public void Init()
	{
		Renderer = base.gameObject.AddComponent<MeshRenderer>();
		Filter = base.gameObject.AddComponent<MeshFilter>();
		Renderer.shadowCastingMode = ShadowCastingMode.Off;
		Renderer.receiveShadows = false;
	}

	public void SetMesh(ulong meshGUID)
	{
		if (_meshGUID != meshGUID)
		{
			_meshGUID = meshGUID;
			Filter.mesh = AssetManager.Instance.GetMesh(meshGUID);
		}
	}

	public void SetShader(ShaderType shaderType, ShaderLightingMethod lightingMethod, bool renderOnTop, bool transparent, ulong textureGUID)
	{
		if (_renderOnTop != renderOnTop || _lightingMethod != lightingMethod || _shaderType != shaderType || _transparent != transparent || _textureGUID != textureGUID)
		{
			_shaderType = shaderType;
			_renderOnTop = renderOnTop;
			_lightingMethod = lightingMethod;
			_transparent = transparent;
			_textureGUID = textureGUID;
			Renderer.material = MaterialBuilder.Init().WithShaderDefiner(new ShaderDefiner
			{
				RenderOnTop = renderOnTop,
				ShaderLightingMethod = lightingMethod,
				ShaderType = shaderType,
				Transparent = transparent
			}).BuildNew();
			Renderer.material.mainTexture = AssetManager.Instance.GetTexture(textureGUID);
		}
	}
}
