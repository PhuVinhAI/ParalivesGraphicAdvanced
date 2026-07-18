using System.Collections.Generic;

namespace Setting;

[GenerateSettingAPI]
public class Moldings : SettingBase
{
	public MoldingElement[] AllMoldings;

	private Dictionary<ulong, MoldingElement> _dictionary = new Dictionary<ulong, MoldingElement>();

	public override void Start()
	{
		RefreshDictionary();
	}

	public override void OnCompiled()
	{
		RefreshDictionary();
	}

	public override void UpdateWhenDirty()
	{
		RefreshDictionary();
	}

	private void RefreshDictionary()
	{
		_dictionary.Clear();
		MoldingElement[] allMoldings = AllMoldings;
		foreach (MoldingElement moldingElement in allMoldings)
		{
			if (!_dictionary.ContainsKey(moldingElement.GUID))
			{
				_dictionary.Add(moldingElement.GUID, moldingElement);
			}
		}
	}

	public MoldingElement GetMoldingByGUID(ulong guid)
	{
		if (_dictionary.ContainsKey(guid))
		{
			return _dictionary[guid];
		}
		return null;
	}

	public (MoldingElement molding, int index) GetMoldingAndIndexByGUID(ulong GUID)
	{
		for (int i = 0; i < AllMoldings.Length; i++)
		{
			if (AllMoldings[i].GUID == GUID)
			{
				return (molding: AllMoldings[i], index: i);
			}
		}
		return (molding: null, index: -1);
	}
}
