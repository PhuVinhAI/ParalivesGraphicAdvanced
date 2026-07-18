using System.Collections.Generic;

namespace TriLibCore.Ply;

public class PlyElement
{
	public readonly Dictionary<string, PlyProperty> Properties = new Dictionary<string, PlyProperty>();

	public int Count;

	public List<List<PlyValue>> Data;

	public PlyProperty GetProperty(string propertyName)
	{
		if (Properties.TryGetValue(propertyName, out var value))
		{
			return value;
		}
		return null;
	}

	public int GetListIndex(PlyListProperty property, int elementIndex)
	{
		if (elementIndex < Data.Count)
		{
			return PlyValue.GetIntValue(Data[elementIndex][property.Offset], PlyPropertyType.Int);
		}
		return 0;
	}

	public int GetPropertyIntValue(PlyProperty property, int elementIndex)
	{
		if (elementIndex < Data.Count)
		{
			return PlyValue.GetIntValue(Data[elementIndex][property.Offset], property);
		}
		return 0;
	}

	public float GetPropertyFloatValue(PlyProperty property, int elementIndex)
	{
		if (elementIndex < Data.Count)
		{
			return PlyValue.GetFloatValue(Data[elementIndex][property.Offset], property);
		}
		return 0f;
	}

	public int GetPropertyIntValue(string propertyName, int elementIndex)
	{
		if (Properties.TryGetValue(propertyName, out var value) && elementIndex < Data.Count)
		{
			return PlyValue.GetIntValue(Data[elementIndex][value.Offset], value);
		}
		return 0;
	}

	public float GetPropertyFloatValue(string propertyName, int elementIndex)
	{
		if (Properties.TryGetValue(propertyName, out var value) && elementIndex < Data.Count)
		{
			return PlyValue.GetFloatValue(Data[elementIndex][value.Offset], value);
		}
		return 0f;
	}

	public PlyValue GetPropertyValue(string propertyName, int elementIndex)
	{
		if (Properties.TryGetValue(propertyName, out var value) && elementIndex < Data.Count)
		{
			return Data[elementIndex][value.Offset];
		}
		return default(PlyValue);
	}
}
