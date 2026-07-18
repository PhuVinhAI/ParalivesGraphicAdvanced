using System.Diagnostics;

internal class StopwatchTicket
{
	public int ID;

	public Stopwatch Stopwatch;

	public StopwatchSubject StopwatchSubject;

	public bool IsAsyncOperation;

	public bool IsActive => ID != -1;

	public void Recycle()
	{
		ID = -1;
		Stopwatch.Reset();
	}
}
