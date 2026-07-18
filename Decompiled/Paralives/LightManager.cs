using Setting;
using UnityEngine;

public class LightManager : MonoBehaviour
{
	private Material _tempSkybox;

	private Material _originalSkybox;

	private Color _savedAmbientLightColor;

	private Material _pauseSkybox;

	private Color _pauseAmbientLightColor;

	public static LightManager Instance { get; set; }

	public void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		_originalSkybox = RenderSettings.skybox;
		_tempSkybox = new Material(RenderSettings.skybox);
		RenderSettings.skybox = _tempSkybox;
		_savedAmbientLightColor = RenderSettings.ambientSkyColor;
	}

	private void OnDestroy()
	{
		RenderSettings.skybox = _originalSkybox;
		RenderSettings.ambientSkyColor = _savedAmbientLightColor;
	}

	public void ToggleSkybox(bool isOn)
	{
		if (!isOn)
		{
			_pauseSkybox = RenderSettings.skybox;
			_pauseAmbientLightColor = RenderSettings.ambientSkyColor;
			SkyColorSetup blueSky = Settings.Get<Astronomy>().BlueSky;
			RenderSettings.skybox.SetColor("_SkyColor1", blueSky.TopColor);
			RenderSettings.skybox.SetColor("_SkyColor2", blueSky.HorizonColor);
			RenderSettings.skybox.SetColor("_SkyColor3", blueSky.BottomColor);
			RenderSettings.ambientSkyColor = blueSky.AmbientLightColor * blueSky.AmbientLightIntensity;
		}
		else
		{
			RenderSettings.skybox = _pauseSkybox;
			RenderSettings.ambientSkyColor = _pauseAmbientLightColor;
		}
	}
}
