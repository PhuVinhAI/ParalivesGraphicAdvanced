public static class GUIDUtility
{
	public static ulong Combine(ulong guid, int instanceId)
	{
		long num = (long)guid * -7046029254386353131L;
		ulong num2 = (ulong)(instanceId * -7046029254386353131L);
		num2 ^= num2 >> 30;
		num2 *= 13787848793156543929uL;
		num2 ^= num2 >> 27;
		return (ulong)num ^ num2;
	}
}
