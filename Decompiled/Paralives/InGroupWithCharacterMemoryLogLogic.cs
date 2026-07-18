public class InGroupWithCharacterMemoryLogLogic : MemoryLogLogic
{
	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		return oldMemory.OtherCharacterGUID == newMemory.OtherCharacterGUID;
	}
}
