using System.Collections.Generic;
using Setting;
using TMPro;
using UnityEngine;

public class CharacterCreatorHeightChart : MonoBehaviour
{
	public MeshRenderer QuadMeshRenderer;

	public Transform HouseholdMemberNameModel;

	public Transform LineModel;

	public Transform GraduationModel;

	private HybridPlayer _playerOwner;

	private List<Transform> _graduations = new List<Transform>();

	private List<Transform> _texts = new List<Transform>();

	private List<Transform> _lines = new List<Transform>();

	private Transform _currentLine;

	private Transform _currentLineLabel;

	private float _cachedHeight;

	private bool _editInPlace;

	private void Awake()
	{
		HouseholdMemberNameModel.gameObject.SetActive(value: false);
		GraduationModel.gameObject.SetActive(value: false);
		LineModel.gameObject.SetActive(value: false);
	}

	public void Init(Transform LookTarget, bool editInPlace, HybridPlayer playerOwner)
	{
		base.gameObject.SetActive(value: true);
		ClearGameObjects();
		_editInPlace = editInPlace;
		_playerOwner = playerOwner;
		CharacterCreatorCamera characterCreatorCamera = Settings.Get<CharacterCreatorCamera>();
		int playerIndex = playerOwner.Player.PlayerIndex;
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(playerIndex);
		Vector3 vector = new Vector3(hybridPlayer.MainCameraTransform.forward.x, 0f, hybridPlayer.MainCameraTransform.forward.z) * characterCreatorCamera.HeightChartOffsetFromCharacter;
		base.transform.position = LookTarget.position + vector;
		Vector3 worldPosition = new Vector3(hybridPlayer.MainCameraTransform.position.x, editInPlace ? 0f : (-50f), hybridPlayer.MainCameraTransform.position.z);
		base.transform.LookAt(worldPosition);
		base.transform.Rotate(-90f, 180f, 0f);
		float heightChartMaxHeight = characterCreatorCamera.HeightChartMaxHeight;
		float heightChartTextureRealHeight = characterCreatorCamera.HeightChartTextureRealHeight;
		QuadMeshRenderer.transform.localScale = new Vector3(characterCreatorCamera.HeightChartTextureWidth, heightChartMaxHeight, 1f);
		float y = LookTarget.position.y + heightChartMaxHeight / 2f;
		base.transform.position = new Vector3(base.transform.position.x, y, base.transform.position.z);
		QuadMeshRenderer.material.mainTextureScale = new Vector2(1f, heightChartMaxHeight / heightChartTextureRealHeight);
		float num = heightChartMaxHeight / 2f;
		if (characterCreatorCamera.HeightChartGraduationStepTextVisible)
		{
			float num2 = Mathf.Ceil(heightChartMaxHeight / characterCreatorCamera.HeightChartGraduationStep);
			for (int i = 1; (float)i < num2; i++)
			{
				float y2 = (float)i * characterCreatorCamera.HeightChartGraduationStep;
				Transform transform = Object.Instantiate(GraduationModel, GraduationModel.parent);
				_graduations.Add(transform);
				transform.GetComponent<TextMeshPro>().text = y2.ToString() ?? "";
				transform.position = new Vector3(transform.position.x, y2, transform.position.z);
				transform.gameObject.SetActive(value: true);
			}
		}
		CharacterVisual characterVisualInEdition = hybridPlayer.CharacterVisualInEdition;
		List<ulong> characters = HouseholdManager.Instance.CurrentHousehold.Data.Characters;
		List<(float, int)> list = new List<(float, int)>();
		foreach (ulong item in characters)
		{
			if (item == characterVisualInEdition.CharacterGUID)
			{
				continue;
			}
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			string shortName = character.Data.ShortName;
			float characterHeight = character.Visual.Data.CharacterHeight;
			float y3 = characterHeight - num;
			bool flag = false;
			foreach (var item2 in list)
			{
				if (characterHeight >= item2.Item1 - characterCreatorCamera.HeightChartSpaceBetweenHeights && characterHeight <= item2.Item1 + characterCreatorCamera.HeightChartSpaceBetweenHeights)
				{
					TextMeshPro component = _texts[item2.Item2].GetComponent<TextMeshPro>();
					component.text = component.text + ", " + shortName;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				Transform transform2 = Object.Instantiate(LineModel, LineModel.parent, worldPositionStays: true);
				transform2.localPosition = new Vector3(LineModel.localPosition.x, y3, LineModel.localPosition.z);
				transform2.GetComponent<MeshRenderer>().material.color = characterCreatorCamera.HeightChartHouseholdCharactersColor;
				transform2.gameObject.SetActive(value: true);
				_lines.Add(transform2);
				Transform transform3 = Object.Instantiate(HouseholdMemberNameModel, HouseholdMemberNameModel.parent, worldPositionStays: true);
				transform3.localPosition = new Vector3(HouseholdMemberNameModel.localPosition.x, y3, HouseholdMemberNameModel.localPosition.z);
				transform3.GetComponent<TextMeshPro>().text = shortName ?? "";
				transform3.GetComponent<TextMeshPro>().color = characterCreatorCamera.HeightChartHouseholdCharactersColor;
				transform3.gameObject.SetActive(value: true);
				_texts.Add(transform3);
				list.Add((characterHeight, _texts.Count - 1));
			}
		}
		_currentLine = Object.Instantiate(LineModel, LineModel.parent, worldPositionStays: true);
		_currentLine.GetComponent<MeshRenderer>().material.color = characterCreatorCamera.HeightChartCurrentCharacterColor;
		_currentLineLabel = Object.Instantiate(GraduationModel, GraduationModel.transform.parent, worldPositionStays: true);
		_currentLineLabel.GetComponent<TextMeshPro>().color = characterCreatorCamera.HeightChartCurrentCharacterColor;
		_currentLineLabel.GetComponent<TextMeshPro>().fontWeight = FontWeight.Bold;
	}

	private void Update()
	{
		CharacterVisual characterVisualInEdition = _playerOwner.CharacterVisualInEdition;
		float num = AssetManager.Instance.GetCharacter(characterVisualInEdition.CharacterGUID).Visual.Data.CharacterHeight;
		if (num != 0f)
		{
			_cachedHeight = num;
		}
		else
		{
			num = _cachedHeight;
		}
		float num2 = Settings.Get<CharacterCreatorCamera>().HeightChartMaxHeight / 2f;
		float y = num - num2;
		_currentLine.transform.localPosition = new Vector3(LineModel.transform.localPosition.x, y, LineModel.transform.localPosition.z);
		_currentLineLabel.transform.localPosition = new Vector3(LineModel.transform.localPosition.x, y, LineModel.transform.localPosition.z);
		_currentLineLabel.GetComponent<TextMeshPro>().text = MeasurementUnitService.FormatLength(num, "0.00") ?? "";
		_currentLine.gameObject.SetActive(value: true);
		_currentLineLabel.gameObject.SetActive(value: true);
	}

	private void ClearGameObjects()
	{
		if (_currentLine != null && _currentLine.gameObject != null)
		{
			Object.Destroy(_currentLine.gameObject);
		}
		if (_currentLineLabel != null && _currentLineLabel.gameObject != null)
		{
			Object.Destroy(_currentLineLabel.gameObject);
		}
		foreach (Transform graduation in _graduations)
		{
			Object.Destroy(graduation.gameObject);
		}
		_graduations.Clear();
		foreach (Transform text in _texts)
		{
			Object.Destroy(text.gameObject);
		}
		_texts.Clear();
		foreach (Transform line in _lines)
		{
			Object.Destroy(line.gameObject);
		}
		_lines.Clear();
	}
}
