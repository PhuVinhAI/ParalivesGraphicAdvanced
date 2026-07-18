using System.Collections.Generic;

namespace Setting;

public class ItemResizeSnapProfiles : SettingBase
{
	public float SnapDistance;

	public ItemResizeSnapProfile[] SnapProfiles;

	private Dictionary<ulong, ItemResizeSnapProfile> _dictionary = new Dictionary<ulong, ItemResizeSnapProfile>();

	public override void Start()
	{
		RefreshDictionary();
	}

	public override void OnCompiled()
	{
		RefreshDictionary();
	}

	public override void Update()
	{
		RefreshDictionary();
	}

	private void RefreshDictionary()
	{
		_dictionary.Clear();
		ItemResizeSnapProfile[] snapProfiles = SnapProfiles;
		foreach (ItemResizeSnapProfile itemResizeSnapProfile in snapProfiles)
		{
			if (!_dictionary.ContainsKey(itemResizeSnapProfile.GUID))
			{
				_dictionary.Add(itemResizeSnapProfile.GUID, itemResizeSnapProfile);
			}
		}
	}

	public ItemResizeSnapProfile GetProfileByGUID(ulong guid)
	{
		if (_dictionary.ContainsKey(guid))
		{
			return _dictionary[guid];
		}
		return null;
	}
}
