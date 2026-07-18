using System;

[Serializable]
public class ShaderDefiner
{
	public ShaderType ShaderType = ShaderType.GrayMask;

	public ShaderLightingMethod ShaderLightingMethod;

	public bool RenderOnTop;

	public bool Transparent;
}
