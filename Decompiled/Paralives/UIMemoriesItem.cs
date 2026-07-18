using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIMemoriesItem : UIListItemBase
{
	[Header("References")]
	public Image IconCharacter;

	public Image IconMemory;

	public TranslatedText MemoryText;

	public TextMeshProUGUI TimeText;

	public RectTransform RectTransform;

	private AssetCharacter _character;

	private AssetCharacterMemoryLogSaveData _memoryData;

	private AssetCharacterMemoryLogSaveData _memoryDataFromLastFrame;

	private bool _usesStartTime;

	private UIMemories _uiMemories;

	private string _elapsedTimeFromLastFrame;

	public void Init(UIMemories uiMemories, AssetCharacter character, AssetCharacterMemoryLogSaveData memoryData, bool usesStartTime = true)
	{
		_character = character;
		_memoryData = memoryData;
		_usesStartTime = usesStartTime;
		_uiMemories = uiMemories;
	}

	private void Update()
	{
		if (!RectTransform.IsVisibleFrom(_uiMemories.PlayerOwner.HybridCamera.UICamera))
		{
			return;
		}
		float num = (_usesStartTime ? _memoryData.StartTime : _memoryData.EndTime);
		string time = FormatService.GetTime((ParaTime.TotalMinutes - num) * 60f, showHoursIfZero: false);
		if (_memoryData == _memoryDataFromLastFrame && time == _elapsedTimeFromLastFrame)
		{
			return;
		}
		TimeText.text = TranslationManager.Get("ElapsedTime_Ago", time ?? "");
		_elapsedTimeFromLastFrame = time;
		if (_memoryData != _memoryDataFromLastFrame)
		{
			_memoryDataFromLastFrame = _memoryData;
			IconCharacter.sprite = _character.ThumbnailSprite;
			IconMemory.sprite = null;
			var (key, list, sprite) = MemoryManager.Instance.GetUIMemoriesItem(_memoryData, _usesStartTime);
			if (sprite == null)
			{
				sprite = Settings.Get<BrainLogic>().GetDefaultIconForMemoryType(_memoryData.MemoryLogType);
			}
			list.Insert(0, _character.Data.FullName);
			IconMemory.sprite = sprite;
			if (IconMemory.sprite == null)
			{
				IconMemory.gameObject.SetActive(value: false);
			}
			MemoryText.Key = key;
			MemoryText.SetParameters(list.ToArray());
		}
	}
}
