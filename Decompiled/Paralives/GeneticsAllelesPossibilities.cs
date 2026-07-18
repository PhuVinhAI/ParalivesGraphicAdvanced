using System.Collections.Generic;

public struct GeneticsAllelesPossibilities
{
	public ulong PhenotypeGUID;

	public Dictionary<ulong, List<ulong>> NeededAlleles;

	public Dictionary<ulong, List<ulong>> OtherAlleles;
}
