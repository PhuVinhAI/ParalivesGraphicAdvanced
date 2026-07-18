namespace Setting;

public class InteractionToInject
{
	[SettingItemReference(typeof(Interactions), "AllInteractions", true)]
	public ulong InjectedInteraction;

	public InjectionPriority Priority;

	public TargetPositionOfInjectedInteraction TargetPosition;

	public TargetOtherCharacterOfInjectedInteraction TargetOtherCharacter;

	public bool InjectToFirstCharacterOnly;

	[Tooltip("Always check if there is an empty slot. But if true, inject the found item slot to the injected interaction as the target item.")]
	public bool InjectItemSlotAsTargetItem = true;

	[Tooltip("If true, when targeting another character, set the interaction target to be that character.")]
	public bool InjectOtherCharacterAsTargetCharacter = true;

	public ContextRequirement[] OtherCharacterRequirements;

	public override string ToString()
	{
		return $"Interaction: {InjectedInteraction}, Priority: {Priority}, TargetPosition: {TargetPosition}, TargetOtherCharacter: {TargetOtherCharacter}";
	}
}
