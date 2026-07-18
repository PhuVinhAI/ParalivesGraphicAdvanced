using UnityEngine;

[CreateAssetMenu(fileName = "ReferencesToUIPrefabs", menuName = "ScriptableObjects/ReferencesToUIPrefabs", order = 0)]
public class ReferencesToUIPrefabs : ScriptableObject
{
	[Header("Generic UIs")]
	public UIPrompt UIPrompt;

	public UIForm UIForm;

	public UIInspectorPopup UIInspectorPopup;

	public UIFloatingText UIFloatingText;

	public UIColorPicker UIColorPicker;

	public UISwatchSelection UISwatchSelection;

	public UIFloat3Slider UIFloat3Slider;

	public UIContextMenuWidget UIContextMenuWidget;

	public UIFileSelection UIFileSelection;

	public UIGenericImageSelection UIGenericImageSelection;

	public UITransitionFade UITransitionFade;

	[Header("General")]
	public UIMainMenu UIMainMenu;

	public UIGameBar UIGameBar;

	public UITime UITime;

	public UICalendar UICalendar;

	public UICharacters UICharacters;

	public UIEscapeMenu UIEscapeMenu;

	public UILoadGame UILoadGame;

	public UISelected UISelected;

	public UIInteractions UIInteractions;

	public UIWorldMap UIWorldMap;

	public UIParalivesLogo UIParalivesLogo;

	public UIOptions UIOptions;

	public UIWidgetAnimationCurveEditionWindow UIWidgetAnimationCurveEditionWindow;

	public UIPhotoMode UIPhotoMode;

	public UISelectionBox UISelectionBox;

	public UINotifications UINotifications;

	public UIKeyBindingTips UIKeyBindingTips;

	public UIStoryboards UIStoryboards;

	public UIGameOver UIGameOver;

	public UISuccessChanceWheel UISuccessChanceWheel;

	public UIFlyingRewards UIFlyingRewards;

	public UICredits UICredits;

	public UILoadingScreen UILoadingScreen;

	public UIEarlyAccessWarning UIEarlyAccessWarning;

	public UIHelp UIHelp;

	public UIGameAutoSave UIGameAutoSave;

	[Header("Town Map")]
	public UITownMap UITownMap;

	public UILotInfo UILotInfo;

	public UIPremadeLotSelection UIPremadeLotSelection;

	public UINewHousehold UINewHousehold;

	public UISplitHousehold UISplitHousehold;

	[Header("Live Mode")]
	public UIInteractionQueue UIInteractionQueue;

	public UIThoughts UIThoughts;

	public UIStorytellerSelection UIStorytellerSelection;

	public UIStoryCards UIStoryCards;

	public UICharacterSubMenuBar UICharacterSubMenuBar;

	public UICharacterProfile UICharacterProfile;

	public UISkills UISkills;

	public UIRelationships UIRelationships;

	public UIRelationshipsPicker UIRelationshipsPicker;

	public UIOccupations UIOccupations;

	public UIOccupationOffers UIOccupationOffers;

	public UIOccupationsChangeSchedule UIOccupationsChangeSchedule;

	public UINewspaper UINewspaper;

	public UIMailbox UIMailbox;

	public UIGenericSkinChoices UIGenericSkinChoices;

	public UIInventory UIInventory;

	public UIMemories UIMemories;

	public UISkillsInProgressAndUpcomingEvents UISkillsInProgress;

	public UIOfferedWants UIOfferedWants;

	public UITrainSelectStartingHousehold UITrainSelectStartingHousehold;

	public UIBabyIsBorn UIBabyIsBorn;

	public UICharacterOutfits UICharacterOutfits;

	public UIDonateToMuseum UIDonateToMuseum;

	public UIDonateToCommunityBundle UIDonateToCommunityBundle;

	public UIGoals UIGoals;

	public UIOfferedRequests UIOfferedRequests;

