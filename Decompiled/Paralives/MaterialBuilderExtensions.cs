public static class MaterialBuilderExtensions
{
	public static MaterialBuilder StopStartDebugStopWatch(this MaterialBuilder builder, DebugStopWatch watch, string levelName)
	{
		watch.StopOneLevel();
		watch.Start(levelName, "StopStartDebugStopWatch", 123, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Utils\\DebugStopWatch.cs");
		return builder;
	}
}
