using Unity;

namespace System.IO.Ports;

/// <summary>Prepares data for the <see cref="E:System.IO.Ports.SerialPort.ErrorReceived" /> event.</summary>
public class SerialErrorReceivedEventArgs : EventArgs
{
	/// <summary>Gets or sets the event type.</summary>
	/// <returns>One of the <see cref="T:System.IO.Ports.SerialError" /> values.</returns>
	public SerialError EventType
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(SerialError);
		}
	}

	internal SerialErrorReceivedEventArgs()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
