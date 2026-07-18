using UnityEngine;

namespace Setting;

[TranslatedLabel("Settings_AccessibilityOptions_")]
public class Accessibility : SettingBase
{
	[Header("Interface")]
	[Slider(25f, 100f)]
	[Round(0)]
	public float UIScale = 80f;

	public bool RightClickClosesCurrentUIWindow = true;

	[Slider(0f, 2f)]
	[Round(1)]
	public float ShowTooltipDelayMouse;

	[Header("Effects")]
	[SettingItemReference(typeof(PostProcessingPresets), "AllPostProcessingPresets", false)]
	public ulong DefaultPostProcessingPreset;

	[Slider(0f, 2f)]
	[Round(1)]
	public float CameraShakeIntensity = 1f;

	[Slider(0f, 200f)]
	[Round(0)]
	public float FoliageMovementIntensity = 100f;

	[SettingItemReference(typeof(FreeCamera), "ItemFadingPresets", false)]
	public ulong ItemFading;

	private float _lastUIScale;

	public override void Start()
	{
		if (_lastUIScale == 0f)
		{
			_lastUIScale = UIScale;
		}
	}

	public override void UpdateWhenDirty()
	{
		PostProcessingManager.Instance.AddFilter(DefaultPostProcessingPreset, isOnlyFilter: true);
		_lastUIScale = 0f;
		Update();
	}

	public override void Update()
	{
		if (UIScale == _lastUIScale || Input.GetMouseButton(0))
		{
			return;
		}
		HybridReferences.Instance.UIManagerCommon.InitializeUIScale(UIScale * 0.01f);
		foreach (Player player in PlayerManager.Instance.Players)
		{
			PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).UIManager.InitializeUIScale(UIScale * 0.01f);
		}
		_lastUIScale = UIScale;
	}
}
