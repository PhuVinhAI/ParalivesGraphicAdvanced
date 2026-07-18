using System;
using System.Collections.Generic;
using System.Linq;
using Setting;

public sealed class ActionManager
{
	private static readonly Lazy<ActionManager> lazy = new Lazy<ActionManager>(() => new ActionManager());

	public static ActionManager Instance => lazy.Value;

	private ActionManager()
	{
	}

	public ActionUnit GetActionReferencedByInteraction(ulong interactionGUID)
	{
		InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(interactionGUID);
		if (interactionByGUID != null && interactionByGUID.ActionGUID != 0)
		{
			return Settings.Get<Actions>().GetActionByGUID(interactionByGUID.ActionGUID);
		}
		return null;
	}

	public static bool IsPostureTransitionAction(Actions actionSettings, ulong actionGUID)
	{
		PostureTransition[] allPostureTransitions = actionSettings.AllPostureTransitions;
		foreach (PostureTransition postureTransition in allPostureTransitions)
		{
			if (postureTransition.ActionFromAToB == actionGUID)
			{
				return true;
			}
			if (postureTransition.ActionFromBToA == actionGUID)
			{
				return true;
			}
		}
		return false;
	}

	public static ulong FindPostureTransitionFromAction(Actions actionSettings, ulong actionGUID)
	{
		PostureTransition[] allPostureTransitions = actionSettings.AllPostureTransitions;
		foreach (PostureTransition postureTransition in allPostureTransitions)
		{
			if (postureTransition.ActionFromAToB == actionGUID)
			{
				return postureTransition.PostureB;
			}
			if (postureTransition.ActionFromBToA == actionGUID)
			{
				return postureTransition.PostureA;
			}
		}
		return 0uL;
	}

	public List<ulong> GetTransitionActionsToSwitchBetweenTwoPostures(Actions actionSettings, ulong postureA, ulong postureB)
	{
		List<ulong> list = new List<ulong>();
		ulong num = FindDirectPathActionGuid(actionSettings, postureA, postureB);
		if (num != 0)
		{
			list.Add(num);
			return list;
		}
		List<Posture> list2 = new List<Posture>();
		Posture[] allPostures = actionSettings.AllPostures;
		foreach (Posture item in allPostures)
		{
			list2.Add(item);
		}
		var (posture, posture2) = InitAndFindPostures(actionSettings, postureA, postureB);
		if (posture == null || posture2 == null)
		{
			return list;
		}
		while (list2.Count > 0)
		{
			Posture posture3 = FindSmallestTentativeDistance(list2);
			list2.Remove(posture3);
			posture3.DijkstraWasVisited = true;
			if (posture2.DijkstraWasVisited)
			{
				return TraceSmallestPath(actionSettings, posture, posture2);
			}
			CalculateUnvisitedNeighborTentativeDistance(actionSettings, list2, posture3);
		}
		return list;
	}

	private static (Posture StartNode, Posture EndNode) InitAndFindPostures(Actions actionSettings, ulong postureA, ulong postureB)
	{
		Posture item = null;
		Posture item2 = null;
		Posture[] allPostures = actionSettings.AllPostures;
		foreach (Posture posture in allPostures)
		{
			bool flag = posture.GUID == postureA;
			posture.DijkstraTentativeDistance = ((!flag) ? int.MaxValue : 0);
			posture.DijkstraParentNode = null;
			posture.DijkstraEdgeActionGUID = 0uL;
			posture.DijkstraWasVisited = false;
			if (flag)
			{
				item = posture;
			}
			if (posture.GUID == postureB)
			{
				item2 = posture;
			}
		}
		return (StartNode: item, EndNode: item2);
	}

