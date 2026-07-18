using System.Threading;

namespace TriLibCore.Pooling;

public abstract class ArrayPoolBase<T>
{
	private static volatile ArrayPoolBase<T> s_sharedInstance;

	public static ArrayPoolBase<T> Shared => s_sharedInstance ?? EnsureSharedCreated();

	private static ArrayPoolBase<T> EnsureSharedCreated()
	{
		Interlocked.CompareExchange(ref s_sharedInstance, Create(), null);
		return s_sharedInstance;
	}

	public static ArrayPoolBase<T> Create()
	{
		return new DefaultArrayPool<T>();
	}

	public static ArrayPoolBase<T> Create(int maxArrayLength, int maxArraysPerBucket)
	{
		return new DefaultArrayPool<T>(maxArrayLength, maxArraysPerBucket);
	}

	public abstract T[] Rent(int minimumLength);

	public abstract void Return(T[] array, bool clearArray = false);
}
