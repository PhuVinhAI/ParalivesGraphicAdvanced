using System;

namespace TriLibCore.General;

[Serializable]
public class HumanDescription
{
	public float armStretch = 0.05f;

	public float feetSpacing;

	public bool hasTranslationDof;

	public float legStretch = 0.05f;

	public float lowerArmTwist = 0.5f;

	public float lowerLegTwist = 0.5f;

	public float upperArmTwist = 0.5f;

	public float upperLegTwist = 0.5f;
}
