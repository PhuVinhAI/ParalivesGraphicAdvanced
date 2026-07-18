using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore;

public class RuntimeInitialization : MonoBehaviour
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	public static void Initialize()
	{
		Dispatcher.CheckInstance();
	}
}
