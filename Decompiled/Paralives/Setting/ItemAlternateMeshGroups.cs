using System.Collections.Generic;

namespace Setting;

public class ItemAlternateMeshGroups : SettingBase
{
	public AlternateMeshGroup[] AlternateMeshGroups;

	private Dictionary<ulong, AlternateMeshGroup> _dictionary = new Dictionary<ulong, AlternateMeshGroup>();

	public override void Start()
	{
		FillDictionary();
	}

	public override void OnCompiled()
	{
		FillDictionary();
	}

	public override void UpdateWhenDirty()
	{
		FillDictionary();
	}

	private void FillDictionary()
	{
		_dictionary.Clear();
		AlternateMeshGroup[] alternateMeshGroups = AlternateMeshGroups;
		foreach (AlternateMeshGroup alternateMeshGroup in alternateMeshGroups)
		{
			if (!_dictionary.ContainsKey(alternateMeshGroup.GUID))
			{
				_dictionary.Add(alternateMeshGroup.GUID, alternateMeshGroup);
			}
		}
	}

	public AlternateMeshGroup GetGroupByGUID(ulong guid)
	{
		if (_dictionary.ContainsKey(guid))
		{
			return _dictionary[guid];
		}
		return null;
	}
}
