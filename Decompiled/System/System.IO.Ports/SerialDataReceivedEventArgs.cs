using Unity;

namespace System.IO.Ports;

/// <summary>Provides data for the <see cref="E:System.IO.Ports.SerialPort.DataReceived" /> event.</summary>
public class SerialDataReceivedEventArgs : EventArgs
{
	/// <summary>Gets or sets the event type.</summary>
	/// <returns>One of the <see cref="T:System.IO.Ports.SerialData" /> values.</returns>
	public SerialData EventType
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(SerialData);
		}
	}

	internal SerialDataReceivedEventArgs()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
