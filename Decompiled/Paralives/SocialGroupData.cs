using System;
using System.Collections.Generic;

[Serializable]
public class SocialGroupData
{
	public List<SocialGroup> SocialGroups = new List<SocialGroup>();

	public List<SocialGroup> DirtySocialGroup = new List<SocialGroup>();

	public List<(SocialGroup, SocialGroup.SocialGroupCluster)> DirtySocialGroupCluster = new List<(SocialGroup, SocialGroup.SocialGroupCluster)>();
}
