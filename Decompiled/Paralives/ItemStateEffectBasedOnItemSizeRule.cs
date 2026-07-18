using System;
using UnityEngine.Animations;

[Serializable]
public class ItemStateEffectBasedOnItemSizeRule : StateEffectRule
{
	public ComparaisonOperator Rule;

	public float ComparaisonValue;

	public Axis Axis;
}
