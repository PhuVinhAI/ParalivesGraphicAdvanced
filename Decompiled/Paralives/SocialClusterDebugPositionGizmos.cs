using System;
using Setting;
using UnityEngine;

public class SocialClusterDebugPositionGizmos : MonoBehaviour
{
	public enum CharacterPositionScoreFunctions
	{
		DistanceToMoveToPosition,
		KeepSameItemSlot,
		PreviousPlacement,
		All
	}

	public enum PositionScoreFonctions
	{
		DistanceAndAngleFromSocialTarget,
		Posture,
		CanLookAtSocialTarget,
		PlacementProximityMalus,
		IsInRoomPolygon,
		RoomBlob,
		Random,
		All
	}

	public static float PositionBallSize = 0.4f;

	public MeshRenderer _meshRenderer;

	public TextMesh _textMesh;

	public SocialClusterPositionScores _scoredPosition;

	private SocialClusterManager.SocialClusterCreationParameter _parameters;

	public static CharacterPositionScoreFunctions CurrentShownCharacterScore = CharacterPositionScoreFunctions.All;

	public static PositionScoreFonctions CurrentShownPositionScore = PositionScoreFonctions.All;

	private void ChangeColorToPositionScore()
	{
		float score = GetScore(_scoredPosition.PositionScores, CurrentShownPositionScore);
		Color color = ((score < 0f) ? Color.gray : new Color(1f - score, score, 0f));
		switch (CurrentShownPositionScore)
		{
		case PositionScoreFonctions.IsInRoomPolygon:
			color = ((score > 0f) ? Color.green : Color.red);
			break;
		case PositionScoreFonctions.RoomBlob:
			color = new Color(1f - score / _parameters.RoomBlobScore, score / _parameters.RoomBlobScore, 0f);
			break;
		case PositionScoreFonctions.PlacementProximityMalus:
			color = new Color(0f - score, 1f + score, 0f);
			break;
		case PositionScoreFonctions.Random:
			color = new Color(0f, score / _parameters.SocialClusterUnit.RandomPositionScoreVariation, 0f);
			break;
		}
		_meshRenderer.sharedMaterial.color = color;
	}

