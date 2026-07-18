using UnityEngine;

namespace Setting;

public class Emotions : SettingBase
{
	public Emotion[] AllEmotions;

	[Header("Cooldown")]
	[Minutes(true)]
	[Tooltip("Used to prevent other wants stemming from the same emotion to be offered until the cooldown has passed")]
	public float DefaultEmotionBasedWantOfferCooldown = 180f;

	[Header("Visuals")]
	public Color PositiveEmotionColor = new Color(0.1686275f, 0.6156863f, 0.882353f);

	public Color NegativeEmotionColor = new Color(0.9960785f, 0.3568628f, 0.3490196f);

	public Vector2 RandomEmotionAngleRange = new Vector2(-4f, 4f);

	public float EmotionSpacingAnimationSpeed = 5f;

	public Emotion GetEmotionByGUID(ulong GUID)
	{
		Emotion[] allEmotions = AllEmotions;
		foreach (Emotion emotion in allEmotions)
		{
			if (emotion.GUID == GUID)
			{
				return emotion;
			}
		}
		return null;
	}
}
