public class RequestBase
{
	public delegate void RequestCompleteAction(RequestBase requestBase);

	public int RequestID;

	public float RegisterTime;

	public int RegisterFrame;

	public float StartTime;

	public int StartFrame;

	public ulong ObjectGUID;

	public event RequestCompleteAction ActionRequestComplete;

	public void SetCompleteCallback(RequestCompleteAction action)
	{
		this.ActionRequestComplete = action;
	}

	public void CallCompleteEventCallback()
	{
		this.ActionRequestComplete?.Invoke(this);
	}

	public virtual void Complete()
	{
	}
}
