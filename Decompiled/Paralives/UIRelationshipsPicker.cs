using System.Collections.Generic;
using Setting;

public class UIRelationshipsPicker : UIWindow
{
	public UIList UIListLabels;

	public TranslatedText LabelNames;

	private ulong _characterGUID;

	private ulong _otherCharacterGUID;

	public void Init(ulong characterGUID, ulong otherCharacterGUID)
	{
		_characterGUID = characterGUID;
		_otherCharacterGUID = otherCharacterGUID;
		Refresh();
	}

	public void Refresh()
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(_characterGUID);
		AssetCharacter character2 = AssetManager.Instance.GetCharacter(_otherCharacterGUID);
		LabelNames.Key = "UIRelationships_RelationOfXAndY";
		LabelNames.SetParameters(character2.Data.FullName, character.Data.FullName);
		RelationshipLabels relationshipLabels = Settings.Get<RelationshipLabels>();
		RelationshipLabel[] allLabels = relationshipLabels.AllLabels;
		int num = 0;
		ContextData data = new ContextData
		{
			CharacterGUID = _characterGUID,
			OtherCharacterGUID = _otherCharacterGUID
		};
		RelationshipLabel[] array = allLabels;
		foreach (RelationshipLabel relationshipLabel in array)
		{
			if ((!relationshipLabels.AllowCompleteLabelEdition && relationshipLabel.HiddenWhenNotInDebugMode) || (!relationshipLabels.AllowCompleteLabelEdition && relationshipLabel.RequirementsToAddInEdition != null && !ContextEvaluationManager.Instance.Evaluate(relationshipLabel.RequirementsToAddInEdition, data)))
			{
				continue;
			}
			UIRelationshipsLabel itemAtIndex = UIListLabels.GetItemAtIndex<UIRelationshipsLabel>(num);
			List<AssetCharacterRelationshipLabelData> labelsBetweenCharacters = RelationshipManager.Instance.GetLabelsBetweenCharacters(_characterGUID, _otherCharacterGUID);
			bool flag = false;
			foreach (AssetCharacterRelationshipLabelData item in labelsBetweenCharacters)
			{
				if (item.LabelGUID == relationshipLabel.GUID)
				{
					itemAtIndex.Init(item, _characterGUID, _otherCharacterGUID, isEditable: true);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				itemAtIndex.Init(new AssetCharacterRelationshipLabelData
				{
					LabelGUID = relationshipLabel.GUID,
					Level = 0
				}, _characterGUID, _otherCharacterGUID, isEditable: true);
			}
			num++;
		}
		UIListLabels.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
	}

	public override void Hide()
	{
		base.Hide();
	}

	public override void Back()
	{
		Hide();
	}
}