	public static void PrintAllPostureData(Posture[] postures)
	{
		foreach (Posture posture in postures)
		{
			Logging<ActionManager>.Log($"Posture {posture.DisplayName}({posture.GUID})- tentative distance {posture.DijkstraTentativeDistance}, parent {posture.DijkstraParentNode?.DisplayName}, DijkstraWasVisited {posture.DijkstraWasVisited}, DijkstraEdgeActionGUID {posture.DijkstraEdgeActionGUID}", "PrintAllPostureData", 131, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\ActionManager.cs");
		}
	}

	public static List<ulong> TraceSmallestPath(Actions actionSettings, Posture startNode, Posture endNode)
	{
		List<ulong> list = new List<ulong>();
		Posture posture = endNode;
		int num = 0;
		List<Posture> list2 = new List<Posture>();
		while (posture != startNode && num < 1000)
		{
			list2.Insert(0, posture.DijkstraParentNode);
			posture = posture.DijkstraParentNode;
			num++;
		}
		if (list2.Count > 0)
		{
			list2.Add(endNode);
			for (int i = 1; i < list2.Count; i++)
			{
				ulong item = FindDirectPathActionGuid(actionSettings, list2[i - 1].GUID, list2[i].GUID);
				list.Add(item);
			}
		}
		return list;
	}

	public static void CalculateUnvisitedNeighborTentativeDistance(Actions actionSettings, List<Posture> unvisitedNodes, Posture node)
	{
		PostureTransition[] allPostureTransitions = actionSettings.AllPostureTransitions;
		foreach (PostureTransition transition in allPostureTransitions)
		{
			if (transition.PostureA == node.GUID)
			{
				CalculateNeighborTentativeDistance(transition.PostureB);
			}
			else if (transition.PostureB == node.GUID)
			{
				CalculateNeighborTentativeDistance(transition.PostureA);
			}
			void CalculateNeighborTentativeDistance(ulong neighborPostureGUID)
			{
				if (unvisitedNodes.Any((Posture x) => x.GUID == neighborPostureGUID))
				{
					Posture postureByGUID = actionSettings.GetPostureByGUID(neighborPostureGUID);
					if (postureByGUID != null && !postureByGUID.DijkstraWasVisited)
					{
						int num = node.DijkstraTentativeDistance + transition.DijkstraDistance;
						if (postureByGUID.DijkstraTentativeDistance > num)
						{
							postureByGUID.DijkstraTentativeDistance = num;
							postureByGUID.DijkstraParentNode = node;
							postureByGUID.DijkstraEdgeActionGUID = transition.GUID;
						}
					}
				}
			}
		}
	}

	public static ulong FindDirectPathActionGuid(Actions actionSettings, ulong postureA, ulong postureB)
	{
		PostureTransition[] allPostureTransitions = actionSettings.AllPostureTransitions;
		foreach (PostureTransition postureTransition in allPostureTransitions)
		{
			if (postureTransition.PostureA == postureA && postureTransition.PostureB == postureB)
			{
				return postureTransition.ActionFromAToB;
			}
			if (postureTransition.PostureA == postureB && postureTransition.PostureB == postureA)
			{
				return postureTransition.ActionFromBToA;
			}
		}
		return 0uL;
	}

	public static Posture FindSmallestTentativeDistance(List<Posture> unvisitedNodes)
	{
		Posture posture = null;
		int num = int.MaxValue;
		foreach (Posture unvisitedNode in unvisitedNodes)
		{
			if (posture == null || unvisitedNode.DijkstraTentativeDistance < num)
			{
				posture = unvisitedNode;
				num = unvisitedNode.DijkstraTentativeDistance;
			}
		}
		return posture;
	}

	public string GetAllActionOfCharacterString(AssetCharacter selectedCharacter)
	{
		Actions actions = Settings.Get<Actions>();
		Interactions interactions = Settings.Get<Interactions>();
		string text = "";
		if (selectedCharacter.Data.CurrentInteractionsInQueue.Count == 0)
		{
			text += "Character has no interactions in the interaction queue.";
		}
		foreach (AssetCharacterDataInteraction item in selectedCharacter.Data.CurrentInteractionsInQueue)
		{
			InteractionUnit interactionByGUID = interactions.GetInteractionByGUID(item.InteractionSettingGUID);
			if (interactionByGUID == null)
			{
				text += $"Error: Interaction with GUID {item.InteractionSettingGUID} does not exists.";
				continue;
			}
			text += $"{item.State} interaction: {interactionByGUID.DisplayName}";
			if (item.IsCancelling)
			{
				text += " (Cancelling)";
			}
			if (item.State > AssetCharacterDataInteractionState.Pending)
			{
				if (item.CurrentActionList == null || item.CurrentActionList.Count == 0)
				{
					text = text + Environment.NewLine + "   No actions";
				}
				else
				{
					for (int i = 0; i < item.CurrentActionList.Count; i++)
					{
						CurrentAction currentAction = item.CurrentActionList[i];
						ActionUnit actionByGUID = actions.GetActionByGUID(currentAction.ActionSettingGUID);
						string text2 = currentAction.State switch
						{
							AssetCharacterDataCurrentActionState.Pending => "(<color=#CCCC77>Pending</color>) ", 
							AssetCharacterDataCurrentActionState.Running => "(<color=#77CCCC>Running</color>) ", 
							AssetCharacterDataCurrentActionState.Done => "(<color=#77CC77>Done</color>)    ", 
							AssetCharacterDataCurrentActionState.Canceled => "(<color=#CC7777>Canceled</color>)", 
							_ => "(Unknown)", 
						};
						string text3 = ((item.CurrentActionList.Count < 10) ? $" {i}" : $"{i}");
						string text4 = "";
						if (currentAction.State == AssetCharacterDataCurrentActionState.Pending && currentAction.HasDoneOnPreStart)
						{
							text4 = " (HasDoneOnPreStart)";
						}
						if (currentAction.State == AssetCharacterDataCurrentActionState.Pending && currentAction.HasDoneOnStart)
						{
							text4 = " (HasDoneOnStart)";
						}
						text = ((actionByGUID == null) ? (text + $"{Environment.NewLine}{text3}   Missing control panel data: Action {currentAction} does not exist") : ((i >= item.CurrentActionListIndex) ? ((i != item.CurrentActionListIndex) ? (text + Environment.NewLine + text3 + text2 + "    " + actionByGUID.DisplayName + text4) : (text + Environment.NewLine + text3 + text2 + " -> " + actionByGUID.DisplayName + text4)) : (text + Environment.NewLine + text3 + text2 + "    " + actionByGUID.DisplayName + text4)));
					}
				}
			}
			text += Environment.NewLine;
		}
		return text;
	}
}
