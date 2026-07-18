using System;
using System.Collections.Generic;
using UnityEngine;

namespace TriLibCore.Fbx;

public class FBXAnimationCurve : FBXObject
{
	public const int eTangentAuto = 256;

	public const int eTangentTCB = 512;

	public const int eTangentUser = 1024;

	public const int eTangentGenericBreak = 2048;

	public const int eTangentBreak = 3072;

	public const int eTangentAutoBreak = 2304;

	public const int eTangentGenericClamp = 4096;

	public const int eTangentGenericTimeIndependent = 8192;

	public const int eTangentGenericClampProgressive = 24576;

	public const int eInterpolationConstant = 2;

	public const int eInterpolationLinear = 4;

	public const int eInterpolationCubic = 8;

	public const int eConstant = 1;

	public const int eRepetition = 2;

	public const int eMirrorRepetition = 3;

	public const int eKeepSlope = 4;

	public const int eWeightedNone = 0;

	public const int eWeightedRight = 16777216;

	public const int eWeightedNextLeft = 33554432;

	public const int eWeightedAll = 50331648;

	public const int eConstantStandard = 0;

	public const int eConstantNext = 256;

	public const int eRightSlope = 0;

	public const int eNextLeftSlope = 1;

	public const int eWeights = 2;

	public const int eRightWeight = 2;

	public const int eNextLeftWeight = 3;

	public const int eVelocity = 4;

	public const int eRightVelocity = 4;

	public const int eNextLeftVelocity = 5;

	public const int eTCBTension = 0;

	public const int eTCBContinuity = 1;

	public const int eTCBBias = 2;

	public const int LeftTangentIndex = 0;

	public const int RightTangentIndex = 1;

	public const int LeftWeightIndex = 2;

	public const int RightWeightIndex = 3;

	public object Default;

	public IList<long> KeyTimes;

	public IList<float> KeyValues;

	public IList<int> KeyAttrRefCounts;

	public IList<float> KeyAttrDataValues;

	public IList<int> KeyFlags;

	public int PreExtrapolationType;

	public int PreExtrapolationRepetition;

	public int PostExtrapolationType;

	public int PostExtrapolationRepetition;

	public FBXAnimationCurveNodeBinding AnimationCurveNodeBinding;

	public FBXNode Node;

	private IList<Vector4> _keyTangents;

	private bool _initialized;

	private int _lastIndex;

	private readonly byte[] _bytesFloat = new byte[4];

	private unsafe byte[] GetBytesFloat(float value, int offset)
	{
		byte[] bytesFloat = _bytesFloat;
		fixed (byte* ptr = &bytesFloat[offset])
		{
			*(float*)ptr = value;
		}
		return bytesFloat;
	}

	public FBXAnimationCurve(FBXDocument document, string name, long objectId, string objectClass)
		: base(document, name, objectId, objectClass)
	{
		base.ObjectType = FBXObjectType.AnimationCurve;
		if (objectId > -1)
		{
			LoadDefinition();
		}
	}

	public void Initialize()
	{
		if (!_initialized)
		{
			_keyTangents = new Vector4[KeyTimes.Count];
			int attrIndex = 0;
			int attrElementIndex = 0;
			for (int i = 0; i < KeyTimes.Count; i++)
			{
				ProcessCurveAttr(i, ref attrIndex, ref attrElementIndex);
			}
			_initialized = true;
		}
	}

	public sealed override void LoadDefinition()
	{
		if (base.Document.AnimationCurveDefinition != null)
		{
			Default = base.Document.AnimationCurveDefinition.Default;
		}
	}

	public void GetKeyframe(int keyIndex, out float keyTime, out float keyValue, out Vector4 tangents)
	{
		tangents = _keyTangents[keyIndex];
		keyTime = base.Document.ConvertFromFBXTime(KeyTimes[keyIndex]);
		keyValue = KeyValues[keyIndex];
	}

	public void GetKeyframe(long time, out float keyTime, out float keyValue, out Vector4 tangents)
	{
		while (_lastIndex != KeyTimes.Count - 1 && KeyTimes[_lastIndex] < time)
		{
			_lastIndex++;
		}
		GetKeyframe(_lastIndex, out keyTime, out keyValue, out tangents);
	}

	private void GetTwoKeyframes(long time, out float keyTimeA, out float keyValueA, out Vector4 tangentsA, out float keyTimeB, out float keyValueB, out Vector4 tangentsB)
	{
		while (_lastIndex != KeyTimes.Count - 1 && KeyTimes[_lastIndex] <= time)
		{
			_lastIndex++;
		}
		GetKeyframe((_lastIndex > 0) ? (_lastIndex - 1) : _lastIndex, out keyTimeA, out keyValueA, out tangentsA);
		GetKeyframe(_lastIndex, out keyTimeB, out keyValueB, out tangentsB);
	}

	public float Evaluate(long time, out float keyTime)
	{
		keyTime = base.Document.ConvertFromFBXTime(time);
		GetTwoKeyframes(time, out var keyTimeA, out var keyValueA, out var tangentsA, out var keyTimeB, out var keyValueB, out var tangentsB);
		return Evaluate(keyTimeA, keyTimeB, keyValueA, keyValueB, tangentsA, tangentsB, base.Document.ConvertFromFBXTime(time));
	}

