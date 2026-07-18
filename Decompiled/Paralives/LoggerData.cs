using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public static class LoggerData
{
	public static readonly Dictionary<string, string> TypesColor = new Dictionary<string, string>
	{
		{ "UpdateCharacterLocomotion", "#33aa33" },
		{ "UpdateCharacterActions", "#aa33dd" },
		{ "UpdateCharacterInteractions", "#dd33aa" },
		{ "OutcomeManager", "#aadd33" },
		{ "SocialGroupManager", "#33ddaa" },
		{ "UpdateSocialGroups", "#33ddaa" },
		{ "PathfindingManager", "#fffaaaa" },
		{ "AutonomyManager", "#33aadd" },
		{ "UpdateCharacterAutonomy", "#0077dd" },
		{ "UpdateTownAutonomy", "#55cc00" },
		{ "UpdateCharacterTownAutonomyWalk", "#aacc00" },
		{ "ItemSlotManager", "#aaddaa" },
		{ "ItemFinderRuleManager", "#aaddaa" },
		{ "UpdateCharacterAnimationsBasedOnCurrentActions", "#ff5500" },
		{ "AnimationMaskManager", "#ff9900" },
		{ "CharacterAnimator", "#ffcc22" },
		{ "ProceduralAnimator", "#ffff55" },
		{ "other", "#dd33aa" }
	};

	public static readonly List<string> CharacterFilter = new List<string>();

	public static readonly List<ulong> LogForCharacterGuid = new List<ulong>();

	private static int lastFrameCount = 0;

	private static bool lastFrameCountIsEven = false;

	public static Loggers Setting;

	public static string GetTimeFrameCountString()
	{
		if (lastFrameCount != Time.frameCount)
		{
			lastFrameCount = Time.frameCount;
			lastFrameCountIsEven = !lastFrameCountIsEven;
		}
		if (lastFrameCountIsEven)
		{
			return $"<color=gray>{Time.frameCount}</color>";
		}
		return $"<color=#cccccc>{Time.frameCount}</color>";
	}

	public static bool TypeLoggingEnabled<T>()
	{
		if (Setting == null)
		{
			return false;
		}
		Type typeFromHandle = typeof(T);
		if ((object)typeFromHandle != null)
		{
			if (typeFromHandle == typeof(GameLoadingManager))
			{
				return Setting.LogGameLoadingManager;
			}
			if (typeFromHandle == typeof(UpdateCharacterLocomotion))
			{
				return Setting.LogCharacterLocomotion;
			}
			if (typeFromHandle == typeof(UpdateCharacterActions))
			{
				return Setting.LogCharacterActions;
			}
			if (typeFromHandle == typeof(InteractionManager))
			{
				return Setting.LogInteractionManager;
			}
			if (typeFromHandle == typeof(UpdateCharacterInteractions))
			{
				return Setting.LogCharacterInteractions;
			}
			if (typeFromHandle == typeof(UpdateSocialGroups))
			{
				return Setting.LogSocialGroups;
			}
			if (typeFromHandle == typeof(SocialGroupManager))
			{
				return Setting.LogSocialGroupManager;
			}
			if (typeFromHandle == typeof(SocialClusterManager))
			{
				return Setting.LogSocialClusterManager;
			}
			if (typeFromHandle == typeof(PathfindingManager))
			{
				return Setting.LogPathfindingManager;
			}
			if (typeFromHandle == typeof(ItemSlotManager))
			{
				return Setting.LogItemSlotManager;
			}
			if (typeFromHandle == typeof(ItemFinderRuleManager))
			{
				return Setting.LogItemFinderRuleManager;
			}
			if (typeFromHandle == typeof(ItemLocatorManager))
			{
				return Setting.LogItemLocatorManager;
			}
			if (typeFromHandle == typeof(OutcomeManager))
			{
				return Setting.LogOutcomeManager;
			}
			if (typeFromHandle == typeof(BrainLogicManager))
			{
				return Setting.LogBrainLogicManager;
			}
			if (typeFromHandle == typeof(TogetherManager))
			{
				return Setting.LogTogetherCards;
			}
			if (typeFromHandle == typeof(StoryCardManager))
			{
				return Setting.LogStoryCardManager;
			}
			if (typeFromHandle == typeof(UIInspectorComponentVisual))
			{
				return Setting.LogUIInspectorComponentVisual;
			}
			if (typeFromHandle == typeof(UpdateScrollingEnvironment))
			{
				return Setting.LogScrollingEnvironmentManager;
			}
			if (typeFromHandle == typeof(ScrollingEnvironmentManager))
			{
				return Setting.LogScrollingEnvironmentManager;
			}
			if (typeFromHandle == typeof(AutonomyManager))
			{
				return Setting.LogAutonomyManager;
			}
			if (typeFromHandle == typeof(UpdateCharacterAutonomy))
			{
				return Setting.LogCharacterAutonomyUpdates;
			}
			if (typeFromHandle == typeof(UpdateTownAutonomy))
			{
				return Setting.LogTownAutonomyUpdates;
			}
			if (typeFromHandle == typeof(UpdateCharacterTownAutonomyWalk))
			{
				return Setting.LogCharacterTownAutonomyWalkUpdates;
			}
			if (typeFromHandle == typeof(UpdateCharacterVisualLoaded))
			{
				return Setting.LogUpdateCharacterVisualLoaded;
			}
			if (typeFromHandle == typeof(SuccessRateManager))
			{
				return Setting.LogSuccessRateManager;
			}
			if (typeFromHandle == typeof(UpdateLotItemLayers))
			{
				return Setting.LogUpdateLotItemLayers;
			}
			if (typeFromHandle == typeof(UpdateCharacterAnimationsBasedOnCurrentActions))
			{
				return Setting.LogCharacterAnimations;
			}
			if (typeFromHandle == typeof(AnimationMaskManager))
			{
				return Setting.LogAnimationMaskManager;
			}
			if (typeFromHandle == typeof(CharacterAnimator))
			{
				return Setting.LogCharacterAnimator;
			}
			if (typeFromHandle == typeof(ProceduralAnimator))
			{
				return Setting.LogProceduralAnimator;
			}
			if (typeFromHandle == typeof(SystemsProfiler))
			{
				return Setting.LogSystemsProfiler;
			}
			if (typeFromHandle == typeof(CalendarEventManager))
			{
				return Setting.LogCalendarEvents;
			}
		}
		return false;
	}
}
