public class GameStateEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return GameLoadingManager.State == State.MainMenu == requirement.IsMainMenu;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Game state is " + (requirement.IsMainMenu ? "in the main menu" : "in the game");
	}
}
