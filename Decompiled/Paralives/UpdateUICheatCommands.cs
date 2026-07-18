public class UpdateUICheatCommands : ParaSystemBase
{
	public override void Update()
	{
		UI.Get<UIDeveloperTools>(0).UpdateAll();
	}
}
