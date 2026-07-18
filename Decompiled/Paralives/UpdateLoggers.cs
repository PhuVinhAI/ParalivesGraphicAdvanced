using Setting;

public class UpdateLoggers : ParaSystemBase
{
	public override void Update()
	{
		LoggerData.Setting = Settings.Get<Loggers>();
	}
}