	private static float Evaluate(float keyTimeA, float keyTimeB, float keyValueA, float keyValueB, Vector4 tangentsA, Vector4 tangentsB, float time)
	{
		if (float.IsInfinity(tangentsA[1]))
		{
			if (!(time >= keyTimeA))
			{
				return keyValueB;
			}
			return keyValueA;
		}
		if (float.IsInfinity(tangentsB[0]))
		{
			if (!(time >= keyTimeB))
			{
				return keyValueA;
			}
			return keyValueB;
		}
		float num = Mathf.InverseLerp(keyTimeA, keyTimeB, time);
		float num2 = keyTimeB - keyTimeA;
		float num3 = tangentsA[1] * num2;
		float num4 = tangentsB[0] * num2;
		float num5 = num * num;
		float num6 = num5 * num;
		float num7 = 2f * num6 - 3f * num5 + 1f;
		float num8 = num6 - 2f * num5 + num;
		float num9 = num6 - num5;
		float num10 = -2f * num6 + 3f * num5;
		return num7 * keyValueA + num8 * num3 + num9 * num4 + num10 * keyValueB;
	}

	private void ProcessCurveAttr(int keyIndex, ref int attrIndex, ref int attrElementIndex)
	{
		int num = KeyAttrRefCounts[attrIndex];
		if (attrElementIndex++ >= num)
		{
			attrIndex++;
			attrElementIndex = 0;
		}
		int num2 = KeyFlags[attrIndex];
		int num3 = num2 & 0xF;
		int num4 = num2 & 0xF00;
		int num5 = num2 & 0xF000;
		int num6 = num2 & 0xF00;
		int num7 = num2 & 0xF000000;
		int num8 = attrIndex * 4;
		float curveAttr = GetCurveAttr(num8);
		float curveAttr2 = GetCurveAttr(num8 + 1);
		float curveAttr3 = GetCurveAttr(num8 + 2);
		byte[] bytesFloat = GetBytesFloat(curveAttr3, 0);
		float value = (float)BitConverter.ToInt16(bytesFloat, 0) / 10000f;
		float value2 = (float)BitConverter.ToInt16(bytesFloat, 2) / 10000f;
		Vector4 value3 = _keyTangents[keyIndex];
		if (num3 == 2)
		{
			switch (num6)
			{
			case 0:
				value3[1] = float.PositiveInfinity;
				break;
			case 256:
				if (keyIndex > 0)
				{
					Vector4 value4 = _keyTangents[keyIndex - 1];
					value4[0] = float.PositiveInfinity;
					_keyTangents[keyIndex - 1] = value4;
				}
				break;
			}
		}
		else if (num4 == 256 || num4 == 2304)
		{
			if (num5 == 24576)
			{
				if (keyIndex != 0 && keyIndex != KeyTimes.Count - 1)
				{
					if ((KeyValues[keyIndex - 1] < KeyValues[keyIndex] && KeyValues[keyIndex] < KeyValues[keyIndex + 1]) || (KeyValues[keyIndex + 1] < KeyValues[keyIndex] && KeyValues[keyIndex] < KeyValues[keyIndex - 1]))
					{
						value3[0] = Mathf.Sqrt((KeyValues[keyIndex - 1] - KeyValues[keyIndex]) * (KeyValues[keyIndex] - KeyValues[keyIndex + 1])) * 2f / base.Document.ConvertFromFBXTime(KeyTimes[keyIndex + 1] - KeyTimes[keyIndex - 1]);
					}
					else
					{
						value3[0] = 0f;
					}
					if (num4 == 256)
					{
						value3[1] = value3[0];
					}
				}
			}
			else
			{
				if (keyIndex > 0)
				{
					float num9 = KeyValues[keyIndex] - KeyValues[keyIndex - 1];
					float num10 = base.Document.ConvertFromFBXTime(KeyTimes[keyIndex] - KeyTimes[keyIndex - 1]);
					float value5 = num9 / num10;
					value3[0] = value5;
				}
				if (keyIndex < KeyTimes.Count - 1)
				{
					float num11 = KeyValues[keyIndex + 1] - KeyValues[keyIndex];
					float num12 = base.Document.ConvertFromFBXTime(KeyTimes[keyIndex + 1] - KeyTimes[keyIndex]);
					float value6 = num11 / num12;
					value3[1] = value6;
				}
				if (num4 == 256)
				{
					float value7 = (value3[0] = (value3[0] + value3[1]) / 2f);
					value3[1] = value7;
				}
			}
		}
		else
		{
			value3[1] = curveAttr;
			if (keyIndex < KeyTimes.Count - 1)
			{
				Vector4 value8 = _keyTangents[keyIndex + 1];
				value8[0] = curveAttr2;
				_keyTangents[keyIndex + 1] = value8;
			}
		}
		if (num7 == 50331648 || num7 == 16777216)
		{
			value3[3] = value;
		}
		else
		{
			value3[3] = 1f / 3f;
		}
		if (keyIndex < KeyTimes.Count - 1)
		{
			if (num7 == 50331648 || num7 == 33554432)
			{
				Vector4 value9 = _keyTangents[keyIndex + 1];
				value9[2] = value2;
				_keyTangents[keyIndex + 1] = value9;
			}
			else
			{
				Vector4 value10 = _keyTangents[keyIndex + 1];
				value10[2] = 1f / 3f;
				_keyTangents[keyIndex + 1] = value10;
			}
		}
		_keyTangents[keyIndex] = value3;
	}

	private float GetCurveAttr(int index)
	{
		if (index < KeyAttrDataValues.Count)
		{
			return KeyAttrDataValues[index];
		}
		return 0f;
	}
}
