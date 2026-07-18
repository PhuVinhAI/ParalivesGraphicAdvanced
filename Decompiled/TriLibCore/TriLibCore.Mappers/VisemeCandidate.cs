using System;
using System.Collections.Generic;
using TriLibCore.General;

namespace TriLibCore.Mappers;

[Serializable]
public class VisemeCandidate
{
	public LipSyncViseme Viseme;

	public List<string> CandidateNames;
}
