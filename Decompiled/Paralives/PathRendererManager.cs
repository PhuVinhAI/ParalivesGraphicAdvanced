using System.Collections.Generic;
using Setting;
using UnityEngine;
using UnityEngine.Rendering;

public class PathRendererManager : MonoBehaviour
{
	public Material SelectedCharacterPathMaterial;

	public Material UnSelectedCharacterPathMaterial;

	private readonly Dictionary<ulong, LineRenderer> _pathRenderers = new Dictionary<ulong, LineRenderer>();

	public static PathRendererManager Instance { get; set; }

	public bool ShowingPathLines { get; set; } = true;

	private void Awake()
	{
		Instance = this;
	}

	public void OnUnloadGame()
	{
		foreach (LineRenderer value in _pathRenderers.Values)
		{
			Object.Destroy(value.gameObject);
		}
		_pathRenderers.Clear();
		ShowingPathLines = true;
	}

	private LineRenderer CreatePathRenderer(ulong characterGUID)
	{
		if (_pathRenderers.TryGetValue(characterGUID, out var value))
		{
			return value;
		}
		value = new GameObject("PathRenderer").AddComponent<LineRenderer>();
		value.transform.SetParent(base.transform);
		value.useWorldSpace = true;
		value.sharedMaterial = UnSelectedCharacterPathMaterial;
		value.startWidth = 0.1f;
		value.endWidth = 0.1f;
		value.alignment = LineAlignment.View;
		value.shadowCastingMode = ShadowCastingMode.Off;
		value.receiveShadows = false;
		value.numCornerVertices = 4;
		value.numCapVertices = 2;
		value.positionCount = 0;
		_pathRenderers.Add(characterGUID, value);
		return value;
	}

	public void RemovePathRenderer(ulong gUID)
	{
		if (_pathRenderers.ContainsKey(gUID))
		{
			Object.Destroy(_pathRenderers[gUID].gameObject);
			_pathRenderers.Remove(gUID);
		}
	}

	public void UpdateLineRenderer(CharacterPathfindingData pathfindingData, AssetCharacter assetCharacter, bool showFullPath, bool isSelected, bool isHovered)
	{
		CharacterLocomotion characterLocomotion = Settings.Get<CharacterLocomotion>();
		bool flag = characterLocomotion.PathLineVisibility switch
		{
			CharacterPathLineVisiblity.Never => false, 
			CharacterPathLineVisiblity.OnlyWhenSelected => isSelected, 
			CharacterPathLineVisiblity.OnlyWhenSelectedOrHovered => isHovered || isSelected, 
			CharacterPathLineVisiblity.Always => true, 
			_ => false, 
		};
		if (StoryboardManager.Instance.IsCurrentlyPlayingStoryboards || !Settings.Get<Gameplay>().ShowCharacterPathLine)
		{
			flag = false;
		}
		_pathRenderers.TryGetValue(assetCharacter.GUID, out var value);
		if (flag)
		{
			if (value == null)
			{
				value = CreatePathRenderer(assetCharacter.GUID);
			}
			Material material = (isSelected ? SelectedCharacterPathMaterial : UnSelectedCharacterPathMaterial);
			if (value.sharedMaterial != material)
			{
				value.sharedMaterial = material;
			}
			float num = (isSelected ? characterLocomotion.PathLineWidthForSelectedCharacters : characterLocomotion.PathLineWidthForOtherCharacters);
			if (value.startWidth != num)
			{
				value.startWidth = num;
				value.endWidth = num;
			}
			Vector3 vector = new Vector3(0f, isSelected ? characterLocomotion.PathLineYOffsetForSelectedCharacter : characterLocomotion.PathLineYOffsetForOtherCharacter, 0f);
			if (pathfindingData == null || pathfindingData.PathNodesSegments == null || pathfindingData.PathNodesSegments.Count == 0)
			{
				value.positionCount = 0;
				return;
			}
			List<Vector3> list = new List<Vector3>();
			if (showFullPath)
			{
				list.Add(pathfindingData.PathStartingPosition + vector);
				for (int i = 0; i < pathfindingData.PathNodesSegments.Count; i++)
				{
					PathNodesSegment pathNodesSegment = pathfindingData.PathNodesSegments[i];
					for (int j = 0; j < pathNodesSegment.Nodes.Count; j++)
					{
						PathNode pathNode = pathNodesSegment.Nodes[j];
						list.Add(pathNode.Position + vector);
					}
				}
			}
			else
			{
				list.Add(assetCharacter.Data.Position + vector);
				for (int k = 0; k < pathfindingData.PathNodesSegments.Count; k++)
				{
					PathNodesSegment pathNodesSegment2 = pathfindingData.PathNodesSegments[k];
					if (k < pathfindingData.CurrentNodesSegmentIndex)
					{
						continue;
					}
					for (int l = 0; l < pathNodesSegment2.Nodes.Count; l++)
					{
						if (k != pathfindingData.CurrentNodesSegmentIndex || l >= pathfindingData.CurrentPoint)
						{
							PathNode pathNode2 = pathNodesSegment2.Nodes[l];
							list.Add(pathNode2.Position + vector);
						}
					}
				}
			}
			value.positionCount = list.Count;
			value.SetPositions(list.ToArray());
		}
		else if (value != null)
		{
			Object.Destroy(value.gameObject);
			_pathRenderers.Remove(assetCharacter.GUID);
		}
	}

	public void SetPathLinesVisibility(bool showUI)
	{
		foreach (LineRenderer value in _pathRenderers.Values)
		{
			value.enabled = showUI;
		}
		ShowingPathLines = showUI;
	}
}