	public UIThoughtBubbles UIThoughtBubbles;

	public UILoadingLot UILoadingLot;

	public UISelectCharacters UISelectCharacters;

	[Header("Build Mode")]
	public UIBuildModeCancelMoveItem UIBuildModeCancelMoveItem;

	public UIBuildModeCatalog UIBuildModeCatalog;

	public UIVariantItemSelection UIVariantItemSelection;

	public UIBuildModeModes UIBuildModeModes;

	[Header("Paramaker")]
	public UICharacterCreator UICharacterCreator;

	public UICharacterCreatorBodyPartDiagram UICharacterCreatorBodyPartDiagram;

	public UICharacterGenome UICharacterGenome;

	public UICreateCharacterFromGenetics UICreateCharacterFromGenetics;

	public UIPremadeCharacterSelection UIPremadeCharacterSelection;

	public UIDecalPlacement UIDecalPlacement;

	public UISecondaryEquipmentSelection UISecondaryEquipmentSelection;

	public UIFamilyTreeCharacter UIFamilyTreeCharacter;

	public UICharacterPersonalityUpgrade UICharacterPersonalityUpgrade;

	public UIProfilePickPersonalityTrait UIProfilePickPersonalityTrait;

	public UICharacterPersonalityTraitUpgrade UICharacterPersonalityTraitUpgrade;

	public UIPremadeHouseholdInfo UIPremadeHouseholdInfo;

	public UIPremadeHouseholdSelection UIPremadeHouseholdSelection;

	[Header("Customization")]
	public UIStyleCreation UIStyleCreation;

	public UIPalettes UIPalettes;

	public UIFloorOrientation UIFloorOrientation;

	[Header("Modding")]
	public UIMods UIMods;

	public UIModEditor UIModEditor;

	public UIPrefabEditor UIPrefabEditor;

	public UIAssetExplorer UIAssetExplorer;

	public UIControlPanel UIControlPanel;

	public UIInspectorFilters UIInspectorFilters;

	public UIModHouses UIModHouses;

	public UIModHouseholds UIModHouseholds;

	public UISteamUpload UISteamUpload;

	public UIModsTagsSelection UIModsTagsSelection;

	[Header("Genetics Modding")]
	public UIGeneticsActiveAllelePicker UIGeneticsActiveAllelePicker;

	public UIGeneticsStatisticsDisplay UIGeneticsStatisticsDisplay;

	public UIGeneticsPunnetTest UIGeneticsPunnetTest;

	[Header("Tooltips")]
	public UITooltipGenericSimple UITooltipGenericSimple;

	public UITooltipOccupationOffersApplicationPoints UITooltipOccupationOffersApplicationPoints;

	public UITooltipSmallCharacterThumbnailList UITooltipSmallCharacterThumbnailList;

	public UITooltipBuildModeCatalogItem UITooltipBuildModeCatalogItem;

	public UITooltipWithImage UITooltipWithImage;

	public UITooltipWithVideo UITooltipWithVideo;

	public UITooltipWithPage UITooltipWithPage;

	public UITooltipNumericBreakdown UITooltipNumericBreakdown;

	public UITooltipCompanyInfo UITooltipCompanyInfo;

	[Header("Tutorials")]
	public UICameraTutorial UICameraTutorial;

	public UITogetherCardsClickTutorial UITogetherCardsClickTutorial;

	public UIMultiselectTutorial UIMultiselectTutorial;

	public UIGoHereTutorial UIGoHereTutorial;

	public UIClickOnFoodToEatItTutorial UIClickOnFoodToEatItTutorial;

	public UIPickStorytellerTutorial UIPickStorytellerTutorial;

	[Header("Developer Tools")]
	public UIDeveloperTools UIDeveloperTools;

	public UIStyleGuidelines UIStyleGuidelines;

	public UIFeedbackReport UIFeedbackReport;

	public UISettingSearchReferences UISettingSearchReferences;
}
