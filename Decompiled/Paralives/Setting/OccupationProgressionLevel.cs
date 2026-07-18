using Unity.Mathematics;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class OccupationProgressionLevel
{
	public ulong GUID;

	public string DisplayName;

	public int MaxNumberOfExtraSlots = 3;

	public int BasePayPerDay;

	public int SalaryBonusPerAdditionalRank;

	[Tooltip("When generating random job offers for a company on a given day, this value corresponds to the number of time we put this specific job in a bag from which we draw N random jobs")]
	public int2 RankRangeToRandomizeOfferFrom = new int2(1, 1);

	[Tooltip("The number of application points for a specific offer is a linear application of the randomized rank range")]
	public int2 ApplicationPointRangeToRandomizeOfferFrom = new int2(0, 0);
}