	private void ChangeColorToSelectedCharacter()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.Players[0].GetSelectedCharacterGUID();
		float score = GetScore(selectedCharacterGUID, CurrentShownCharacterScore);
		Color color = ((score == -1f) ? Color.gray : new Color(1f - score, score, 0f));
		_meshRenderer.sharedMaterial.color = color;
	}

	public void ShowScore(float normalizedScore)
	{
		Color color = ((normalizedScore < 0.5f) ? Color.Lerp(Color.red, Color.gray, normalizedScore * 2f) : Color.Lerp(Color.gray, Color.green, (normalizedScore - 0.5f) * 2f));
		_meshRenderer.sharedMaterial.color = color;
		_textMesh.text = normalizedScore.ToString("F2");
	}

	public void LogScore()
	{
		string text = "== Position ==\n";
		text += $"Type: {_scoredPosition.CandidatePosition.Type}\n";
		if (_scoredPosition.CandidatePosition.Type == SocialClusterCandidatePosition.Types.Posture)
		{
			if (_scoredPosition.CandidatePosition.ItemInstanceID != 0)
			{
				ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(_scoredPosition.CandidatePosition.ItemInstanceID);
				text += $"Item: {itemByInstanceID.name} - At slot GUID {_scoredPosition.CandidatePosition.ItemSlotGUID}\n";
			}
			Posture postureByGUID = Settings.Get<Actions>().GetPostureByGUID(_scoredPosition.CandidatePosition.PostureGUID);
			text = text + "Posture: " + postureByGUID.DisplayName + "\n";
			InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(_scoredPosition.CandidatePosition.InteractionGUIDToPerformOnItemSlot);
			text = text + "Interaction: " + interactionByGUID.DisplayName + "\n";
		}
		text += "\n== Position Score ==\n";
		string[] names = Enum.GetNames(typeof(PositionScoreFonctions));
		for (int i = 0; i < names.Length - 1; i++)
		{
			text += $"{names[i]}: {_scoredPosition.PositionScores.Scores[i]}\n";
		}
		text += $"Total: {_scoredPosition.PositionScores.TotalScore}\n";
		string[] names2 = Enum.GetNames(typeof(CharacterPositionScoreFunctions));
		if (_scoredPosition.CharacterScores != null)
		{
			foreach (ulong item2 in PlayerManager.Instance.Players[0].SelectedCharactersGUID)
			{
				string fullName = AssetManager.Instance.GetCharacter(item2).Data.FullName;
				for (int j = 0; j < _scoredPosition.CharacterScores.Count; j++)
				{
					if (_scoredPosition.CharacterScores[j].CharacterGUID == item2)
					{
						ScoreListAndTotal item = _scoredPosition.CharacterScores[j].CharacterScores;
						text = text + "\n== Character " + fullName + " Score ==\n";
						for (int k = 0; k < names2.Length - 1; k++)
						{
							text += $"{names2[k]}: {item.Scores[k]}\n";
						}
						text += $"Total: {item.TotalScore}\n";
					}
				}
			}
		}
		Debug.Log(text);
	}

	public float GetScore(ScoreListAndTotal score, PositionScoreFonctions shownPositionScore)
	{
		if (shownPositionScore == PositionScoreFonctions.All)
		{
			return score.TotalScore / (float)score.Scores.Length;
		}
		return score.Scores[(int)shownPositionScore];
	}

	public float GetScore(ulong characterGUID, CharacterPositionScoreFunctions shownScore)
	{
		for (int i = 0; i < _scoredPosition.CharacterScores.Count; i++)
		{
			if (_scoredPosition.CharacterScores[i].CharacterGUID == characterGUID)
			{
				ScoreListAndTotal item = _scoredPosition.CharacterScores[i].CharacterScores;
				if (shownScore == CharacterPositionScoreFunctions.All)
				{
					return item.TotalScore / (float)item.Scores.Length;
				}
				return item.Scores[(int)shownScore];
			}
		}
		return -1f;
	}

	public static SocialClusterDebugPositionGizmos CreateGizmos(SocialClusterPositionScores scoredPosition, SocialClusterManager.SocialClusterCreationParameter parameters)
	{
		SocialClusterCandidatePosition candidatePosition = scoredPosition.CandidatePosition;
		Vector3 position = candidatePosition.Position;
		SocialClusterDebugPositionGizmos socialClusterDebugPositionGizmos = Create(position, PositionBallSize, candidatePosition.Type);
		socialClusterDebugPositionGizmos._scoredPosition = scoredPosition;
		socialClusterDebugPositionGizmos._parameters = parameters;
		socialClusterDebugPositionGizmos._textMesh = new GameObject("TextGizmos").AddComponent<TextMesh>();
		socialClusterDebugPositionGizmos._textMesh.transform.parent = socialClusterDebugPositionGizmos.transform;
		socialClusterDebugPositionGizmos._textMesh.transform.position = position + Vector3.up * 0.5f;
		socialClusterDebugPositionGizmos._textMesh.transform.localScale = new Vector3(0.025f, 0.025f, 0.025f);
		socialClusterDebugPositionGizmos._textMesh.text = "";
		socialClusterDebugPositionGizmos._textMesh.characterSize = 1f;
		socialClusterDebugPositionGizmos._textMesh.color = Color.white;
		socialClusterDebugPositionGizmos._textMesh.fontSize = 64;
		socialClusterDebugPositionGizmos._textMesh.anchor = TextAnchor.MiddleCenter;
		socialClusterDebugPositionGizmos._textMesh.alignment = TextAlignment.Center;
		socialClusterDebugPositionGizmos._textMesh.gameObject.layer = HybridReferences.Instance.LayerResizeWidget;
		return socialClusterDebugPositionGizmos;
	}

	private static SocialClusterDebugPositionGizmos Create(Vector3 position, float radius, SocialClusterCandidatePosition.Types positionType)
	{
		if (positionType == SocialClusterCandidatePosition.Types.Posture)
		{
			position.y += 0.5f;
		}
		object obj = positionType switch
		{
			SocialClusterCandidatePosition.Types.Posture => GameObject.CreatePrimitive(PrimitiveType.Cube), 
			SocialClusterCandidatePosition.Types.ItemSlot => GameObject.CreatePrimitive(PrimitiveType.Cylinder), 
			_ => GameObject.CreatePrimitive(PrimitiveType.Sphere), 
		};
		((GameObject)obj).transform.position = position;
		((GameObject)obj).transform.localScale = new Vector3(radius, radius, radius);
		((GameObject)obj).gameObject.layer = UnityLayersManager.Instance.GameObjects.IgnoreRaycast;
		MeshRenderer component = ((GameObject)obj).GetComponent<MeshRenderer>();
		((GameObject)obj).GetComponent<Collider>().isTrigger = true;
		component.sharedMaterial = new Material(component.sharedMaterial);
		((UnityEngine.Object)obj).name = "DEBUG Candidate";
		SocialClusterDebugPositionGizmos socialClusterDebugPositionGizmos = component.gameObject.AddComponent<SocialClusterDebugPositionGizmos>();
		socialClusterDebugPositionGizmos._meshRenderer = component;
		return socialClusterDebugPositionGizmos;
	}
}
