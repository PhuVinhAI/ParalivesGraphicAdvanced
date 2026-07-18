public class ShaderDefinerSetter : SetterAdHoc
{
	public ShaderDefinerSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetShaderType(ShaderType shaderType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ShaderType", typeof(ShaderType), -1, 0uL));
		Setter.SetFieldValue(shaderType);
	}

	public void SetShaderLightingMethod(ShaderLightingMethod shaderLightingMethod)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ShaderLightingMethod", typeof(ShaderLightingMethod), -1, 0uL));
		Setter.SetFieldValue(shaderLightingMethod);
	}

	public void SetRenderOnTop(bool renderOnTop)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RenderOnTop", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(renderOnTop);
	}

	public void SetTransparent(bool transparent)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Transparent", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(transparent);
	}
}
