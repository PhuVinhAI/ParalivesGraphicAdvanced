using System.Diagnostics;
using Steamworks;

public class QuitApplicationEvent : ParaMessageSystem<MessageQuitApplication>
{
	public override void UpdateMessage(MessageQuitApplication message)
	{
		AudioManager.Instance.StopAll();
		SteamClient.Shutdown();
		Process[] processesByName = Process.GetProcessesByName("UnityCrashHandler64");
		for (int i = 0; i < processesByName.Length; i++)
		{
			processesByName[i].Kill();
		}
		Process.GetCurrentProcess().Kill();
	}
}
