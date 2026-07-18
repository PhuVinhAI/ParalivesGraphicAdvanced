using Setting;

public class DeathEvent : ParaMessageSystem<MessageDeath>
{
	public override void UpdateMessage(MessageDeath message)
	{
		ulong characterGUID = message.CharacterGUID;
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		if (character == null)
		{
			return;
		}
		character.Data.IsDead = true;
		character.Data.TimeOfDeath = ParaTime.TotalMinutes;
		character.Data.HouseholdLastIn = character.Household.GUID;
		MemoryManager.Instance.WriteMemory(character, MemoryLogType.Died, new MemoryData());
		HouseholdManager.Instance.CurrentHousehold.Data.Characters.Remove(characterGUID);
		HouseholdManager.Instance.CurrentHousehold.IsSaveDirty = true;
		SocialGroupManager.Instance.DeleteCharacter(message.CharacterGUID);
		if (PlayerManager.Instance.Players[message.PlayerIndex].SelectedCharactersGUID.Contains(characterGUID))
		{
			CharacterManager.Instance.UnselectCharacter(characterGUID, message.PlayerIndex);
		}
		BrainTriggerAndLogic[] brainTriggersAndLogics = Settings.Get<BrainLogic>().BrainTriggersAndLogics;
		foreach (BrainTriggerAndLogic brainTriggerAndLogic in brainTriggersAndLogics)
		{
			if (brainTriggerAndLogic.Enabled && BrainLogicManager.Instance.CheckTriggers(brainTriggerAndLogic, new AssetCharacterMemoryLogSaveData
			{
				MemoryLogType = MemoryLogType.Died
			}, MemoryLogTrigger.OnStart))
			{
				BrainLogicManager.Instance.Process(brainTriggerAndLogic, character, null);
			}
		}
	}
}
