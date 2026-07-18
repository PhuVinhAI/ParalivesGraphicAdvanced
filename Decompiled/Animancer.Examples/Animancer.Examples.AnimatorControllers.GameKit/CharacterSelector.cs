using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace Animancer.Examples.AnimatorControllers.GameKit;

[AddComponentMenu("Animancer/Examples/Game Kit - Character Selector")]
[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.Examples.AnimatorControllers.GameKit/CharacterSelector")]
public sealed class CharacterSelector : MonoBehaviour
{
	[SerializeField]
	private Text _Text;

	[SerializeField]
	private GameObject[] _Characters;

	private void Awake()
	{
		SelectCharacter(0);
	}

	private void Update()
	{
		if (ExampleInput.Number1Up)
		{
			SelectCharacter(0);
		}
		else if (ExampleInput.Number2Up)
		{
			SelectCharacter(1);
		}
	}

	private void SelectCharacter(int index)
	{
		StringBuilder stringBuilder = ObjectPool.AcquireStringBuilder();
		for (int i = 0; i < _Characters.Length; i++)
		{
			bool flag = i == index;
			_Characters[i].SetActive(flag);
			if (i > 0)
			{
				stringBuilder.AppendLine();
			}
			if (flag)
			{
				stringBuilder.Append("<b>");
			}
			stringBuilder.Append(1 + i).Append(" = ").Append(_Characters[i].name);
			if (flag)
			{
				stringBuilder.Append("</b>");
			}
		}
		_Text.text = stringBuilder.ReleaseToString();
	}
}
