using System.Collections.Generic;

public class AddressableJSONData
{
	public string m_LocatorId;

	public MInstanceProviderData m_InstanceProviderData;

	public MSceneProviderData m_SceneProviderData;

	public List<MResourceProviderData> m_ResourceProviderData;

	public List<string> m_ProviderIds;

	public List<string> m_InternalIds;

	public string m_KeyDataString;

	public string m_BucketDataString;

	public string m_EntryDataString;

	public string m_ExtraDataString;

	public List<MResourceType> m_resourceTypes;

	public List<object> m_InternalIdPrefixes;
}
