using UnityEngine;

namespace Setting;

public class ParaChannelMixer
{
	[Header("Red mix")]
	[Slider(0f, 255f)]
	public int RedOutRedIn = 100;

	[Slider(0f, 255f)]
	public int RedOutGreenIn;

	[Slider(0f, 255f)]
	public int RedOutBlueIn;

	[Header("Green mix")]
	[Slider(0f, 255f)]
	public int GreenOutRedIn;

	[Slider(0f, 255f)]
	public int GreenOutGreenIn = 100;

	[Slider(0f, 255f)]
	public int GreenOutBlueIn;

	[Header("Blue mix")]
	[Slider(0f, 255f)]
	public int BlueOutRedIn;

	[Slider(0f, 255f)]
	public int BlueOutGreenIn;

	[Slider(0f, 255f)]
	public int BlueOutBlueIn = 100;
}
