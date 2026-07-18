using System.Collections.Generic;
using Setting;
using UnityEngine;

public class DescendantFamilyTreeStructure
{
	public ulong[] AllCharacters;

	public List<(ulong from, ulong to)> VerticalLinks = new List<(ulong, ulong)>();

	public int RowCount = 1;

	public int RowOfCenteredCharacter { get; set; }

	public void InitializeTree(ulong centeredCharacter, ulong[] characters)
	{
		Settings.Get<RelationshipLabels>();
		List<ulong> list = new List<ulong>();
		PopulateListOfDescendants(centeredCharacter, characters, list, 15);
		AllCharacters = list.ToArray();
		RowOfCenteredCharacter = 0;
	}

	public void DebugVerticalLinks()
	{
		string text = "";
		foreach (var verticalLink in VerticalLinks)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(verticalLink.from);
			text = text + character.Data.ShortName + ": ";
			character = AssetManager.Instance.GetCharacter(verticalLink.to);
			text = text + character.Data.ShortName + " ";
			text += " \n";
		}
		Debug.Log(text);
	}

	private void PopulateListOfDescendants(ulong characterGUID, ulong[] allCharacters, List<ulong> descendantsList, int maxDepth)
	{
		if (RowCount >= maxDepth)
		{
			return;
		}
		bool flag = false;
		RelationshipLabels relationshipLabels = Settings.Get<RelationshipLabels>();
		foreach (ulong num in allCharacters)
		{
			if (num == characterGUID)
			{
				continue;
			}
			AssetCharacterRelationshipData assetCharacterRelationshipData = RelationshipManager.Instance.GetRelationshipBetweenCharacters(characterGUID, num);
			if (assetCharacterRelationshipData == null)
			{
				assetCharacterRelationshipData = RelationshipManager.Instance.CreateNewRelationship(characterGUID, num);
			}
			foreach (AssetCharacterRelationshipLabelData relationshipLabelDatum in assetCharacterRelationshipData.RelationshipLabelData)
			{
				UlongAndGuid[] labelsChild = relationshipLabels.LabelsChild;
				for (int j = 0; j < labelsChild.Length; j++)
				{
					if (labelsChild[j] == relationshipLabelDatum.LabelGUID)
					{
						if (!flag)
						{
							RowCount++;
							flag = true;
						}
						descendantsList.Add(num);
						VerticalLinks.Add((characterGUID, num));
						PopulateListOfDescendants(num, allCharacters, descendantsList, maxDepth);
						break;
					}
				}
			}
		}
	}
}
