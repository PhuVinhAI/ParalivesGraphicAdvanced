using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class ItemObjectLight : ItemObjectComponent
{
	public LightType LightType = LightType.Point;

	public LightColorMethod LightColorMethod;

	[VisibilityBasedOnEnumField("LightColorMethod", 1, false, false)]
	public Color LightColor = Color.white;

	public float Range = 1f;

	public float Intensity = 1f;

	[VisibilityBasedOnEnumField("LightType", 0, false, false)]
	public float Angle = 45f;

	public Light Light { get; private set; }

	private void OnDestroy()
	{
		ItemManager.Instance.Lights.Remove(this);
	}

	private void Awake()
	{
		if (Light == null)
		{
			Light = base.gameObject.GetOrAddComponent<Light>();
		}
		ItemManager.Instance.Lights.Add(this);
	}

	public void Refresh()
	{
		if (Light == null)
		{
			Awake();
		}
		Light.type = LightType;
		if (LightColorMethod == LightColorMethod.Fixed)
		{
			Light.color = LightColor;
		}
		Light.range = Range;
		Light.intensity = Intensity;
		Light.spotAngle = Angle;
		Light.innerSpotAngle = Angle / 2f;
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectLight:");
		if (LightType != LightType.Point)
		{
			yaml.AppendLine(" LightType:" + LightType);
		}
		if (LightColorMethod != LightColorMethod.BySwatch)
		{
			yaml.AppendLine(" LightColorMethod:" + LightColorMethod);
		}
		if (LightColor != Color.white)
		{
			yaml.AppendLine(" LightColor:" + LightColor.ToString());
		}
		if (Range != 1f)
		{
			yaml.AppendLine(" Range:" + Range);
		}
		if (Intensity != 1f)
		{
			yaml.AppendLine(" Intensity:" + Intensity);
		}
		if (Angle != 1f)
		{
			yaml.AppendLine(" Angle:" + Angle);
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " LightType")
			{
				LightType = EnumService.Parse<LightType>(base.Value);
			}
			if (text == " LightColorMethod")
			{
				LightColorMethod = EnumService.Parse<LightColorMethod>(base.Value);
			}
			if (text == " LightColor")
			{
				Put(ref LightColor);
			}
			if (text == " Range")
			{
				Put(ref Range);
			}
			if (text == " Intensity")
			{
				Put(ref Intensity);
			}
			if (text == " Angle")
			{
				Put(ref Angle);
			}
		}
	}
}
