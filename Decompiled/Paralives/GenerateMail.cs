using Setting;

public class GenerateMail : ParaSystemBase
{
	public override void Update()
	{
		if (!PlayerManager.Instance.HybridPlayer1.Player.IsInIntro && Settings.Get<Mailbox>().EnableMailbox)
		{
			MailboxManager.Instance.GenerateIfDue();
		}
	}
}
