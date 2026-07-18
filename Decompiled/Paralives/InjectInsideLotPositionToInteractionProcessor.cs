public class InjectInsideLotPositionToInteractionProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID) == null)
		{
			return _errorResult;
		}
		data.Interaction.ClickedWorldPosition = PathfindingManager.Instance.FindRandomPositionInLot(LotManager.Instance.GetLotByGUID(data.Interaction.LotGUID), PathfindingManager.FindRandomPositionValidPositions.AtFrontDoorInside).position;
		return _normalResult;
	}
}
