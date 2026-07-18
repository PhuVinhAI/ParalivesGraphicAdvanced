using Setting;

public class NotificationData
{
	public ulong NotificationGUID;

	public ulong[] CharacterGUIDs;

	public ulong SkillGUID;

	public ulong SkinGUID;

	public ulong CatalogueGUID;

	public ulong SkinTypeGUID;

	public ulong OccupationGUID;

	public int OccupationIndex = -1;

	public ulong UnlockableGUID;

	public ulong RelationshipLabelGUID;

	public int NewRelationshipLabelLevel;

	public ulong StatusEffectGUID;

	public ulong WantGUID;

	public KnownInformationOnCharacter InformationLearned;

	public ulong CatalogueItemGUID;

	public ulong CollectibleElementGUID;

	public ulong Requester;

	public string CustomString;

	public NotificationDisplayType NotificationDisplayType;

	public bool IsVisualDirty { get; set; } = true;

	public bool WasCombined { get; set; }

	public bool IsCurrentlyBeingDisplayed { get; set; }

	public bool IsDoneBeingDisplayed { get; set; }
}
