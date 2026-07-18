using System;

namespace Paralives.UIAnimations;

[Serializable]
public class ValueAnimationInfo
{
	public ValueInfo StartValue = new ValueInfo();

	public ValueInfo EndValue = new ValueInfo();
}
