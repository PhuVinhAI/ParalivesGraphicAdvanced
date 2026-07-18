using System.Collections.Generic;

public class SocialPlacement
{
	public List<SocialPlacementUnit> CharacterPlacement;

	public override string ToString()
	{
		string text = "";
		foreach (SocialPlacementUnit item in CharacterPlacement)
		{
			text += item.ToString();
		}
		return text;
	}
}
