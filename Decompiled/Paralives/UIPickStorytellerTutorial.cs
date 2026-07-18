using Setting;

public class UIPickStorytellerTutorial : UIWindow
{
	private void Update()
	{
		if (base.IsVisible)
		{
			AudioEffectDuckChannel[] channelsToDuckWhileSelectingStoryteller = Settings.Get<Audio>().LiveMode.ChannelsToDuckWhileSelectingStoryteller;
			foreach (AudioEffectDuckChannel audioEffectDuckChannel in channelsToDuckWhileSelectingStoryteller)
			{
				AudioManager.Instance.DuckChannel(audioEffectDuckChannel.ChannelGUID, 123456uL, audioEffectDuckChannel.VolumeVariation);
			}
		}
	}
}
