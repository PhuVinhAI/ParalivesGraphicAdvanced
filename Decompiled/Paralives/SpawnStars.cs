using Setting;
using UnityEngine;

public class SpawnStars : ParaSystemBase
{
	public override void Update()
	{
		if (AstronomyManager.Instance.StarVisuals.Count > 0)
		{
			return;
		}
		Star[] starsInWorld = Settings.Get<Astronomy>().StarsInWorld;
		foreach (Star star in starsInWorld)
		{
			StarVisual starVisual = AstronomyManager.Instance.CreateStar(star);
			Mesh mesh = AssetManager.Instance.GetMesh(star.MeshGUID);
			Surface surfaceByGUID = Settings.Get<Surfaces>().GetSurfaceByGUID(star.SurfaceGUID);
			if (surfaceByGUID != null)
			{
				ShaderDefiner shaderDefiner = surfaceByGUID.ShaderDefiner;
				Material material = new Material(MaterialCreationUtils.GetReferenceMaterial(shaderDefiner.ShaderType, ZoneDefinition.None, shaderDefiner.ShaderLightingMethod, shaderDefiner.RenderOnTop, shaderDefiner.Transparent));
				Color value = star.Up.EmissionColor * star.Up.EmissionIntensity;
				material.SetColor("_EmissionColor", value);
				material.EnableKeyword("_EMISSION");
				material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
				starVisual.MeshRenderer.material = material;
			}
			starVisual.MeshFilter.mesh = mesh;
			starVisual.Transform.localScale = Vector3.one * star.Size;
			if (star.ShadowStrength > 0f)
			{
				starVisual.Light.shadows = LightShadows.Soft;
				starVisual.Light.shadowStrength = star.ShadowStrength;
			}
		}
	}
}
