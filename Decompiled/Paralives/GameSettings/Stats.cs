using System;
using UnityEngine;

namespace GameSettings;

[Serializable]
public class Stats
{
	[Header("Time")]
	public float SecondsPlayedTotal;

	public float SecondsPlayedCharacterCreator;

	public float SecondsPlayedCharacterBuild;

	public float SecondsPlayedCharacterLive;
}
