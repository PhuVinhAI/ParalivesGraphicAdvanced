using UnityEngine;

namespace Setting;

public class Needs : SettingBase
{
	[Tooltip("If enabled, the needs feature is enabled. If disabled, the needs feature is disabled and all needs are hidden.")]
	[Dangerous(false, 0f)]
	public bool EnableNeedsFeature = true;

	public Need[] AllNeeds;

	[Header("Tresholds")]
	public int WarningTreshold = 4;

	[Tooltip("When a need is below Warning Treshold, it'll decay at WarningTreshold speed")]
	public float WarningMultiplier = 0.4f;

	public int CriticalTreshold = 2;

	[Tooltip("When a need is below Critical Treshold, it'll decay at CriticalMultiplier speed")]
	public float CriticalMultiplier = 0.1f;

	[Header("Colors")]
	public Color NormalColor = new Color(0.2862745f, 0.4196078f, 44f / 85f);

	public Color GreyedOutColor = new Color(0.4296471f, 0.4803589f, 44f / 85f);

	public Color WarningColor = new Color(1f, 0.64705884f, 0f);

	public Color CriticalColor = Color.red;

	public override void OnCompiled()
	{
		NeedManager.Instance.Setting = this;
	}

	public override void Start()
	{
		NeedManager.Instance.Setting = this;
	}

	public override void UpdateWhenDirty()
	{
		NeedManager.Instance.Setting = this;
	}

	public Need GetNeedByGUID(ulong GUID)
	{
		Need[] allNeeds = AllNeeds;
		foreach (Need need in allNeeds)
		{
			if (need.GUID == GUID)
			{
				return need;
			}
		}
		return null;
	}
}
